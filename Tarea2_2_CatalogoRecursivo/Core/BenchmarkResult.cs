namespace Tarea2_2_CatalogoRecursivo.Core;

/// <summary>
/// Resultado de comparar la versión recursiva contra la iterativa de un algoritmo.
/// </summary>
/// <param name="Algoritmo">Nombre del ejercicio.</param>
/// <param name="Entrada">Descripción de la entrada usada.</param>
/// <param name="ResultadoRecursivo">Valor devuelto por la versión recursiva.</param>
/// <param name="ResultadoIterativo">Valor devuelto por la versión iterativa.</param>
/// <param name="TicksRecursivo">Ticks de <see cref="System.Diagnostics.Stopwatch"/> promedio por ejecución recursiva.</param>
/// <param name="TicksIterativo">Ticks de <see cref="System.Diagnostics.Stopwatch"/> promedio por ejecución iterativa.</param>
/// <param name="LlamadasRecursivas">Total de llamadas a la función recursiva.</param>
/// <param name="ProfundidadMaxima">Profundidad máxima alcanzada en el Call Stack.</param>
/// <param name="ComplejidadRecursiva">Big-O teórico de la versión recursiva.</param>
/// <param name="ComplejidadIterativa">Big-O teórico de la versión iterativa.</param>
/// <param name="Repeticiones">Número mínimo de repeticiones promediadas.</param>
public sealed record BenchmarkResult(
    string Algoritmo,
    string Entrada,
    long ResultadoRecursivo,
    long ResultadoIterativo,
    double TicksRecursivo,
    double TicksIterativo,
    long LlamadasRecursivas,
    int ProfundidadMaxima,
    Complejidad ComplejidadRecursiva,
    Complejidad ComplejidadIterativa,
    int Repeticiones)
{
    /// <summary>Indica si ambos enfoques produjeron el mismo resultado.</summary>
    public bool ResultadosCoinciden => ResultadoRecursivo == ResultadoIterativo;

    /// <summary>Tiempo promedio de la versión recursiva en microsegundos (µs).</summary>
    public double MicrosegundosRecursivo => Benchmarker.TicksAMicrosegundos(TicksRecursivo);

    /// <summary>Tiempo promedio de la versión iterativa en microsegundos (µs).</summary>
    public double MicrosegundosIterativo => Benchmarker.TicksAMicrosegundos(TicksIterativo);

    /// <summary>Cuántas veces más tarda la versión recursiva respecto a la iterativa.</summary>
    public double FactorRecursivoSobreIterativo =>
        TicksIterativo > 0 ? TicksRecursivo / TicksIterativo : double.PositiveInfinity;
}
