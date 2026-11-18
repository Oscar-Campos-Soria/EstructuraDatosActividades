using System.Diagnostics;
using System.Globalization;
using System.Text;
using Tarea2_3_LaberintoBacktracking.Core;

namespace Tarea2_3_LaberintoBacktracking.Metricas;

/// <summary>Métricas promediadas de un nivel (tamaño) del estudio.</summary>
public sealed record ResultadoNivel(
    int Filas,
    int Columnas,
    int Muestras,
    double Pasillos,
    double TotalLlamadas,
    double ProfundidadMaxima,
    int ProfundidadMaximaPeorSemilla,
    double Retrocesos,
    double LongitudRuta,
    double TiempoMicrosegundos,
    double Ticks,
    double MemoriaHeapBytes,
    double PilaEstimadaBytes,
    double ProfundidadMaximaGenerador,
    double TiempoGeneradorMicrosegundos)
{
    /// <summary>Etiqueta "NxM".</summary>
    public string Etiqueta => $"{Filas}x{Columnas}";

    /// <summary>Llamadas por vértice (≈ constante ⇒ O(V)).</summary>
    public double LlamadasPorVertice => TotalLlamadas / Pasillos;

    /// <summary>Fracción de V que llegó a estar simultáneamente en la pila.</summary>
    public double ProfundidadPorVertice => ProfundidadMaxima / Pasillos;
}

/// <summary>Umbral teórico de desbordamiento para un tamaño de pila dado.</summary>
public sealed record UmbralPila(
    string Descripcion,
    long BytesPila,
    long ProfundidadLimiteSolucionador,
    int LadoCriticoSolucionador,
    long ProfundidadLimiteGenerador,
    int LadoCriticoGenerador);

/// <summary>Resultado completo del estudio multi-profundidad.</summary>
public sealed record ReporteAnalisis(
    IReadOnlyList<ResultadoNivel> Niveles,
    IReadOnlyList<int> Semillas,
    int Repeticiones,
    int BytesMarcoSolucionador,
    int BytesMarcoGenerador,
    double ExponenteLlamadas,
    double ExponenteTiempo,
    double ExponenteProfundidad,
    double R2Tiempo,
    IReadOnlyList<UmbralPila> Umbrales,
    double SegundosTotales);

/// <summary>
/// Estudio controlado del comportamiento de la recursión conforme crece el problema.
/// Para cada tamaño: genera un laberinto por semilla, lo resuelve <see cref="Repeticiones"/>
/// veces (se conserva el mejor tiempo para filtrar ruido del SO) y promedia entre semillas.
/// Todo se ejecuta en un hilo con pila amplia para evitar desbordamientos.
/// </summary>
public sealed class AnalizadorProfundidad
{
    /// <summary>Tamaños estudiados por defecto.</summary>
    public static readonly int[] TamañosPorDefecto = [11, 21, 31, 51, 71, 91];

    /// <summary>Semillas reproducibles por defecto.</summary>
    public static readonly int[] SemillasPorDefecto = [7, 42, 1337, 2024, 31415];

    /// <summary>Repeticiones por (tamaño, semilla); se toma el mínimo de tiempo.</summary>
    public int Repeticiones { get; init; } = 5;

    /// <summary>Ejecuta el estudio completo.</summary>
    /// <param name="tamaños">Lados de los laberintos cuadrados (se normalizan a impar).</param>
    /// <param name="semillas">Semillas a promediar.</param>
    /// <param name="progreso">Reporte opcional de avance.</param>
    public ReporteAnalisis Ejecutar(
        IReadOnlyList<int>? tamaños = null,
        IReadOnlyList<int>? semillas = null,
        IProgress<string>? progreso = null)
    {
        tamaños ??= TamañosPorDefecto;
        semillas ??= SemillasPorDefecto;
        return EjecutorPilaAmplia.Ejecutar(() => EjecutarInterno(tamaños, semillas, progreso));
    }

