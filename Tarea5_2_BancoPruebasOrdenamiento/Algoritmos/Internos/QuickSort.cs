namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

/// <summary>
/// Quicksort <b>iterativo e híbrido</b>, diseñado para no desbordar la pila con N = 100 000 en datos
/// ordenados o inversos:
/// <list type="number">
/// <item><b>Pivote mediana de tres</b> (a[lo], a[medio], a[hi]): en datos ordenados o inversos la
/// mediana es exactamente el elemento central, así que cada partición divide a la mitad.</item>
/// <item><b>Partición de Hoare</b>: dos índices que avanzan desde los extremos. Hace en promedio
/// unas 3 veces menos intercambios que Lomuto y maneja bien los duplicados.</item>
/// <item><b>Pila explícita en el heap</b>, en lugar de recursión, y siempre se procesa primero la
/// partición <b>más pequeña</b> (la grande se apila). Así la pila nunca supera ⌈log₂ n⌉ entradas,
/// incluso en el peor caso, y nunca puede ocurrir un <c>StackOverflowException</c>.</item>
/// <item><b>Corte a inserción</b> para subarreglos de ≤ <see cref="UmbralInsercion"/> elementos, donde
/// el ordenamiento por inserción es más rápido que seguir particionando.</item>
/// </list>
/// Tiempo: Ω(n log n) · Θ(n log n) · O(n²) teórico (muy improbable con mediana de tres). Espacio
/// O(log n). No es estable.
/// </summary>
public sealed class QuickSort : IOrdenamientoInterno
{
    /// <summary>Tamaño máximo de subarreglo que se resuelve con inserción directa.</summary>
    public const int UmbralInsercion = 16;

    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; } = new("Quicksort", TipoOrdenamiento.Interno, "Divide y vencerás (partición)",
                                                "Ω(n log n)", "Θ(n log n)", "O(n²)", "O(log n)", Estable: false);

    /// <inheritdoc />
    public void Ordenar(int[] datos, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ArgumentNullException.ThrowIfNull(contadores);
        if (datos.Length < 2)
        {
            return;
        }

        // Pila explícita de intervalos [lo, hi]; 64 niveles bastan para cualquier int (log₂ 2³¹ < 32).
        Span<int> pilaLo = stackalloc int[64];
        Span<int> pilaHi = stackalloc int[64];
        int tope = 0;
        pilaLo[0] = 0;
        pilaHi[0] = datos.Length - 1;
        tope = 1;
        int profundidadMax = 1;

        while (tope > 0)
        {
            tope--;
            int lo = pilaLo[tope], hi = pilaHi[tope];

            while (hi - lo + 1 > UmbralInsercion)
            {
                int p = ParticionHoare(datos, lo, hi, contadores);

                // [lo, p] y [p+1, hi]: apilar la MAYOR, iterar sobre la MENOR.
                if (p - lo < hi - p)
                {
                    pilaLo[tope] = p + 1;
                    pilaHi[tope] = hi;
                    tope++;
                    hi = p;
                }
                else
                {
                    pilaLo[tope] = lo;
                    pilaHi[tope] = p;
                    tope++;
                    lo = p + 1;
                }

                profundidadMax = Math.Max(profundidadMax, tope);
            }

            Insercion(datos, lo, hi, contadores);
        }

        contadores.ProfundidadMaximaPila = Math.Max(contadores.ProfundidadMaximaPila, profundidadMax);
    }

    /// <summary>
    /// Partición de Hoare con pivote mediana de tres. Devuelve <c>j</c> tal que todo
    /// <c>a[lo..j] ≤ pivote ≤ a[j+1..hi]</c>, con ambas partes no vacías.
    /// </summary>
    private static int ParticionHoare(int[] a, int lo, int hi, Contadores c)
    {
        int medio = lo + ((hi - lo) / 2);

        // Mediana de tres: ordenar a[lo], a[medio], a[hi] (3 comparaciones como máximo).
        if (a[medio] < a[lo])
        {
            Intercambiar(a, medio, lo, c);
        }

        if (a[hi] < a[lo])
        {
            Intercambiar(a, hi, lo, c);
        }

        if (a[hi] < a[medio])
        {
            Intercambiar(a, hi, medio, c);
        }

        c.Comparaciones += 3;
        int pivote = a[medio];

        int i = lo - 1, j = hi + 1;
        long comparaciones = 0;
        while (true)
        {
            do
            {
                i++;
                comparaciones++;
            }
            while (a[i] < pivote);

            do
            {
                j--;
                comparaciones++;
            }
            while (a[j] > pivote);

            if (i >= j)
            {
                c.Comparaciones += comparaciones;
                return j;
            }

            Intercambiar(a, i, j, c);
        }
    }

    /// <summary>Inserción directa sobre <c>a[lo..hi]</c> (subarreglos pequeños). Cuenta desplazamientos como escrituras.</summary>
    private static void Insercion(int[] a, int lo, int hi, Contadores c)
    {
        for (int i = lo + 1; i <= hi; i++)
        {
            int x = a[i];
            int j = i - 1;
            while (j >= lo)
            {
                c.Comparaciones++;
                if (a[j] <= x)
                {
                    break;
                }

                a[j + 1] = a[j];
                c.Escrituras++;
                j--;
            }

            if (j + 1 != i)
            {
                a[j + 1] = x;
                c.Escrituras++;
            }
        }
    }

    private static void Intercambiar(int[] a, int i, int j, Contadores c)
    {
        (a[i], a[j]) = (a[j], a[i]);
        c.Intercambios++;
        c.Escrituras += 2;
    }
}
