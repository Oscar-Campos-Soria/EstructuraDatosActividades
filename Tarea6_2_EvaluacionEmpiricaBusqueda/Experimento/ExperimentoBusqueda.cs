using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>Avance del experimento.</summary>
/// <param name="Hechas">Mediciones terminadas.</param>
/// <param name="Total">Mediciones planificadas.</param>
/// <param name="Descripcion">Medición en curso.</param>
public readonly record struct AvanceExperimento(int Hechas, int Total, string Descripcion);

/// <summary>
/// Ejecuta el experimento empírico:
/// <list type="number">
/// <item><b>Variación de N</b> (1 000 · 10 000 · 50 000 · 100 000): para cada método se construye la estructura,
/// midiendo su costo, y se ejecutan dos lotes de K consultas, exitosas y fallidas.</item>
/// <item><b>Variación de α</b> con N = 50 000 fijo: las tres tablas hash se crean con m = primo ≥ N/α y sin
/// redimensionamiento, para α = 0.25, 0.50, 0.75 y 0.90.</item>
/// </list>
/// Para cada lote se registran comparaciones (promedio, mínimo y máximo), iteraciones/sondas y tiempo por
/// búsqueda. El <b>conteo</b> se hace en una primera pasada que además verifica cada respuesta. El <b>tiempo</b> se
/// mide aparte, repitiendo el lote completo hasta acumular ≥ 25 ms (máx. 2 000 repeticiones) con la medición
/// individual desactivada (<see cref="Instrumentacion.MedirTiempo"/> = false), para que la sobrecarga del reloj no
/// contamine las búsquedas O(1).
/// </summary>
public sealed class ExperimentoBusqueda
{
    /// <summary>Tiempo mínimo acumulado por medición de lote.</summary>
    public const double MinimoMs = 25;

    /// <summary>Repeticiones máximas del lote.</summary>
    public const int RepeticionesMaximas = 2_000;

    private static readonly string[] Hash = ["hash-encadenamiento", "hash-doble", "hash-lineal"];
    private readonly ConfiguracionExperimento _config;

    /// <summary>Crea el experimento.</summary>
    public ExperimentoBusqueda(ConfiguracionExperimento config) => _config = config ?? throw new ArgumentNullException(nameof(config));

    /// <summary>Total de mediciones (para la barra de progreso).</summary>
    public int ContarMediciones()
    {
        int porN = Algoritmos().Count * 3;   // construcción + exitosas + fallidas
        int porAlfa = _config.IncluirFactorCarga ? _config.Alfas.Count * Algoritmos().Count(Hash.Contains) * 3 : 0;
        return (_config.Tamanos.Count * porN) + porAlfa;
    }

    /// <summary>Datos del equipo.</summary>
    public EntornoEjecucion Entorno() => new(
        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        RuntimeInformation.OSDescription + " " + RuntimeInformation.OSArchitecture,
        LeerCpu(), Environment.ProcessorCount, ".NET " + Environment.Version,
#if DEBUG
        "Debug",
#else
        "Release",
#endif
        _config.Semilla, _config.K);

    /// <summary>Ejecuta el experimento completo.</summary>
    public List<ResultadoExperimento> Ejecutar(IProgress<AvanceExperimento>? progreso = null, Action<ResultadoExperimento>? alTerminar = null,
                                               CancellationToken cancelacion = default)
    {
        var resultados = new List<ResultadoExperimento>();
        int total = ContarMediciones(), hechas = 0;
        void Registrar(ResultadoExperimento r)
        {
            resultados.Add(r);
            alTerminar?.Invoke(r);
            hechas++;
        }

        Calentar();
        foreach (int n in _config.Tamanos)
        {
            ConjuntoPrueba c = GeneradorClaves.Generar(n, _config.K, _config.Semilla);
            foreach (string id in Algoritmos())
            {
                cancelacion.ThrowIfCancellationRequested();
                progreso?.Report(new AvanceExperimento(hechas, total, $"{Catalogo.Ficha(id).Nombre} · N = {n:N0}"));
                foreach (ResultadoExperimento r in MedirMetodo("Tamano", id, c, 0))
                {
                    Registrar(r);
                }
            }
        }

        if (_config.IncluirFactorCarga)
        {
            ConjuntoPrueba c = GeneradorClaves.Generar(_config.NAlfa, _config.K, _config.Semilla);
            foreach (double alfa in _config.Alfas)
            {
                foreach (string id in Algoritmos().Where(Hash.Contains))
                {
                    cancelacion.ThrowIfCancellationRequested();
                    progreso?.Report(new AvanceExperimento(hechas, total, $"{Catalogo.Ficha(id).Nombre} · α = {alfa:0.00}"));
                    foreach (ResultadoExperimento r in MedirMetodo("FactorCarga", id, c, alfa))
                    {
                        Registrar(r);
                    }
                }
            }
        }

        progreso?.Report(new AvanceExperimento(hechas, total, "Terminado"));
        return resultados;
    }

