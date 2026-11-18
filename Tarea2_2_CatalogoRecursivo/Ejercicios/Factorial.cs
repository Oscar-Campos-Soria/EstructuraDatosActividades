using Tarea2_2_CatalogoRecursivo.Core;

namespace Tarea2_2_CatalogoRecursivo.Ejercicios;

/// <summary>
/// Factorial de un número natural: n! = n × (n − 1) × … × 1.
/// </summary>
public sealed class Factorial : IEjercicioRecursivo
{
    /// <summary>Límite seguro: 21! ya no cabe en un <see cref="long"/>.</summary>
    public const int MaximoN = 20;

    /// <summary>Límite recomendado para mostrar la prueba de escritorio.</summary>
    public const int MaximoTraza = 8;

    /// <inheritdoc />
    public string Nombre => "Factorial";

    /// <inheritdoc />
    public string Descripcion => "n! = n × (n − 1)!";

    /// <inheritdoc />
    public string CasoBase => "n ≤ 1 → 1  (0! = 1! = 1)";

    /// <inheritdoc />
    public string CasoRecursivo => "n × Factorial(n − 1)";

    /// <inheritdoc />
    public Complejidad ComplejidadRecursiva { get; } = new("O(n)", "O(n)");

    /// <inheritdoc />
    public Complejidad ComplejidadIterativa { get; } = new("O(n)", "O(1)");

    /// <summary>Calcula n! de forma recursiva.</summary>
    /// <param name="n">Número entre 0 y <see cref="MaximoN"/>.</param>
    /// <param name="traza">Trazador opcional del Call Stack.</param>
    public long Recursivo(int n, CallStackTracer? traza = null)
    {
        Validar(n);
        return Calcular(n, traza);
    }

    /// <summary>Calcula n! con un ciclo <c>for</c>.</summary>
    public long Iterativo(int n)
    {
        Validar(n);
        long resultado = 1;
        for (int i = 2; i <= n; i++)
            resultado *= i;
        return resultado;
    }

    private static long Calcular(int n, CallStackTracer? traza)
    {
        traza?.Push($"Factorial({n})");

        // ───────── CASO BASE ─────────
        // 0! = 1! = 1: aquí la recursión se detiene.
        if (n <= 1)
        {
            traza?.CasoBase($"n = {n} ≤ 1 → retorna 1");
            traza?.Pop(1L);
            return 1;
        }

        // ───────── CASO RECURSIVO ─────────
        // El problema se reduce a (n − 1) y se multiplica al regresar (POP).
        long resultado = n * Calcular(n - 1, traza);
        traza?.Pop(resultado);
        return resultado;
    }

    private static void Validar(int n)
    {
        if (n is < 0 or > MaximoN)
            throw new ArgumentOutOfRangeException(nameof(n), $"n debe estar entre 0 y {MaximoN}.");
    }
}