    private ReporteAnalisis EjecutarInterno(IReadOnlyList<int> tamaños, IReadOnlyList<int> semillas, IProgress<string>? progreso)
    {
        long inicio = Stopwatch.GetTimestamp();
        var generador = new GeneradorLaberinto();
        var solucionador = new SolucionadorBacktracking();

        // Calentamiento: fuerza la compilación JIT (única, TieredCompilation=false) fuera de la medición.
        progreso?.Report("Calentamiento JIT…");
        for (int i = 0; i < 3; i++)
        {
            Laberinto calentamiento = generador.Generar(21, 21, 99 + i);
            solucionador.Resolver(calentamiento, new TelemetriaRecursion());
        }

        var niveles = new List<ResultadoNivel>();
        int marcoSolucionador = 0;
        int marcoGenerador = 0;

        foreach (int tamañoSolicitado in tamaños)
        {
            int n = Laberinto.NormalizarDimension(tamañoSolicitado);
            var muestras = new List<(TelemetriaRecursion Sol, TelemetriaRecursion Gen, int V, long MejorTicks)>();

            foreach (int semilla in semillas)
            {
                progreso?.Report($"Laberinto {n}x{n} · semilla {semilla}");

                var telGen = new TelemetriaRecursion();
                Laberinto laberinto = generador.Generar(n, n, semilla, telGen);
                int v = laberinto.ContarPasillos();

                TelemetriaRecursion? mejor = null;
                for (int r = 0; r < Repeticiones; r++)
                {
                    var tel = new TelemetriaRecursion();
                    solucionador.Resolver(laberinto, tel);
                    if (mejor is null || tel.Ticks < mejor.Ticks)
                    {
                        mejor = tel;
                    }
                }

                marcoSolucionador = Math.Max(marcoSolucionador, mejor!.BytesPorMarcoMedido);
                marcoGenerador = Math.Max(marcoGenerador, telGen.BytesPorMarcoMedido);
                muestras.Add((mejor, telGen, v, mejor.Ticks));
            }

            niveles.Add(new ResultadoNivel(
                Filas: n,
                Columnas: n,
                Muestras: muestras.Count,
                Pasillos: muestras.Average(m => m.V),
                TotalLlamadas: muestras.Average(m => m.Sol.TotalLlamadasRecursivas),
                ProfundidadMaxima: muestras.Average(m => m.Sol.ProfundidadMaximaAlcanzada),
                ProfundidadMaximaPeorSemilla: muestras.Max(m => m.Sol.ProfundidadMaximaAlcanzada),
                Retrocesos: muestras.Average(m => m.Sol.TotalRetrocesos),
                LongitudRuta: muestras.Average(m => m.Sol.LongitudRutaSolucion),
                TiempoMicrosegundos: muestras.Average(m => m.Sol.TiempoMicrosegundos),
                Ticks: muestras.Average(m => m.MejorTicks),
                MemoriaHeapBytes: muestras.Average(m => m.Sol.MemoriaAsignadaBytes),
                PilaEstimadaBytes: muestras.Average(m => m.Sol.EstimacionPilaBytes),
                ProfundidadMaximaGenerador: muestras.Average(m => m.Gen.ProfundidadMaximaAlcanzada),
                TiempoGeneradorMicrosegundos: muestras.Average(m => m.Gen.TiempoMicrosegundos)));
        }

        if (marcoSolucionador == 0)
        {
            marcoSolucionador = TelemetriaRecursion.BytesPorMarcoPorDefecto;
        }

        if (marcoGenerador == 0)
        {
            marcoGenerador = TelemetriaRecursion.BytesPorMarcoPorDefecto;
        }

        double[] vertices = niveles.Select(x => x.Pasillos).ToArray();
        (double expLlamadas, _) = RegresionLogLog(vertices, niveles.Select(x => x.TotalLlamadas).ToArray());
        (double expTiempo, double r2Tiempo) = RegresionLogLog(vertices, niveles.Select(x => x.TiempoMicrosegundos).ToArray());
        (double expProf, _) = RegresionLogLog(vertices, niveles.Select(x => x.ProfundidadMaxima).ToArray());

        double segundos = Stopwatch.GetElapsedTime(inicio).TotalSeconds;

        return new ReporteAnalisis(
            niveles,
            semillas.ToArray(),
            Repeticiones,
            marcoSolucionador,
            marcoGenerador,
            expLlamadas,
            expTiempo,
            expProf,
            r2Tiempo,
            CalcularUmbrales(marcoSolucionador, marcoGenerador),
            segundos);
    }

    /// <summary>
    /// Calcula, para varios tamaños de pila típicos, la profundidad límite y el lado N
    /// de un laberinto N×N cuyo PEOR CASO la alcanzaría:
    /// solucionador: V ≈ N²/2 ⇒ N ≈ √(2·D);  generador: C = ((N-1)/2)² ⇒ N ≈ 2·√D + 1.
    /// </summary>
    public static IReadOnlyList<UmbralPila> CalcularUmbrales(int bytesMarcoSolucionador, int bytesMarcoGenerador)
    {
        var pilas = new List<(string, long)>
        {
            ("1 MiB (hilo por defecto en Windows)", 1L * 1024 * 1024),
            ("1.5 MiB (hilo secundario .NET en Linux)", 1536L * 1024),
            (DescribirPilaPrincipal(out long bytesPrincipal), bytesPrincipal),
            ("256 MiB (hilo dedicado de este análisis)", EjecutorPilaAmplia.PilaPorDefectoBytes),
        };

        return pilas
            .Select(p =>
            {
                long dSol = p.Item2 / Math.Max(1, bytesMarcoSolucionador);
                long dGen = p.Item2 / Math.Max(1, bytesMarcoGenerador);
                int ladoSol = ImparHaciaArriba((int)Math.Ceiling(Math.Sqrt(2.0 * dSol)));
                int ladoGen = ImparHaciaArriba((int)Math.Ceiling((2.0 * Math.Sqrt(dGen)) + 1));
                return new UmbralPila(p.Item1, p.Item2, dSol, ladoSol, dGen, ladoGen);
            })
            .ToArray();
    }

