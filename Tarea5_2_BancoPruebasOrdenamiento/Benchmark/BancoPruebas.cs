using System.Diagnostics;
using System.Runtime.InteropServices;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>Avance del banco de pruebas (para barras de progreso y el dashboard).</summary>
/// <param name="Hechas">Ejecuciones terminadas.</param>
/// <param name="Total">Ejecuciones planificadas.</param>
/// <param name="Descripcion">Ejecución en curso.</param>
public readonly record struct AvanceBanco(int Hechas, int Total, string Descripcion);

/// <summary>
/// Ejecutor del banco de pruebas. Para cada (condición, N) genera los datos una sola vez, calcula la
/// salida de referencia con <c>Array.Sort</c> (<b>solo para verificar</b>) y ejecuta cada algoritmo sobre
/// una copia, midiendo:
/// <list type="bullet">
/// <item><b>Tiempo de reloj</b> con <see cref="Stopwatch"/>.</item>
/// <item><b>Tiempo de CPU</b> con <c>Process.TotalProcessorTime</c> (usuario + sistema; en los externos
/// incluye el tiempo de kernel de la E/S).</item>
/// <item>Comparaciones, escrituras, intercambios, lecturas de disco y pasadas (contadores instrumentados).</item>
/// </list>
/// La preparación (copiar el arreglo, escribir el archivo de entrada, recolectar basura) queda
/// <b>fuera</b> del cronómetro.
/// </summary>
public sealed class BancoPruebas
{
    private readonly ConfiguracionBanco _config;

    /// <summary>Crea el banco con la configuración dada.</summary>
    public BancoPruebas(ConfiguracionBanco config) => _config = config ?? throw new ArgumentNullException(nameof(config));

    /// <summary>Datos del equipo actual.</summary>
    public EntornoEjecucion Entorno() => new(
        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
        RuntimeInformation.OSDescription + " " + RuntimeInformation.OSArchitecture,
        LeerModeloCpu(), Environment.ProcessorCount, ".NET " + Environment.Version,
#if DEBUG
        "Debug",
#else
        "Release",
#endif
        _config.Semilla, ConfiguracionES.TamanoBufer);

    /// <summary>Número de ejecuciones que hará <see cref="Ejecutar"/>.</summary>
    public int ContarEjecuciones() => Plan().Count;

    /// <summary>Ejecuta todo el banco.</summary>
    /// <param name="progreso">Se notifica antes de cada ejecución y al final.</param>
    /// <param name="alTerminar">Se invoca con cada resultado en cuanto está disponible.</param>
    /// <param name="cancelacion">Permite detener el banco entre ejecuciones.</param>
    public List<ResultadoEjecucion> Ejecutar(IProgress<AvanceBanco>? progreso = null, Action<ResultadoEjecucion>? alTerminar = null,
                                             CancellationToken cancelacion = default)
    {
        List<(Condicion Condicion, int N, string Id)> plan = Plan();
        var resultados = new List<ResultadoEjecucion>(plan.Count);
        Calentar();

        int hechas = 0;
        foreach (var grupo in plan.GroupBy(p => (p.Condicion, p.N)))
        {
            int[] datos = GeneradorDatos.Generar(grupo.Key.Condicion, grupo.Key.N, _config.Semilla);
            int[] referencia = (int[])datos.Clone();
            Array.Sort(referencia);   // SOLO verificación de integridad

            foreach (var item in grupo)
            {
                cancelacion.ThrowIfCancellationRequested();
                progreso?.Report(new AvanceBanco(hechas, plan.Count,
                    $"{Catalogo.Ficha(item.Id).Nombre} · {item.Condicion} · N = {item.N:N0}"));
                ResultadoEjecucion r = EjecutarUno(item.Id, item.Condicion, datos, referencia);
                resultados.Add(r);
                alTerminar?.Invoke(r);
                hechas++;
            }
        }

        progreso?.Report(new AvanceBanco(hechas, plan.Count, "Terminado"));
        LimpiarTrabajo();
        return resultados;
    }

