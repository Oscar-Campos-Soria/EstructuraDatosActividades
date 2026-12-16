namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>Conjunto de prueba: datos (en orden aleatorio) y lotes de consultas exitosas y fallidas.</summary>
/// <param name="Datos">N claves <b>distintas</b> en orden aleatorio.</param>
/// <param name="Exitosas">K claves tomadas al azar (con reemplazo) de <paramref name="Datos"/>.</param>
/// <param name="Fallidas">K claves distintas que <b>no</b> están en <paramref name="Datos"/>.</param>
public sealed record ConjuntoPrueba(int[] Datos, int[] Exitosas, int[] Fallidas);

/// <summary>
/// Genera conjuntos reproducibles: claves enteras positivas uniformes en [1, 2³¹ − 1). Se generan N + K
/// valores distintos; los N primeros (tras barajar) forman el conjunto y los K restantes son las consultas
/// fallidas, así que su ausencia está garantizada por construcción.
/// <para>Detectar duplicados requiere ordenar una copia (<c>Array.Sort</c>). Esto es <b>preparación de datos</b>,
/// no parte de ningún método de búsqueda evaluado.</para>
/// </summary>
public static class GeneradorClaves
{
    /// <summary>Crea el conjunto de tamaño <paramref name="n"/> con lotes de <paramref name="k"/> consultas.</summary>
    public static ConjuntoPrueba Generar(int n, int k, int semilla)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        var rnd = new Random(semilla + n);
        int total = n + k;
        var unicos = new List<int>(total);
        while (unicos.Count < total)
        {
            // Generar candidatos, ordenar una copia y quitar duplicados (muy raros en un rango de 2³¹).
            var candidatos = new int[(total - unicos.Count) + 16];
            for (int i = 0; i < candidatos.Length; i++)
            {
                candidatos[i] = rnd.Next(1, int.MaxValue);
            }

            int[] todos = [.. unicos, .. candidatos];
            Array.Sort(todos);
            unicos.Clear();
            for (int i = 0; i < todos.Length && unicos.Count < total; i++)
            {
                if (i == 0 || todos[i] != todos[i - 1])
                {
                    unicos.Add(todos[i]);
                }
            }
        }

        int[] mezcla = [.. unicos];
        for (int i = mezcla.Length - 1; i > 0; i--)   // Fisher–Yates
        {
            int j = rnd.Next(i + 1);
            (mezcla[i], mezcla[j]) = (mezcla[j], mezcla[i]);
        }

        int[] datos = mezcla[..n];
        int[] fallidas = mezcla[n..];
        var exitosas = new int[k];
        for (int i = 0; i < k; i++)
        {
            exitosas[i] = datos[rnd.Next(n)];
        }

        return new ConjuntoPrueba(datos, exitosas, fallidas);
    }
}
