namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

/// <summary>
/// Radix Sort <b>LSD</b> (dígito menos significativo primero), en base 256: cada "dígito" es un byte
/// del entero, así que un <c>int</c> de 32 bits se ordena en d = 4 pasadas de <b>conteo</b> (counting sort).
/// <para><b>Enteros negativos:</b> en complemento a dos los negativos tienen el bit 31 encendido y
/// quedarían después de los positivos. La clave de ordenamiento es <c>(uint)x ^ 0x8000_0000</c>:
/// invertir el bit de signo es un <b>desplazamiento (offset) de 2³¹</b> que lleva
/// [int.MinValue, int.MaxValue] a [0, 2³²−1] conservando el orden.</para>
/// <para>No compara claves (Comparaciones = 0): distribuye por dígitos en 256 cubetas. Cada pasada es
/// estable, y por eso el resultado final es correcto. Tiempo Θ(d·(n + b)) en todos los casos, con
/// d = 4 y b = 256. Espacio O(n + b) por el arreglo auxiliar.</para>
/// <para>Optimización: si en una pasada todos los elementos tienen el mismo byte, la pasada se omite
/// (por ejemplo, el byte alto de 1..100 000 es siempre 0x80 tras el desplazamiento).</para>
/// </summary>
public sealed class RadixSort : IOrdenamientoInterno
{
    private const int Base = 256;

    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; } = new("Radix Sort (LSD)", TipoOrdenamiento.Interno, "Distribución por dígitos (no comparativo)",
                                                "Ω(d·n)", "Θ(d·n)", "O(d·n)", "O(n + b)", Estable: true);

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

        int[] origen = datos;
        int[] destino = new int[n];
        Span<int> conteo = stackalloc int[Base];
        long escrituras = 0;

        for (int desplazamiento = 0; desplazamiento < 32; desplazamiento += 8)
        {
            // 1) Histograma del dígito actual.
            conteo.Clear();
            for (int i = 0; i < n; i++)
            {
                conteo[Digito(origen[i], desplazamiento)]++;
            }

            // Pasada trivial: todos comparten el dígito ⇒ el orden no cambia.
            if (conteo[Digito(origen[0], desplazamiento)] == n)
            {
                continue;
            }

            contadores.Pasadas++;

            // 2) Prefijos: conteo[d] = primera posición de la cubeta d.
            int suma = 0;
            for (int d = 0; d < Base; d++)
            {
                int c = conteo[d];
                conteo[d] = suma;
                suma += c;
            }

            // 3) Distribución estable (de izquierda a derecha) en el arreglo destino.
            for (int i = 0; i < n; i++)
            {
                int x = origen[i];
                destino[conteo[Digito(x, desplazamiento)]++] = x;
            }

            escrituras += n;
            (origen, destino) = (destino, origen);
        }

        if (!ReferenceEquals(origen, datos))
        {
            Array.Copy(origen, datos, n);   // número impar de pasadas efectivas: copiar de regreso
            escrituras += n;
        }

        contadores.Escrituras += escrituras;
    }

    /// <summary>Byte de la clave desplazada (bit de signo invertido) en la posición <paramref name="desplazamiento"/>.</summary>
    private static int Digito(int x, int desplazamiento) => (int)((((uint)x) ^ 0x8000_0000u) >> desplazamiento) & 0xFF;
}