    /// <summary>Si una ejecución dura menos que esto, se repite (hasta <see cref="RepeticionesMaximas"/>) y se conserva el mejor tiempo.</summary>
    public const double UmbralRepeticionMs = 50;

    /// <summary>Repeticiones máximas para mediciones cortas.</summary>
    public const int RepeticionesMaximas = 5;

    /// <summary>
    /// Ejecuta un algoritmo sobre un conjunto de datos y devuelve sus métricas. Las ejecuciones de menos
    /// de <see cref="UmbralRepeticionMs"/> ms se repiten (con datos frescos) hasta
    /// <see cref="RepeticionesMaximas"/> veces y se reporta la de menor tiempo de reloj, para filtrar
    /// interrupciones del sistema operativo. Los contadores son deterministas y no cambian entre repeticiones.
    /// </summary>
    public ResultadoEjecucion EjecutarUno(string id, Condicion condicion, int[] datos, int[] referencia)
    {
        ResultadoEjecucion mejor = EjecutarUnaVez(id, condicion, datos, referencia);
        for (int rep = 2; rep <= RepeticionesMaximas && mejor.TiempoRelojMs < UmbralRepeticionMs; rep++)
        {
            ResultadoEjecucion otra = EjecutarUnaVez(id, condicion, datos, referencia);
            bool verificado = mejor.Verificado && otra.Verificado;
            mejor = (otra.TiempoRelojMs < mejor.TiempoRelojMs ? otra : mejor) with { Verificado = verificado, Repeticiones = rep };
        }

        return mejor;
    }

    private ResultadoEjecucion EjecutarUnaVez(string id, Condicion condicion, int[] datos, int[] referencia)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ArgumentNullException.ThrowIfNull(referencia);
        var c = new Contadores();
        FichaAlgoritmo ficha = Catalogo.Ficha(id);
        string observacion = string.Empty;
        bool verificado;
        Medicion m;

        if (Catalogo.Internos.TryGetValue(id, out IOrdenamientoInterno? interno))
        {
            int[] copia = (int[])datos.Clone();
            m = Medir(() => interno.Ordenar(copia, c));
            verificado = copia.AsSpan().SequenceEqual(referencia);
            if (id == "quicksort")
            {
                observacion = $"Pila explícita máx.: {c.ProfundidadMaximaPila} niveles";
            }
            else if (id == "shellsort")
            {
                observacion = $"{c.Pasadas} brechas (Ciura)";
            }
        }
        else
        {
            string dir = Path.Combine(_config.DirectorioTrabajo, id);
            Directory.CreateDirectory(dir);
            string salida = Path.Combine(dir, "SALIDA.bin");

            if (id == "intercalacion")
            {
                // Preparación (no cronometrada): dos mitades ordenadas con el Quicksort propio.
                int mitad = datos.Length / 2;
                int[] a = datos[..mitad], b = datos[mitad..];
                var basura = new Contadores();
                Catalogo.Internos["quicksort"].Ordenar(a, basura);
                Catalogo.Internos["quicksort"].Ordenar(b, basura);
                string f1 = Path.Combine(dir, "F1.bin"), f2 = Path.Combine(dir, "F2.bin");
                ArchivoEnteros.Guardar(f1, a);
                ArchivoEnteros.Guardar(f2, b);
                m = Medir(() => Catalogo.Intercalacion.Intercalar(f1, f2, salida, c));
                observacion = $"F1, F2 ordenados de {a.Length:N0} y {b.Length:N0} (preparados fuera del cronómetro)";
            }
            else
            {
                IOrdenamientoExterno externo = Catalogo.Externos[id];
                string entrada = Path.Combine(dir, "ENTRADA.bin");
                ArchivoEnteros.Guardar(entrada, datos);
                m = Medir(() => externo.Ordenar(entrada, salida, dir, c));
                observacion = externo is MezclaNaturalExterna mn
                    ? $"{mn.RachasIniciales:N0} rachas iniciales; {c.Pasadas} fusiones"
                    : $"{c.Pasadas} pasadas (k = 1 … 2^{Math.Max(0, c.Pasadas - 1)})";
            }

            verificado = ArchivoEnteros.Leer(salida).AsSpan().SequenceEqual(referencia);
        }