    /// <summary>Lee el límite de pila del hilo principal (ulimit -s) desde /proc en Linux.</summary>
    public static string DescribirPilaPrincipal(out long bytes)
    {
        bytes = 8L * 1024 * 1024;
        try
        {
            if (OperatingSystem.IsLinux() && File.Exists("/proc/self/limits"))
            {
                foreach (string linea in File.ReadLines("/proc/self/limits"))
                {
                    if (!linea.StartsWith("Max stack size", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    string[] partes = linea.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    // "Max stack size  <soft> <hard> bytes"
                    if (partes.Length >= 4 && long.TryParse(partes[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out long soft))
                    {
                        bytes = soft;
                    }

                    break;
                }
            }
        }
        catch (IOException)
        {
            // Se conserva el valor por defecto de 8 MiB.
        }
        catch (UnauthorizedAccessException)
        {
            // Se conserva el valor por defecto de 8 MiB.
        }

        return $"{bytes / (1024.0 * 1024.0):0.#} MiB (hilo principal, ulimit -s)";
    }

    /// <summary>Exporta el reporte a CSV (cultura invariante) para el reporte PDF.</summary>
    public static string ExportarCsv(ReporteAnalisis reporte, string ruta)
    {
        var sb = new StringBuilder();
        sb.AppendLine("tamano,muestras,pasillos_V,llamadas,llamadas_por_V,profundidad_max,profundidad_max_peor,profundidad_por_V,retrocesos,longitud_ruta,tiempo_us,ticks,heap_bytes,pila_estimada_bytes,profundidad_generador,tiempo_generador_us");
        foreach (ResultadoNivel n in reporte.Niveles)
        {
            sb.AppendLine(string.Join(
                ',',
                n.Etiqueta,
                n.Muestras.ToString(CultureInfo.InvariantCulture),
                F(n.Pasillos),
                F(n.TotalLlamadas),
                F(n.LlamadasPorVertice),
                F(n.ProfundidadMaxima),
                n.ProfundidadMaximaPeorSemilla.ToString(CultureInfo.InvariantCulture),
                F(n.ProfundidadPorVertice),
                F(n.Retrocesos),
                F(n.LongitudRuta),
                F(n.TiempoMicrosegundos),
                F(n.Ticks),
                F(n.MemoriaHeapBytes),
                F(n.PilaEstimadaBytes),
                F(n.ProfundidadMaximaGenerador),
                F(n.TiempoGeneradorMicrosegundos)));
        }

        string? directorio = Path.GetDirectoryName(Path.GetFullPath(ruta));
        if (!string.IsNullOrEmpty(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        File.WriteAllText(ruta, sb.ToString());
        return Path.GetFullPath(ruta);

        static string F(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);
    }

    /// <summary>Pendiente y R² de la regresión lineal de ln(y) sobre ln(x): y ≈ c·x^pendiente.</summary>
    public static (double Pendiente, double R2) RegresionLogLog(double[] x, double[] y)
    {
        var puntos = x.Zip(y).Where(p => p.First > 0 && p.Second > 0)
                      .Select(p => (X: Math.Log(p.First), Y: Math.Log(p.Second)))
                      .ToArray();
        if (puntos.Length < 2)
        {
            return (double.NaN, double.NaN);
        }

        double mx = puntos.Average(p => p.X);
        double my = puntos.Average(p => p.Y);
        double sxy = puntos.Sum(p => (p.X - mx) * (p.Y - my));
        double sxx = puntos.Sum(p => (p.X - mx) * (p.X - mx));
        double syy = puntos.Sum(p => (p.Y - my) * (p.Y - my));
        if (sxx == 0)
        {
            return (double.NaN, double.NaN);
        }

        double pendiente = sxy / sxx;
        double r2 = syy == 0 ? 1 : (sxy * sxy) / (sxx * syy);
        return (pendiente, r2);
    }

    private static int ImparHaciaArriba(int n) => n % 2 == 0 ? n + 1 : n;
}
