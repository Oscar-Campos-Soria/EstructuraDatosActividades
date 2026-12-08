using System.Diagnostics;
using System.Runtime.CompilerServices;
using Tarea3_2_EstructurasDinamicas.Estructuras;

namespace Tarea3_2_EstructurasDinamicas.UI;

/// <summary>
/// Mediciones empíricas que respaldan el documento comparativo Estático vs. Dinámico:
/// <list type="number">
/// <item>Bytes reales por elemento (arreglo contiguo vs. nodos en el Heap).</item>
/// <item>Costo de recorrido según la localidad de caché.</item>
/// <item>Presión sobre el Garbage Collector.</item>
/// </list>
/// Se recomienda ejecutar en Release: <c>dotnet run -c Release -- --benchmark</c>.
/// </summary>
public static class MedicionMemoria
{
    private const int NMemoria = 100_000;
    private const int NRecorrido = 1_000_000;
    private const int Repeticiones = 7;

    /// <summary>Ejecuta las tres mediciones.</summary>
    public static void Ejecutar()
    {
        Consola.Titulo("MEDICIÓN EMPÍRICA · Estático (arreglo contiguo) vs. Dinámico (nodos en el Heap)");
        Console.WriteLine($"  Runtime: .NET {Environment.Version}  ·  {RuntimeInformationTexto()}  ·  " +
                          $"64 bits: {Environment.Is64BitProcess}  ·  GC servidor: {System.Runtime.GCSettings.IsServerGC}");
#if DEBUG
        Consola.Nota("Compilación Debug: los tiempos no son representativos. Use: dotnet run -c Release -- --benchmark");
#endif
        MedirMemoria();
        MedirRecorrido();
        MedirPresionGc();
    }

    // ───────────────────────── 1. Memoria ─────────────────────────

    private static void MedirMemoria()
    {
        Consola.Subtitulo($"1) Memoria asignada en el Heap para N = {NMemoria:N0} enteros (Int32 = 4 B de dato útil)");

        long arreglo = Asignado(() => GC.KeepAlive(new int[NMemoria]));
        long propia = Asignado(() =>
        {
            var l = new ListaDoblementeEnlazada<int>();
            for (int i = 0; i < NMemoria; i++)
            {
                l.InsertarAlFinal(i);
            }

            GC.KeepAlive(l);
        });
        long nativa = Asignado(() =>
        {
            var l = new LinkedList<int>();
            for (int i = 0; i < NMemoria; i++)
            {
                l.AddLast(i);
            }

            GC.KeepAlive(l);
        });

        int capacidadFinal = 0;
        long lista = Asignado(() =>
        {
            var l = new List<int>();
            for (int i = 0; i < NMemoria; i++)
            {
                l.Add(i);
            }

            capacidadFinal = l.Capacity;
            GC.KeepAlive(l);
        });

        long util = (long)NMemoria * sizeof(int);
        Console.WriteLine("  ┌─────────────────────────────────────┬──────────────┬─────────────┬────────────────┐");
        Console.WriteLine("  │ Estructura                          │ Bytes totales│ Bytes/elem. │ × dato útil    │");
        Console.WriteLine("  ├─────────────────────────────────────┼──────────────┼─────────────┼────────────────┤");
        Fila("int[] (arreglo estático contiguo)", arreglo, util);
        Fila("ListaDoblementeEnlazada<int> propia", propia, util);
        Fila("LinkedList<int> (.NET)", nativa, util);
        Fila("List<int> sin capacidad inicial *", lista, util);
        Console.WriteLine("  └─────────────────────────────────────┴──────────────┴─────────────┴────────────────┘");
        Consola.Nota($"* List<int> duplica su arreglo interno al llenarse: capacidad final = {capacidadFinal:N0} " +
                     $"({capacidadFinal - NMemoria:N0} casillas sin usar) y los arreglos anteriores quedan como basura para el GC.");

        int usados = NMemoria / 10;
        Consola.Nota($"Arreglo estático subutilizado: capacidad {NMemoria:N0}, usados {usados:N0} (10 %) → " +
                     $"{(NMemoria - usados) * sizeof(int):N0} B reservados sin uso (90 % de desperdicio).");
        Consola.Nota($"Lista enlazada con {usados:N0} nodos → ≈ {propia / NMemoria * usados:N0} B: no desperdicia capacidad, " +
                     "pero cada nodo paga 16 B de cabecera + 16 B de referencias.");
    }

