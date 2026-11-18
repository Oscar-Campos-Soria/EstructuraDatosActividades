using Tarea2_2_CatalogoRecursivo.Core;

namespace Tarea2_2_CatalogoRecursivo.Ejercicios;

/// <summary>
/// Suma de todos los elementos de un arreglo de enteros.
/// </summary>
public sealed class SumaArreglo : IEjercicioRecursivo
{
    /// <summary>Límite seguro de longitud: cada elemento agrega un marco al Call Stack.</summary>
    public const int MaximoLongitud = 5_000;

    /// <summary>Límite recomendado para mostrar la prueba de escritorio.</summary>
    public const int MaximoTraza = 8;

    /// <inheritdoc />
    public string Nombre => "Suma de arreglo";

    /// <inheritdoc />
    public string Descripcion => "Suma(a, i) = a[i] + Suma(a, i + 1)";

    /// <inheritdoc />
    public string CasoBase => "i = longitud → 0  (no quedan elementos)";

    /// <inheritdoc />
    public string CasoRecursivo => "a[i] + Suma(a, i + 1)";

    /// <inheritdoc />
    public Complejidad ComplejidadRecursiva { get; } = new("O(n)", "O(n)");

    /// <inheritdoc />
    public Complejidad ComplejidadIterativa { get; } = new("O(n)", "O(1)");

    /// <summary>Suma el arreglo de forma recursiva desde el índice 0.</summary>
    /// <param name="arreglo">Arreglo con a lo más <see cref="MaximoLongitud"/> elementos.</param>
    /// <param name="traza">Trazador opcional del Call Stack.</param>
    public long Recursivo(int[] arreglo, CallStackTracer? traza = null)
    {
        Validar(arreglo);
        return Sumar(arreglo, 0, traza);
    }

    /// <summary>Suma el arreglo con un ciclo <c>foreach</c>.</summary>
    public long Iterativo(int[] arreglo)
    {
        Validar(arreglo);
        long suma = 0;
        foreach (int valor in arreglo)
            suma += valor;
        return suma;
    }

    private static long Sumar(int[] arreglo, int indice, CallStackTracer? traza)
    {
        traza?.Push($"Suma(i={indice})");

        // ───────── CASO BASE ─────────
        // El índice salió del arreglo: no hay nada más que sumar.
        if (indice >= arreglo.Length)
        {
            traza?.CasoBase($"i = {indice} = longitud → retorna 0");
            traza?.Pop(0L);
            return 0;
        }

        // ───────── CASO RECURSIVO ─────────
        // Elemento actual + suma del resto del arreglo.
        traza?.Accion($"a[{indice}] = {arreglo[indice]} + Suma(i={indice + 1})");
        long resultado = arreglo[indice] + Sumar(arreglo, indice + 1, traza);
        traza?.Pop(resultado);
        return resultado;
    }

    private static void Validar(int[] arreglo)
    {
        ArgumentNullException.ThrowIfNull(arreglo);
        if (arreglo.Length > MaximoLongitud)
            throw new ArgumentOutOfRangeException(nameof(arreglo), $"El arreglo admite a lo más {MaximoLongitud} elementos.");
    }
}
