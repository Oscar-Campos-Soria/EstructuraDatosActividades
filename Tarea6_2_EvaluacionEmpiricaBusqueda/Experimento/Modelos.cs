namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>Tipo de consulta del lote.</summary>
public enum Escenario
{
    /// <summary>Claves que sí existen (elegidas al azar del conjunto).</summary>
    Exitosa,

    /// <summary>Claves que no existen (garantizado por construcción).</summary>
    Fallida,
}

/// <summary>Fila de resultados (CSV/JSON). Una fila por algoritmo × N × escenario, o por construcción de la estructura.</summary>
public sealed record ResultadoExperimento
{
    /// <summary>"Tamano" (variación de N), "FactorCarga" (variación de α) o "Construccion".</summary>
    public required string Experimento { get; init; }

    /// <summary>Identificador del algoritmo.</summary>
    public required string Id { get; init; }

    /// <summary>Nombre visible.</summary>
    public required string Algoritmo { get; init; }

    /// <summary>Tamaño del conjunto.</summary>
    public required int N { get; init; }

    /// <summary>"Exitosa", "Fallida" o "Construccion".</summary>
    public required string Escenario { get; init; }

    /// <summary>Consultas del lote (K).</summary>
    public int K { get; init; }

    /// <summary>α objetivo del experimento de factor de carga (0 si no aplica).</summary>
    public double AlfaObjetivo { get; init; }

    /// <summary>α real = n / m de la tabla (0 si no es hash).</summary>
    public double AlfaReal { get; init; }

    /// <summary>Cubetas/celdas m (0 si no es hash).</summary>
    public int Capacidad { get; init; }

    /// <summary>Comparaciones de clave promedio por búsqueda.</summary>
    public double ComparacionesProm { get; init; }

    /// <summary>Máximo de comparaciones en el lote.</summary>
    public long ComparacionesMax { get; init; }

    /// <summary>Mínimo de comparaciones en el lote.</summary>
    public long ComparacionesMin { get; init; }

    /// <summary>Iteraciones/sondas promedio.</summary>
    public double IteracionesProm { get; init; }

    /// <summary>Máximo de iteraciones/sondas.</summary>
    public long IteracionesMax { get; init; }

    /// <summary>Comparaciones de control del índice promedio (secuencial: lo que ahorra el centinela).</summary>
    public double ComparacionesLimiteProm { get; init; }

    /// <summary>Valor esperado según la teoría (Tarea 6.1).</summary>
    public double Teoria { get; init; }

    /// <summary>A qué métrica se refiere <see cref="Teoria"/>: "comparaciones" o "sondas".</summary>
    public string MetricaTeoria { get; init; } = string.Empty;

    /// <summary>Tiempo de reloj promedio por búsqueda (ns).</summary>
    public double NsReloj { get; init; }

    /// <summary>Tiempo de CPU promedio por búsqueda (ns).</summary>
    public double NsCpu { get; init; }

    /// <summary>Tiempo de reloj total (ms): de un lote de K búsquedas, o de la construcción.</summary>
    public double RelojMs { get; init; }

    /// <summary>Tiempo de CPU total (ms) del lote o de la construcción.</summary>
    public double CpuMs { get; init; }

    /// <summary>Repeticiones del lote que se promediaron para el tiempo.</summary>
    public int Repeticiones { get; init; }

    /// <summary>Colisiones al insertar las N claves (tablas hash).</summary>
    public long Colisiones { get; init; }

    /// <summary>Redimensionamientos (rehashing) durante la construcción.</summary>
    public int Redimensionamientos { get; init; }

    /// <summary>Cadena más larga (encadenamiento).</summary>
    public int LongitudMaxCadena { get; init; }

    /// <summary>Todas las respuestas del lote fueron correctas (verificadas contra el conjunto).</summary>
    public bool Verificado { get; init; }

    /// <summary>Notas.</summary>
    public string Observacion { get; init; } = string.Empty;
}

/// <summary>Datos del equipo.</summary>
/// <param name="Fecha">Fecha local.</param>
/// <param name="SistemaOperativo">SO.</param>
/// <param name="Procesador">Modelo de CPU.</param>
/// <param name="NucleosLogicos">Hilos lógicos.</param>
/// <param name="Runtime">Versión de .NET.</param>
/// <param name="Compilacion">Debug/Release.</param>
/// <param name="Semilla">Semilla aleatoria.</param>
/// <param name="K">Consultas por lote.</param>
public sealed record EntornoEjecucion(string Fecha, string SistemaOperativo, string Procesador, int NucleosLogicos, string Runtime,
                                      string Compilacion, int Semilla, int K);

/// <summary>Documento completo exportado a JSON.</summary>
/// <param name="Entorno">Equipo y parámetros.</param>
/// <param name="Resultados">Filas.</param>
public sealed record InformeExperimento(EntornoEjecucion Entorno, IReadOnlyList<ResultadoExperimento> Resultados);

/// <summary>Configuración del experimento.</summary>
public sealed class ConfiguracionExperimento
{
    /// <summary>Tamaños N.</summary>
    public IReadOnlyList<int> Tamanos { get; init; } = [1_000, 10_000, 50_000, 100_000];

    /// <summary>Consultas por lote K.</summary>
    public int K { get; init; } = 1_000;

    /// <summary>Semilla del generador.</summary>
    public int Semilla { get; init; } = 2026;

    /// <summary>Factores de carga objetivo del experimento de α.</summary>
    public IReadOnlyList<double> Alfas { get; init; } = [0.25, 0.50, 0.75, 0.90];

    /// <summary>N fijo del experimento de α.</summary>
    public int NAlfa { get; init; } = 50_000;

    /// <summary>Algoritmos (vacío = todos).</summary>
    public IReadOnlyList<string> Algoritmos { get; init; } = [];

    /// <summary>Ejecutar también el experimento de factor de carga.</summary>
    public bool IncluirFactorCarga { get; init; } = true;
}
