namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

/// <summary>Secuencia de incrementos (brechas o <i>gaps</i>) de ShellSort.</summary>
public enum SecuenciaShell
{
    /// <summary>Shell (1959): n/2, n/4, …, 1. Peor caso Θ(n²).</summary>
    Shell,

    /// <summary>Knuth (1973): 1, 4, 13, 40, … (h = 3h + 1). Peor caso O(n^1.5).</summary>
    Knuth,

    /// <summary>Ciura (2001): 1, 4, 10, 23, 57, 132, 301, 701, 1750, extendida con ×2.25. La mejor empírica conocida.</summary>
    Ciura,
}

/// <summary>
/// ShellSort: ordenamiento por inserción con <b>brechas decrecientes</b>. Con brecha h, los elementos
/// separados h posiciones forman subsecuencias que se ordenan por inserción. Las brechas grandes
/// mueven rápido los elementos lejanos, y la última (h = 1) es una inserción sobre un arreglo casi
/// ordenado, donde la inserción es casi lineal.
/// <para>La complejidad depende de la secuencia: Θ(n²) con Shell, O(n^1.5) con Knuth y ≈ O(n^1.25)
/// empírico con Ciura. Mejor caso Ω(n log n) (datos ordenados: una pasada lineal por brecha).
/// Espacio O(1). No es estable (las brechas cruzan claves iguales).</para>
/// </summary>
public sealed class ShellSort : IOrdenamientoInterno
{
    private static readonly int[] Ciura = [1, 4, 10, 23, 57, 132, 301, 701, 1750];

    /// <summary>Crea el algoritmo con la secuencia indicada (Ciura por defecto).</summary>
    public ShellSort(SecuenciaShell secuencia = SecuenciaShell.Ciura)
    {
        Secuencia = secuencia;
        (string promedio, string peor) = secuencia switch
        {
            SecuenciaShell.Shell => ("Θ(n^1.5)", "O(n²)"),
            SecuenciaShell.Knuth => ("≈ Θ(n^1.25)", "O(n^1.5)"),
            _ => ("≈ Θ(n^1.2) (empírico)", "no demostrado (≤ O(n^1.5) obs.)"),
        };
        Ficha = new FichaAlgoritmo($"ShellSort ({secuencia})", TipoOrdenamiento.Interno, "Inserción con brechas decrecientes",
                                   "Ω(n log n)", promedio, peor, "O(1)", Estable: false);
    }

    /// <summary>Secuencia de brechas usada.</summary>
    public SecuenciaShell Secuencia { get; }

    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; }

    /// <summary>Brechas a usar para <paramref name="n"/> elementos, de la mayor a la menor (termina en 1).</summary>
    public static int[] Brechas(SecuenciaShell secuencia, int n)
    {
        var brechas = new List<int>();
        switch (secuencia)
        {
            case SecuenciaShell.Shell:
                for (int h = n / 2; h > 0; h /= 2)
                {
                    brechas.Add(h);
                }

                break;

            case SecuenciaShell.Knuth:
                int k = 1;
                while (k < Math.Max(1, n / 3) + 1)
                {
                    brechas.Add(k);
                    k = (3 * k) + 1;
                }

                brechas.Reverse();
                break;

            default:
                foreach (int c in Ciura)
                {
                    if (c < n || c == 1)
                    {
                        brechas.Add(c);
                    }
                }

                double siguiente = Ciura[^1];
                while ((siguiente = Math.Floor(siguiente * 2.25)) < n)
                {
                    brechas.Add((int)siguiente);
                }

                brechas.Reverse();
                break;
        }

        if (brechas.Count == 0 || brechas[^1] != 1)
        {
            brechas.Add(1);
        }

        return [.. brechas];
    }

    /// <inheritdoc />
    public void Ordenar(int[] datos, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ArgumentNullException.ThrowIfNull(contadores);
        int n = datos.Length;
        if (n < 2)
        {
            return;
        }

        long comparaciones = 0, escrituras = 0;
        foreach (int h in Brechas(Secuencia, n))
        {
            contadores.Pasadas++;

            // Inserción con paso h: cada elemento retrocede de h en h hasta su lugar.
            for (int i = h; i < n; i++)
            {
                int x = datos[i];
                int j = i;
                while (j >= h)
                {
                    comparaciones++;
                    if (datos[j - h] <= x)
                    {
                        break;
                    }

                    datos[j] = datos[j - h];
                    escrituras++;
                    j -= h;
                }

                if (j != i)
                {
                    datos[j] = x;
                    escrituras++;
                }
            }
        }

        contadores.Comparaciones += comparaciones;
        contadores.Escrituras += escrituras;
    }
}