    private static void Fila(string nombre, long bytes, long util) =>
        Console.WriteLine($"  │ {nombre,-35} │ {bytes,12:N0} │ {bytes / (double)NMemoria,11:N2} │ {bytes / (double)util,13:N2}x │");

    /// <summary>Bytes asignados en el Heap por el hilo actual durante <paramref name="accion"/>.</summary>
    private static long Asignado(Action accion)
    {
        accion();  // calentamiento: JIT y tipos genéricos ya cargados
        long antes = GC.GetAllocatedBytesForCurrentThread();
        accion();
        return GC.GetAllocatedBytesForCurrentThread() - antes;
    }

    // ───────────────────────── 2. Localidad de caché ─────────────────────────

    private static void MedirRecorrido()
    {
        Consola.Subtitulo($"2) Recorrido secuencial (suma) de N = {NRecorrido:N0} enteros · mejor de {Repeticiones} corridas");

        int[] arreglo = new int[NRecorrido];
        var propia = new ListaDoblementeEnlazada<int>();
        var nativa = new LinkedList<int>();
        // Cada estructura se construye en su propio ciclo para que sus nodos queden
        // contiguos entre sí (sin intercalarse con los de la otra lista).
        for (int i = 0; i < NRecorrido; i++)
        {
            arreglo[i] = i;
        }

        for (int i = 0; i < NRecorrido; i++)
        {
            propia.InsertarAlFinal(i);
        }

        for (int i = 0; i < NRecorrido; i++)
        {
            nativa.AddLast(i);
        }

        NodoDoble<int> dispersa = CrearCadenaDispersa(NRecorrido);

        double tArreglo = MejorTiempo(() => SumarArreglo(arreglo), out long s1);
        double tPropia = MejorTiempo(() => SumarNodos(propia.Primero), out long s2);
        double tDispersa = MejorTiempo(() => SumarNodos(dispersa), out long s3);
        double tNativa = MejorTiempo(() => SumarLinkedList(nativa), out long s4);

        Console.WriteLine("  ┌────────────────────────────────────────────────────┬────────────┬───────────┬──────────┐");
        Console.WriteLine("  │ Estructura                                         │ Tiempo (ms)│ ns/elem.  │ vs int[] │");
        Console.WriteLine("  ├────────────────────────────────────────────────────┼────────────┼───────────┼──────────┤");
        FilaTiempo("int[] contiguo", tArreglo, tArreglo);
        FilaTiempo("Lista propia (nodos asignados en orden)", tPropia, tArreglo);
        FilaTiempo("LinkedList<int> (nodos asignados en orden)", tNativa, tArreglo);
        FilaTiempo("Lista propia (nodos enlazados en orden aleatorio)", tDispersa, tArreglo);
        Console.WriteLine("  └────────────────────────────────────────────────────┴────────────┴───────────┴──────────┘");
        Consola.Nota($"Sumas de control: {s1:N0} = {s2:N0} = {s3:N0} = {s4:N0} → {(s1 == s2 && s2 == s3 && s3 == s4 ? "coinciden" : "NO coinciden")}.");
        Consola.Nota("El arreglo se lee en líneas de caché de 64 B (16 int por línea) y el prefetcher anticipa la siguiente; " +
                     "cada nodo exige seguir una referencia (dependencia de carga) y, si está disperso, un fallo de caché/TLB.");
    }

    /// <summary>
    /// Crea <paramref name="n"/> nodos y los enlaza en un orden aleatorio (semilla fija), de modo
    /// que nodos consecutivos de la lista quedan en direcciones de memoria lejanas.
    /// </summary>
    private static NodoDoble<int> CrearCadenaDispersa(int n)
    {
        var nodos = new NodoDoble<int>[n];
        for (int i = 0; i < n; i++)
        {
            nodos[i] = new NodoDoble<int>(i);
        }

        new Random(42).Shuffle(nodos);
        for (int i = 0; i < n - 1; i++)
        {
            nodos[i].Siguiente = nodos[i + 1];
            nodos[i + 1].Anterior = nodos[i];
        }

        return nodos[0];
    }

