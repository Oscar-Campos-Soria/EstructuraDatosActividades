namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;

/// <summary>
/// <b>Mezcla Directa (Straight Merge)</b> sobre archivos. Cada pasada tiene dos fases:
/// <list type="number">
/// <item><b>Partición:</b> se lee F y se reparten bloques consecutivos de longitud k, alternando,
/// en los archivos auxiliares F1 y F2.</item>
/// <item><b>Fusión:</b> se mezcla el i-ésimo bloque de F1 con el i-ésimo de F2, cada uno ordenado y
/// de hasta k elementos, para producir bloques ordenados de hasta 2k que se escriben de nuevo en F.</item>
/// </list>
/// k toma los valores 1, 2, 4, …, 2ᵏ hasta que k ≥ n. Siempre se hacen ⌈log₂ n⌉ pasadas, sin
/// importar el orden inicial de los datos: el algoritmo <b>no aprovecha</b> el orden existente.
/// <para>Tiempo Θ(n log n) en todos los casos (comparaciones ≤ n·⌈log₂ n⌉). E/S: 2 lecturas y
/// 2 escrituras de n elementos por pasada. Memoria O(1) más los búferes. Estable (en un empate
/// toma de F1, que contiene el bloque anterior). Acceso estrictamente <b>secuencial</b>.</para>
/// </summary>
public sealed class MezclaDirectaExterna : IOrdenamientoExterno
{
    /// <inheritdoc />
    public FichaAlgoritmo Ficha { get; } = new("Mezcla Directa", TipoOrdenamiento.Externo, "Mezcla de secuencias de longitud 2ᵏ",
                                                "Ω(n log n)", "Θ(n log n)", "O(n log n)", "O(1) + 3 archivos", Estable: true);

    /// <inheritdoc />
    public void Ordenar(string entrada, string salida, string directorioTrabajo, Contadores contadores)
    {
        ArgumentNullException.ThrowIfNull(contadores);
        Directory.CreateDirectory(directorioTrabajo);
        string f = Path.Combine(directorioTrabajo, "F.bin");
        string f1 = Path.Combine(directorioTrabajo, "F1.bin");
        string f2 = Path.Combine(directorioTrabajo, "F2.bin");

        long n = ArchivoEnteros.Contar(entrada);
        string fuente = entrada;   // la primera partición lee directamente la entrada
        for (long k = 1; k < n; k *= 2)
        {
            Particionar(fuente, f1, f2, k, contadores);
            Fusionar(f1, f2, f, k, contadores);
            fuente = f;
            contadores.Pasadas++;
        }

        if (ReferenceEquals(fuente, entrada))
        {
            File.Copy(entrada, salida, overwrite: true);   // n ≤ 1: ya está ordenado
        }
        else
        {
            File.Move(f, salida, overwrite: true);
        }

        File.Delete(f1);
        File.Delete(f2);
    }

    /// <summary>Fase 1: reparte bloques de longitud <paramref name="k"/> alternadamente en F1 y F2.</summary>
    private static void Particionar(string fuente, string f1, string f2, long k, Contadores c)
    {
        using var l = new LectorEnteros(fuente, c);
        using var e1 = new EscritorEnteros(f1, c);
        using var e2 = new EscritorEnteros(f2, c);
        bool haciaF1 = true;
        while (!l.Fin)
        {
            EscritorEnteros destino = haciaF1 ? e1 : e2;
            for (long i = 0; i < k && !l.Fin; i++)
            {
                destino.Escribir(l.Actual);
                l.Avanzar();
            }

            haciaF1 = !haciaF1;
        }
    }

    /// <summary>Fase 2: fusiona pares de bloques (uno de F1 y uno de F2) de hasta <paramref name="k"/> elementos.</summary>
    private static void Fusionar(string f1, string f2, string f, long k, Contadores c)
    {
        using var l1 = new LectorEnteros(f1, c);
        using var l2 = new LectorEnteros(f2, c);
        using var e = new EscritorEnteros(f, c);
        long comparaciones = 0;
        while (!l1.Fin || !l2.Fin)
        {
            long i = 0, j = 0;   // elementos tomados del bloque actual de F1 y de F2
            while (i < k && !l1.Fin && j < k && !l2.Fin)
            {
                comparaciones++;
                if (l1.Actual <= l2.Actual)
                {
                    e.Escribir(l1.Actual);
                    l1.Avanzar();
                    i++;
                }
                else
                {
                    e.Escribir(l2.Actual);
                    l2.Avanzar();
                    j++;
                }
            }

            // Copiar el resto del bloque que no se agotó.
            for (; i < k && !l1.Fin; i++)
            {
                e.Escribir(l1.Actual);
                l1.Avanzar();
            }

            for (; j < k && !l2.Fin; j++)
            {
                e.Escribir(l2.Actual);
                l2.Avanzar();
            }
        }

        c.Comparaciones += comparaciones;
    }
}