        return new ResultadoEjecucion
        {
            Id = id,
            Algoritmo = ficha.Nombre,
            Tipo = ficha.Tipo.ToString(),
            Condicion = condicion.ToString(),
            N = datos.Length,
            TiempoRelojMs = m.RelojMs,
            TiempoCpuMs = m.CpuMs,
            Comparaciones = c.Comparaciones,
            Escrituras = c.Escrituras,
            Intercambios = c.Intercambios,
            LecturasDisco = c.LecturasDisco,
            Pasadas = c.Pasadas,
            ProfundidadPila = c.ProfundidadMaximaPila,
            Verificado = verificado,
            Observacion = observacion,
        };
    }

    private readonly record struct Medicion(double RelojMs, double CpuMs);

    /// <summary>Mide reloj y CPU de <paramref name="accion"/> tras una recolección de basura completa.</summary>
    private static Medicion Medir(Action accion)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        TimeSpan cpu0 = Process.GetCurrentProcess().TotalProcessorTime;
        long t0 = Stopwatch.GetTimestamp();
        accion();
        double reloj = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;
        double cpu = (Process.GetCurrentProcess().TotalProcessorTime - cpu0).TotalMilliseconds;
        return new Medicion(reloj, cpu);
    }

    /// <summary>Ejecuta cada algoritmo una vez con 2 000 elementos para que el JIT compile todo antes de medir.</summary>
    private void Calentar()
    {
        int[] d = GeneradorDatos.Generar(Condicion.Aleatorio, 2_000, _config.Semilla);
        int[] r = (int[])d.Clone();
        Array.Sort(r);
        foreach (EntradaCatalogo e in Catalogo.Todos)
        {
            EjecutarUno(e.Id, Condicion.Aleatorio, d, r);
        }
    }

    private List<(Condicion, int, string)> Plan()
    {
        var ids = _config.Algoritmos.Count == 0 ? Catalogo.Todos.Select(e => e.Id).ToList() : [.. _config.Algoritmos];
        var plan = new List<(Condicion, int, string)>();
        foreach (int n in _config.TamanosInternos.Union(_config.TamanosExternos).Order())
        {
            foreach (Condicion cond in _config.Condiciones)
            {
                foreach (EntradaCatalogo e in Catalogo.Todos.Where(e => ids.Contains(e.Id)))
                {
                    bool aplica = e.Ficha.Tipo == TipoOrdenamiento.Interno
                        ? _config.TamanosInternos.Contains(n)
                        : _config.TamanosExternos.Contains(n);
                    if (aplica)
                    {
                        plan.Add((cond, n, e.Id));
                    }
                }
            }
        }

        return plan;
    }

    private void LimpiarTrabajo()
    {
        try
        {
            if (Directory.Exists(_config.DirectorioTrabajo))
            {
                Directory.Delete(_config.DirectorioTrabajo, recursive: true);
            }
        }
        catch (IOException)
        {
            // Si otro proceso tiene un archivo abierto se deja la carpeta; no afecta los resultados.
        }
    }

    private static string LeerModeloCpu()
    {
        try
        {
            string? linea = File.ReadLines("/proc/cpuinfo").FirstOrDefault(l => l.StartsWith("model name", StringComparison.Ordinal));
            return linea?.Split(':', 2)[1].Trim() ?? RuntimeInformation.ProcessArchitecture.ToString();
        }
        catch (IOException)
        {
            return RuntimeInformation.ProcessArchitecture.ToString();
        }
        catch (UnauthorizedAccessException)
        {
            return RuntimeInformation.ProcessArchitecture.ToString();
        }
    }
}
