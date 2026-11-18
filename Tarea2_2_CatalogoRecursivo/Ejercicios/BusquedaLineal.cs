using Tarea2_2_CatalogoRecursivo.Core;

namespace Tarea2_2_CatalogoRecursivo.Ejercicios;

/// <summary>
/// Búsqueda lineal: recorre el arreglo hasta encontrar el valor buscado.
/// </summary>
public sealed class BusquedaLineal : IEjercicioRecursivo
{
    /// <summary>Límite seguro de longitud: cada elemento agrega un marco al Call Stack.</summary>
    public const int MaximoLongitud = 5_000;

    /// <summary>Límite recomendado para mostrar la prueba de escritorio.</summary>
    public const int MaximoTraza = 8;

    /// <inheritdoc />
    public string Nombre => "Búsqueda lineal";

    /// <inheritdoc />
    public string Descripcion => "Buscar(a, x, i): ¿a[i] = x? si no, Buscar(a, x, i + 1)";

    /// <inheritdoc />
    public string CasoBase => "i = longitud → −1 (no existe)  ·  a[i] = x → i (encontrado)";

    /// <inheritdoc />
    public string CasoRecursivo => "Buscar(a, x, i + 1)";

    /// <inheritdoc />
    public Complejidad ComplejidadRecursiva { get; } = new("O(n)", "O(n)");

    /// <inheritdoc />
    public Complejidad ComplejidadIterativa { get; } = new("O(n)", "O(1)");

    /// <summary>Busca <paramref name="valor"/> de forma recursiva.</summary>
    /// <param name="arreglo">Arreglo con a lo más <see cref="MaximoLongitud"/> elementos.</param>
    /// <param name="valor">Valor a buscar.</param>
    /// <param name="traza">Trazador opcional del Call Stack.</param>
    /// <returns>Índice de la primera aparición o −1 si no existe.</returns>
    public long Recursivo(int[] arreglo, int valor, CallStackTracer? traza = null)
    {
        Validar(arreglo);
        return Buscar(arreglo, valor, 0, traza);
    }

    /// <summary>Busca <paramref name="valor"/> con un ciclo <c>for</c>.</summary>
    /// <returns>Índice de la primera aparición o −1 si no existe.</returns>
    public long Iterativo(int[] arreglo, int valor)
    {
        Validar(arreglo);
        for (int i = 0; i < arreglo.Length; i++)
        {
            if (arreglo[i] == valor)
                return i;
        }
        return -1;
    }

    private static long Buscar(int[] arreglo, int valor, int indice, CallStackTracer? traza)
    {
        traza?.Push($"Buscar(x={valor}, i={indice})");

        // ───────── CASO BASE 1 ─────────
        // Se recorrió todo el arreglo sin encontrar el valor.
        if (indice >= arreglo.Length)
        {
            traza?.CasoBase($"i = {indice} = longitud → no encontrado, retorna −1");
            traza?.Pop(-1L);
            return -1;
        }

        // ───────── CASO BASE 2 ─────────
        // El elemento actual es el buscado.
        if (arreglo[indice] == valor)
        {
            traza?.CasoBase($"a[{indice}] = {valor} → encontrado, retorna {indice}");
            traza?.Pop((long)indice);
            return indice;
        }

        // ───────── CASO RECURSIVO ─────────
        // Se descarta la posición actual y se busca en el resto.
        traza?.Accion($"a[{indice}] = {arreglo[indice]} ≠ {valor} → Buscar(i={indice + 1})");
        long resultado = Buscar(arreglo, valor, indice + 1, traza);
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
