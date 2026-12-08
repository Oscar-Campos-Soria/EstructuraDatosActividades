using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;

namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>Condición inicial del conjunto de datos.</summary>
public enum Condicion
{
    /// <summary>Distribución uniforme en [−1 000 000, 1 000 000] con semilla fija (incluye negativos y duplicados).</summary>
    Aleatorio,

    /// <summary>1, 2, …, N.</summary>
    Ordenado,

    /// <summary>N, N−1, …, 1.</summary>
    Inverso,
}

/// <summary>Resultado de una ejecución (algoritmo × condición × N).</summary>
public sealed record ResultadoEjecucion
{
    /// <summary>Identificador del algoritmo (p. ej. <c>quicksort</c>).</summary>
    public required string Id { get; init; }

    /// <summary>Nombre visible.</summary>
    public required string Algoritmo { get; init; }

    /// <summary>Interno o Externo.</summary>
    public required string Tipo { get; init; }

    /// <summary>Condición inicial.</summary>
    public required string Condicion { get; init; }

    /// <summary>Número de elementos.</summary>
    public required int N { get; init; }

    /// <summary>Tiempo de reloj (Stopwatch) en milisegundos.</summary>
    public required double TiempoRelojMs { get; init; }

    /// <summary>Tiempo de CPU del proceso (Process.TotalProcessorTime) en milisegundos.</summary>
    public required double TiempoCpuMs { get; init; }

    /// <summary>Comparaciones entre claves.</summary>
    public required long Comparaciones { get; init; }

    /// <summary>Escrituras de elementos (en memoria o en disco).</summary>
    public required long Escrituras { get; init; }

    /// <summary>Intercambios explícitos.</summary>
    public required long Intercambios { get; init; }

    /// <summary>Elementos leídos de disco (externos).</summary>
    public required long LecturasDisco { get; init; }

    /// <summary>Pasadas sobre los datos.</summary>
    public required int Pasadas { get; init; }

    /// <summary>Profundidad máxima de la pila explícita (Quicksort).</summary>
    public required int ProfundidadPila { get; init; }

    /// <summary><c>true</c> si la salida quedó ordenada y es una permutación exacta de la entrada.</summary>
    public required bool Verificado { get; init; }

    /// <summary>Repeticiones realizadas (se reporta el mejor tiempo; 1 si la ejecución dura ≥ 50 ms).</summary>
    public int Repeticiones { get; init; } = 1;

    /// <summary>Notas (p. ej. rachas naturales iniciales).</summary>
    public string Observacion { get; init; } = string.Empty;
}

/// <summary>Metadatos del equipo donde se ejecutó el banco.</summary>
/// <param name="Fecha">Fecha y hora local.</param>
/// <param name="SistemaOperativo">Descripción del SO.</param>
/// <param name="Procesador">Modelo de CPU (de /proc/cpuinfo en Linux).</param>
/// <param name="NucleosLogicos">Procesadores lógicos.</param>
/// <param name="Runtime">Versión de .NET.</param>
/// <param name="Compilacion">Debug o Release.</param>
/// <param name="Semilla">Semilla del generador aleatorio.</param>
/// <param name="BuferBytes">Búfer de E/S por archivo en los algoritmos externos.</param>
public sealed record EntornoEjecucion(string Fecha, string SistemaOperativo, string Procesador, int NucleosLogicos, string Runtime,
                                      string Compilacion, int Semilla, int BuferBytes);

/// <summary>Configuración de una corrida del banco de pruebas.</summary>
public sealed class ConfiguracionBanco
{
    /// <summary>Tamaños para los algoritmos internos.</summary>
    public IReadOnlyList<int> TamanosInternos { get; init; } = [10_000, 50_000, 100_000];

    /// <summary>
    /// Tamaños para los algoritmos externos. Por defecto son los mismos: con búfer de 4 KiB y
    /// ⌈log₂ n⌉ pasadas, 100 000 enteros (400 KB) se ordenan en disco en menos de un segundo. Para
    /// archivos mucho mayores se puede configurar aparte (<c>--externos 1000000</c>).
    /// </summary>
    public IReadOnlyList<int> TamanosExternos { get; init; } = [10_000, 50_000, 100_000];

    /// <summary>Condiciones iniciales a probar.</summary>
    public IReadOnlyList<Condicion> Condiciones { get; init; } = [Condicion.Aleatorio, Condicion.Ordenado, Condicion.Inverso];

    /// <summary>Identificadores de algoritmos a ejecutar (vacío = todos).</summary>
    public IReadOnlyList<string> Algoritmos { get; init; } = [];

    /// <summary>Semilla del generador aleatorio (reproducible).</summary>
    public int Semilla { get; init; } = 2026;

    /// <summary>Carpeta donde se escriben los archivos auxiliares de los externos.</summary>
    public string DirectorioTrabajo { get; init; } = Path.Combine(Directory.GetCurrentDirectory(), "resultados", "trabajo");
}
