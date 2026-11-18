using Tarea2_2_CatalogoRecursivo.Core;

namespace Tarea2_2_CatalogoRecursivo.Ejercicios;

/// <summary>
/// Sucesión de Fibonacci: 0, 1, 1, 2, 3, 5, 8, 13…
/// </summary>
public sealed class Fibonacci : IEjercicioRecursivo
{
    /// <summary>
    /// Límite seguro: la versión recursiva es O(2ⁿ); con n = 30 ya hace ~2.7 millones de llamadas.
    /// </summary>
    public const int MaximoN = 30;

    /// <summary>Límite recomendado para mostrar la prueba de escritorio.</summary>
    public const int MaximoTraza = 6;

    /// <inheritdoc />
    public string Nombre => "Fibonacci";

    /// <inheritdoc />
    public string Descripcion => "F(n) = F(n − 1) + F(n − 2)";

    /// <inheritdoc />
    public string CasoBase => "n ≤ 1 → n  (F(0) = 0, F(1) = 1)";

    /// <inheritdoc />
    public string CasoRecursivo => "Fibonacci(n − 1) + Fibonacci(n − 2)";

    /// <inheritdoc />
    public Complejidad ComplejidadRecursiva { get; } = new("O(2ⁿ)", "O(n)");

    /// <inheritdoc />
    public Complejidad ComplejidadIterativa { get; } = new("O(n)", "O(1)");

    /// <summary>Calcula F(n) de forma recursiva (árbol binario de llamadas).</summary>
    /// <param name="n">Índice entre 0 y <see cref="MaximoN"/>.</param>
    /// <param name="traza">Trazador opcional del Call Stack.</param>
    public long Recursivo(int n, CallStackTracer? traza = null)
    {
        Validar(n);
        return Calcular(n, traza);
    }

    /// <summary>Calcula F(n) recorriendo la sucesión con dos variables.</summary>
    public long Iterativo(int n)
    {
        Validar(n);
        long anterior = 0, actual = 1;
        if (n == 0)
            return 0;

        for (int i = 2; i <= n; i++)
            (anterior, actual) = (actual, anterior + actual);
        return actual;
    }

    private static long Calcular(int n, CallStackTracer? traza)
    {
        traza?.Push($"Fibonacci({n})");

        // ───────── CASO BASE ─────────
        // F(0) = 0 y F(1) = 1: se retorna n directamente.
        if (n <= 1)
        {
            traza?.CasoBase($"n = {n} ≤ 1 → retorna {n}");
            traza?.Pop((long)n);
            return n;
        }

        // ───────── CASO RECURSIVO ─────────
        // Dos llamadas por nivel: por eso el número de llamadas crece como 2ⁿ.
        long resultado = Calcular(n - 1, traza) + Calcular(n - 2, traza);
        traza?.Pop(resultado);
        return resultado;
    }

    private static void Validar(int n)
    {
        if (n is < 0 or > MaximoN)
            throw new ArgumentOutOfRangeException(nameof(n), $"n debe estar entre 0 y {MaximoN}.");
    }
}
