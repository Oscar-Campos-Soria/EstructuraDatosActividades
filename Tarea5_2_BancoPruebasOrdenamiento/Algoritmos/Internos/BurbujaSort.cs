namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

/// <summary>
/// Ordenamiento de Burbuja <b>optimizado</b>:
/// <list type="bullet">
/// <item><b>Bandera de corte:</b> si una pasada no realiza ningún intercambio, el arreglo ya está
/// ordenado y el algoritmo termina. Por eso el mejor caso (datos ordenados) es Ω(n): una sola pasada.</item>
/// <item><b>Frontera del último intercambio:</b> todo lo que está después de la posición del último
/// intercambio ya está en su lugar definitivo, así que la siguiente pasada se detiene ahí.</item>
/// </list>
/// Tiempo: Ω(n) · Θ(n²) · O(n²). Espacio O(1). Estable (solo intercambia si <c>a[j] &gt; a[j+1]</c>).
/// </summary>
public sealed class BurbujaSort : IOrdenamientoInterno
{
    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; } = new("Burbuja", TipoOrdenamiento.Interno, "Intercambio (comparación de adyacentes)",
                                                "Ω(n)", "Θ(n²)", "O(n²)", "O(1)", Estable: true);

    /// <inheritdoc />
    public void Ordenar(int[] datos, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ArgumentNullException.ThrowIfNull(contadores);

        int limite = datos.Length - 1;          // últimos elementos ya colocados quedan fuera
        long comparaciones = 0, intercambios = 0;
        while (limite > 0)
        {
            contadores.Pasadas++;
            int ultimoIntercambio = 0;           // 0 ⇒ no hubo intercambios (bandera de corte)
            for (int j = 0; j < limite; j++)
            {
                comparaciones++;
                if (datos[j] > datos[j + 1])
                {
                    (datos[j], datos[j + 1]) = (datos[j + 1], datos[j]);
                    intercambios++;
                    ultimoIntercambio = j;
                }
            }

            limite = ultimoIntercambio;          // si fue 0, el ciclo termina: ya está ordenado
        }

        contadores.Comparaciones += comparaciones;
        contadores.Intercambios += intercambios;
        contadores.Escrituras += 2 * intercambios;
    }
}
