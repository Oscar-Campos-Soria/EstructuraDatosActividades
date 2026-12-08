namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;

/// <summary>
/// <b>Intercalación (merge) de archivos ordenados.</b> Fusiona k archivos que ya están ordenados en un
/// único archivo ordenado, leyendo cada uno <b>secuencialmente</b> con un búfer pequeño. En RAM solo
/// vive el elemento actual de cada archivo (más los búferes de E/S): memoria O(k), sin importar el
/// tamaño de los archivos.
/// <para>En cada paso se elige el menor entre los k elementos actuales (k − 1 comparaciones con
/// selección lineal; con k grande convendría un montículo, O(log k)). Se escribe y se avanza en ese
/// archivo. Ante empates se toma el archivo de menor índice, lo que hace la intercalación <b>estable</b>.</para>
/// <para>Tiempo Θ(n·(k−1)) comparaciones (2 archivos: entre min(n₁, n₂) y n₁ + n₂ − 1). E/S: una
/// lectura y una escritura por elemento.</para>
/// </summary>
public sealed class IntercalacionExterna
{
    /// <summary>Ficha técnica.</summary>
    public FichaAlgoritmo Ficha { get; } = new("Intercalación", TipoOrdenamiento.Externo, "Mezcla de archivos ordenados (merge)",
                                                "Ω(n)", "Θ(n)", "O(n)", "O(k) + búferes", Estable: true);

    /// <summary>Intercala dos archivos ordenados (<paramref name="f1"/>, <paramref name="f2"/>) en <paramref name="salida"/>.</summary>
    public void Intercalar(string f1, string f2, string salida, Contadores contadores) =>
        IntercalarVarios([f1, f2], salida, contadores);

    /// <summary>Intercalación multivía (k-way merge) de los archivos ordenados <paramref name="entradas"/>.</summary>
    public void IntercalarVarios(IReadOnlyList<string> entradas, string salida, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(entradas);
        ArgumentNullException.ThrowIfNull(contadores);
        var lectores = new LectorEnteros[entradas.Count];
        try
        {
            for (int i = 0; i < lectores.Length; i++)
            {
                lectores[i] = new LectorEnteros(entradas[i], contadores);
            }

            using var escritor = new EscritorEnteros(salida, contadores);
            long comparaciones = 0;
            while (true)
            {
                // Selección del menor elemento actual entre los archivos no terminados.
                int menor = -1;
                for (int i = 0; i < lectores.Length; i++)
                {
                    if (lectores[i].Fin)
                    {
                        continue;
                    }

                    if (menor >= 0)
                    {
                        comparaciones++;
                    }

                    if (menor < 0 || lectores[i].Actual < lectores[menor].Actual)
                    {
                        menor = i;
                    }
                }

                if (menor < 0)
                {
                    break;   // todos los archivos agotados
                }

                escritor.Escribir(lectores[menor].Actual);
                lectores[menor].Avanzar();
            }

            contadores.Comparaciones += comparaciones;
            contadores.Pasadas++;
        }
        finally
        {
            foreach (LectorEnteros? l in lectores)
            {
                l?.Dispose();
            }
        }
    }
}