    /// <summary>Construye la estructura del método y mide los dos lotes. Devuelve 3 filas.</summary>
    public IEnumerable<ResultadoExperimento> MedirMetodo(string experimento, string id, ConjuntoPrueba c, double alfaObjetivo)
    {
        ArgumentNullException.ThrowIfNull(c);
        FichaBusqueda f = Catalogo.Ficha(id);
        int n = c.Datos.Length;
        IBuscador b = Catalogo.Construir(id, c.Datos, alfaObjetivo, out EstadisticasConstruccion est);
        bool esHash = f.Familia == "Hash";
        string obsConstruccion = id switch
        {
            "binaria" => "Ordenar una copia del arreglo (Array.Sort, introsort Θ(n log n)): costo previo de la búsqueda binaria",
            "secuencial-centinela" => "Copia a un arreglo de n + 1 posiciones (la última es para el centinela)",
            "secuencial" => "Sin preparación: busca sobre los datos tal como llegan",
            _ => $"Inserción de {n:N0} claves · {est.Redimensionamientos} rehashing(s) · sondas/inserción = {est.SondasInsercionProm:0.###}",
        };

        yield return new ResultadoExperimento
        {
            Experimento = experimento, Id = id, Algoritmo = f.Nombre, N = n, Escenario = "Construccion",
            AlfaObjetivo = alfaObjetivo, AlfaReal = est.AlfaFinal, Capacidad = est.Capacidad,
            RelojMs = est.RelojMs, CpuMs = est.CpuMs, Repeticiones = 1, Colisiones = est.Colisiones,
            Redimensionamientos = est.Redimensionamientos, LongitudMaxCadena = est.LongitudMaxCadena,
            IteracionesProm = est.SondasInsercionProm, Verificado = true, Observacion = obsConstruccion,
        };

        foreach (Escenario e in new[] { Escenario.Exitosa, Escenario.Fallida })
        {
            int[] consultas = e == Escenario.Exitosa ? c.Exitosas : c.Fallidas;
            (double teoria, string metrica) = Catalogo.Teoria(id, e, n, esHash ? est.AlfaFinal : 0);
            yield return MedirLote(experimento, id, f.Nombre, b, consultas, e, n, alfaObjetivo, est, teoria, metrica);
        }
    }

    private static ResultadoExperimento MedirLote(string experimento, string id, string nombre, IBuscador b, int[] consultas, Escenario e,
                                                  int n, double alfaObjetivo, EstadisticasConstruccion est, double teoria, string metrica)
    {
        // 1) Conteo y verificación (una pasada).
        long sumaComp = 0, maxComp = long.MinValue, minComp = long.MaxValue, sumaIter = 0, maxIter = 0, sumaLim = 0;
        bool verificado = true;
        bool previo = Instrumentacion.MedirTiempo;
        Instrumentacion.MedirTiempo = false;
        try
        {
            foreach (int q in consultas)
            {
                ResultadoBusqueda r = b.Buscar(q);
                verificado &= b.Correcto(q, r, e == Escenario.Exitosa);
                sumaComp += r.Comparaciones;
                maxComp = Math.Max(maxComp, r.Comparaciones);
                minComp = Math.Min(minComp, r.Comparaciones);
                sumaIter += r.Iteraciones;
                maxIter = Math.Max(maxIter, r.Iteraciones);
                sumaLim += r.ComparacionesLimite;
            }

            // 2) Tiempo: repetir el lote completo hasta acumular MinimoMs.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            int repeticiones = 0;
            long control = 0;
            TimeSpan cpu0 = Process.GetCurrentProcess().TotalProcessorTime;
            long t0 = Stopwatch.GetTimestamp();
            do
            {
                foreach (int q in consultas)
                {
                    control += b.Buscar(q).Iteraciones;   // se usa el resultado: el JIT no puede eliminar la llamada
                }

                repeticiones++;
            }
            while (Stopwatch.GetElapsedTime(t0).TotalMilliseconds < MinimoMs && repeticiones < RepeticionesMaximas);

            double relojMs = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;
            double cpuMs = (Process.GetCurrentProcess().TotalProcessorTime - cpu0).TotalMilliseconds;
            GC.KeepAlive(control);
            double busquedas = (double)repeticiones * consultas.Length;
            int k = consultas.Length;

            return new ResultadoExperimento
            {
                Experimento = experimento, Id = id, Algoritmo = nombre, N = n, Escenario = e.ToString(), K = k,
                AlfaObjetivo = alfaObjetivo, AlfaReal = est.AlfaFinal, Capacidad = est.Capacidad,
                ComparacionesProm = (double)sumaComp / k, ComparacionesMax = maxComp, ComparacionesMin = minComp,
                IteracionesProm = (double)sumaIter / k, IteracionesMax = maxIter, ComparacionesLimiteProm = (double)sumaLim / k,
                Teoria = teoria, MetricaTeoria = metrica,
                NsReloj = relojMs * 1e6 / busquedas, NsCpu = cpuMs * 1e6 / busquedas,
                RelojMs = relojMs / repeticiones, CpuMs = cpuMs / repeticiones, Repeticiones = repeticiones,
                Colisiones = est.Colisiones, Redimensionamientos = est.Redimensionamientos, LongitudMaxCadena = est.LongitudMaxCadena,
                Verificado = verificado,
            };
        }
        finally
        {
            Instrumentacion.MedirTiempo = previo;
        }
    }

    /// <summary>Calentamiento del JIT con N = 2 000 (no se registra).</summary>
    private void Calentar()
    {
        ConjuntoPrueba c = GeneradorClaves.Generar(2_000, 100, _config.Semilla);
        foreach (string id in Algoritmos())
        {
            _ = MedirMetodo("Calentamiento", id, c, 0).ToList();
        }
    }

    private List<string> Algoritmos() =>
        _config.Algoritmos.Count == 0 ? [.. Catalogo.Fichas.Select(f => f.Id)] : [.. Catalogo.Fichas.Select(f => f.Id).Where(_config.Algoritmos.Contains)];

    private static string LeerCpu()
    {
        try
        {
            string? l = File.ReadLines("/proc/cpuinfo").FirstOrDefault(x => x.StartsWith("model name", StringComparison.Ordinal));
            return l?.Split(':', 2)[1].Trim() ?? RuntimeInformation.ProcessArchitecture.ToString();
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
