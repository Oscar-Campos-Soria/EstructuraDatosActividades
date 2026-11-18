using System.Diagnostics;

namespace Tarea2_2_CatalogoRecursivo.Core;

/// <summary>
/// Mide y compara las versiones recursiva e iterativa de un algoritmo
/// usando <see cref="Stopwatch"/>.
/// </summary>
public static class Benchmarker
{
    /// <summary>Repeticiones usadas para promediar el tiempo de ejecución.</summary>
    public const int RepeticionesPorDefecto = 20;

    /// <summary>
    /// Ejecuta ambas versiones, valida que coincidan y obtiene las métricas.
    /// </summary>
    /// <param name="ejercicio">Ejercicio que aporta nombre y complejidades.</param>
    /// <param name="entrada">Descripción legible de la entrada.</param>
    /// <param name="recursivo">Versión recursiva; recibe un trazador opcional.</param>
    /// <param name="iterativo">Versión iterativa.</param>
    /// <param name="repeticiones">Repeticiones a promediar.</param>
    public static BenchmarkResult Comparar(
        IEjercicioRecursivo ejercicio,
        string entrada,
        Func<CallStackTracer?, long> recursivo,
        Func<long> iterativo,
        int repeticiones = RepeticionesPorDefecto)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(repeticiones, 1);

        // 1) Métricas estructurales: el trazador en modo conteo registra llamadas y profundidad.
        var contador = new CallStackTracer(registrarEventos: false);
        long resultadoRecursivo = recursivo(contador);
        long resultadoIterativo = iterativo();

        // 2) Calentamiento: fuerza la compilación JIT antes de medir.
        recursivo(null);
        iterativo();

        // 3) Medición de tiempo sin trazador (sin sobrecosto de instrumentación).
        double ticksRecursivo = MedirTicksPromedio(() => recursivo(null), repeticiones);
        double ticksIterativo = MedirTicksPromedio(iterativo, repeticiones);

        return new BenchmarkResult(
            ejercicio.Nombre,
            entrada,
            resultadoRecursivo,
            resultadoIterativo,
            ticksRecursivo,
            ticksIterativo,
            contador.TotalLlamadas,
            contador.ProfundidadMaxima,
            ejercicio.ComplejidadRecursiva,
            ejercicio.ComplejidadIterativa,
            repeticiones);
    }

    /// <summary>Convierte ticks de <see cref="Stopwatch"/> a microsegundos.</summary>
    public static double TicksAMicrosegundos(double ticks) => ticks * 1_000_000.0 / Stopwatch.Frequency;

    /// <summary>Tiempo mínimo de medición para reducir el ruido en algoritmos muy rápidos.</summary>
    private static readonly long TicksMinimos = Stopwatch.Frequency / 200; // 5 ms

    private static double MedirTicksPromedio(Func<long> accion, int repeticiones)
    {
        long sumidero = 0; // Evita que el JIT descarte el cálculo por no usarse.
        long ejecuciones = 0;
        var cronometro = Stopwatch.StartNew();

        // Se ejecuta al menos 'repeticiones' veces y hasta acumular el tiempo mínimo.
        while (ejecuciones < repeticiones || cronometro.ElapsedTicks < TicksMinimos)
        {
            sumidero ^= accion();
            ejecuciones++;
        }
        cronometro.Stop();

        GC.KeepAlive(sumidero);
        return (double)cronometro.ElapsedTicks / ejecuciones;
    }
}