    private static void FilaTiempo(string nombre, double ms, double referencia) =>
        Console.WriteLine($"  │ {nombre,-50} │ {ms,10:N3} │ {ms * 1_000_000 / NRecorrido,9:N2} │ {ms / referencia,7:N1}x │");

    private static double MejorTiempo(Func<long> accion, out long resultado)
    {
        resultado = accion();  // calentamiento
        double mejor = double.MaxValue;
        for (int r = 0; r < Repeticiones; r++)
        {
            long t0 = Stopwatch.GetTimestamp();
            resultado = accion();
            mejor = Math.Min(mejor, Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
        }

        return mejor;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long SumarArreglo(int[] a)
    {
        long s = 0;
        for (int i = 0; i < a.Length; i++)
        {
            s += a[i];
        }

        return s;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long SumarNodos(NodoDoble<int>? n)
    {
        long s = 0;
        for (; n is not null; n = n.Siguiente)
        {
            s += n.Dato;
        }

        return s;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long SumarLinkedList(LinkedList<int> l)
    {
        long s = 0;
        for (LinkedListNode<int>? n = l.First; n is not null; n = n.Next)
        {
            s += n.Value;
        }

        return s;
    }

    // ───────────────────────── 3. Garbage Collector ─────────────────────────

    private static void MedirPresionGc()
    {
        Consola.Subtitulo($"3) Presión sobre el Garbage Collector con N = {NRecorrido:N0} elementos vivos");

        (int g0A, int g1A, int g2A, double gcA, object vivoA) = MedirConstruccionYColeccion(() =>
        {
            int[] a = new int[NRecorrido];
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = i;
            }

            return a;
        });
        GC.KeepAlive(vivoA);

        (int g0L, int g1L, int g2L, double gcL, object vivoL) = MedirConstruccionYColeccion(() =>
        {
            var l = new ListaDoblementeEnlazada<int>();
            for (int i = 0; i < NRecorrido; i++)
            {
                l.InsertarAlFinal(i);
            }

            return l;
        });
        GC.KeepAlive(vivoL);

        Console.WriteLine("  ┌───────────────────────────────┬─────────────┬─────────────────────┬────────────────────┐");
        Console.WriteLine("  │ Estructura                    │ Objetos     │ GC durante creación │ GC.Collect() (ms)  │");
        Console.WriteLine("  │                               │ en el Heap  │ gen0 / gen1 / gen2  │ con todo vivo      │");
        Console.WriteLine("  ├───────────────────────────────┼─────────────┼─────────────────────┼────────────────────┤");
        Console.WriteLine($"  │ int[] (1 objeto en el LOH)    │ {1,11:N0} │ {$"{g0A} / {g1A} / {g2A}",19} │ {gcA,18:N3} │");
        Console.WriteLine($"  │ ListaDoblementeEnlazada<int>  │ {NRecorrido + 1,11:N0} │ {$"{g0L} / {g1L} / {g2L}",19} │ {gcL,18:N3} │");
        Console.WriteLine("  └───────────────────────────────┴─────────────┴─────────────────────┴────────────────────┘");
        Consola.Nota("El arreglo de int no contiene referencias: el GC lo marca como un solo objeto sin recorrer su interior.");
        Consola.Nota("La lista obliga al GC a marcar 1 000 001 objetos y seguir 2 referencias por nodo; además los nodos " +
                     "sobreviven colecciones gen0/gen1 y se copian (promueven) hasta gen2.");
    }

    private static (int Gen0, int Gen1, int Gen2, double MsCollect, object Vivo) MedirConstruccionYColeccion(Func<object> crear)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        int g0 = GC.CollectionCount(0), g1 = GC.CollectionCount(1), g2 = GC.CollectionCount(2);
        object vivo = crear();
        int d0 = GC.CollectionCount(0) - g0, d1 = GC.CollectionCount(1) - g1, d2 = GC.CollectionCount(2) - g2;

        double mejor = double.MaxValue;
        for (int r = 0; r < 3; r++)
        {
            long t0 = Stopwatch.GetTimestamp();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            mejor = Math.Min(mejor, Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
        }

        GC.KeepAlive(vivo);
        return (d0, d1, d2, mejor, vivo);
    }

    private static string RuntimeInformationTexto() =>
        System.Runtime.InteropServices.RuntimeInformation.OSDescription + " " +
        System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture;
}
