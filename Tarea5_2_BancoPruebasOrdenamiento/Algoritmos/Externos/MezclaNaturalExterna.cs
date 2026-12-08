namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;

/// <summary>
/// <b>Mezcla Natural (Natural Merge)</b> sobre archivos. Funciona como la mezcla directa, pero en lugar
/// de bloques de longitud fija 2ᵏ usa las <b>rachas (runs) naturales</b>: secuencias máximas no
/// decrecientes que ya existen en el archivo. Una racha termina cuando el siguiente elemento es menor
/// que el anterior.
/// <list type="number">
/// <item><b>Distribución:</b> F → F1, F2, alternando racha por racha (y contando las rachas de F).</item>
/// <item>Si F tiene <b>una sola racha</b>, ya está ordenado y el algoritmo termina.</item>
/// <item><b>Fusión:</b> se mezcla la i-ésima racha de F1 con la i-ésima de F2 y el resultado se escribe
/// en F. Cada fusión reduce el número de rachas aproximadamente a la mitad.</item>
/// </list>
/// Con r rachas iniciales hace ⌈log₂ r⌉ fusiones: <b>Ω(n)</b> si los datos ya están ordenados (una sola
/// lectura), Θ(n log r) en general y O(n log n) en el peor caso (orden inverso: r = n).
/// <para>Detalle: dos rachas que caen en el mismo archivo auxiliar (por ejemplo, la 3 y la 5 en F1)
/// pueden "soldarse" en una sola si la segunda empieza con un valor mayor o igual que el último de la
/// primera. No es un error: la fusión detecta las rachas dinámicamente y el efecto solo reduce el
/// trabajo. Pero por eso el algoritmo <b>no es estable en general</b>: la racha 5, soldada a la 3, se
/// mezcla con la racha 4 de F2, y en un empate se prefiere F1, así que un registro de la racha 5 puede
/// adelantarse a uno igual de la racha 4, que estaba antes en el archivo original.</para>
/// </summary>
public sealed class MezclaNaturalExterna : IOrdenamientoExterno
{
    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; } = new("Mezcla Natural", TipoOrdenamiento.Externo, "Mezcla de rachas naturales (runs)",
                                                "Ω(n)", "Θ(n log r)", "O(n log n)", "O(1) + 3 archivos", Estable: false);

    /// <summary>Rachas naturales detectadas en la entrada original (informativo).</summary>
    public long RachasIniciales { get; private set; }

    /// <inheritdoc />
    public void Ordenar(string entrada, string salida, string directorioTrabajo, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(contadores);
        Directory.CreateDirectory(directorioTrabajo);
        string f = Path.Combine(directorioTrabajo, "F.bin");
        string f1 = Path.Combine(directorioTrabajo, "F1.bin");
        string f2 = Path.Combine(directorioTrabajo, "F2.bin");

        string fuente = entrada;
        RachasIniciales = -1;
        while (true)
        {
            long rachas = Distribuir(fuente, f1, f2, contadores);
            if (RachasIniciales < 0)
            {
                RachasIniciales = rachas;
            }

            if (rachas <= 1)
            {
                break;   // una sola racha: la fuente ya está ordenada
            }

            Fusionar(f1, f2, f, contadores);
            fuente = f;
            contadores.Pasadas++;
        }

        if (ReferenceEquals(fuente, entrada))
        {
            File.Copy(entrada, salida, overwrite: true);
        }
        else
        {
            File.Move(f, salida, overwrite: true);
        }

        File.Delete(f1);
        File.Delete(f2);
    }

    /// <summary>Fase 1: copia rachas alternadamente a F1 y F2. Devuelve cuántas rachas tenía la fuente.</summary>
    private static long Distribuir(string fuente, string f1, string f2, Contadores c)
    {
        using var l = new LectorEnteros(fuente, c);
        using var e1 = new EscritorEnteros(f1, c);
        using var e2 = new EscritorEnteros(f2, c);
        long rachas = 0, comparaciones = 0;
        bool haciaF1 = true;
        while (!l.Fin)
        {
            EscritorEnteros destino = haciaF1 ? e1 : e2;
            rachas++;
            int anterior;
            do
            {
                anterior = l.Actual;
                destino.Escribir(anterior);
                l.Avanzar();
                if (!l.Fin)
                {
                    comparaciones++;
                }
            }
            while (!l.Fin && l.Actual >= anterior);   // la racha sigue mientras no decrezca

            haciaF1 = !haciaF1;
        }

        c.Comparaciones += comparaciones;
        return rachas;
    }

    /// <summary>Fase 2: fusiona racha por racha F1 y F2 en F.</summary>
    private static void Fusionar(string f1, string f2, string f, Contadores c)
    {
        using var l1 = new LectorEnteros(f1, c);
        using var l2 = new LectorEnteros(f2, c);
        using var e = new EscritorEnteros(f, c);
        long comparaciones = 0;

        while (!l1.Fin && !l2.Fin)
        {
            bool finRacha1 = false, finRacha2 = false;
            while (!finRacha1 && !finRacha2)
            {
                comparaciones++;
                if (l1.Actual <= l2.Actual)
                {
                    finRacha1 = Tomar(l1, e, ref comparaciones);
                }
                else
                {
                    finRacha2 = Tomar(l2, e, ref comparaciones);
                }
            }

            while (!finRacha1)
            {
                finRacha1 = Tomar(l1, e, ref comparaciones);
            }

            while (!finRacha2)
            {
                finRacha2 = Tomar(l2, e, ref comparaciones);
            }
        }

        // Rachas sobrantes del archivo que no se agotó: se copian tal cual.
        foreach (LectorEnteros l in new[] { l1, l2 })
        {
            while (!l.Fin)
            {
                e.Escribir(l.Actual);
                l.Avanzar();
            }
        }

        c.Comparaciones += comparaciones;
    }

    /// <summary>Escribe el elemento actual de <paramref name="l"/>, avanza e indica si terminó su racha.</summary>
    private static bool Tomar(LectorEnteros l, EscritorEnteros e, ref long comparaciones)
    {
        int x = l.Actual;
        e.Escribir(x);
        l.Avanzar();
        if (l.Fin)
        {
            return true;
        }

        comparaciones++;
        return l.Actual < x;   // el siguiente es menor ⇒ terminó la racha
    }
}
