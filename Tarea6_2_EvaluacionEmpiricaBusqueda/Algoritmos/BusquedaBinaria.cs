using System.Globalization;
using System.Runtime.CompilerServices;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>
/// Búsqueda binaria sobre un arreglo <b>ordenado ascendentemente</b>. En cada iteración compara la clave con
/// el elemento central y descarta la mitad que no puede contenerla.
/// <para><b>Punto medio seguro:</b> <c>medio = bajo + (alto − bajo) / 2</c>. La forma ingenua
/// <c>(bajo + alto) / 2</c> desborda <c>int</c> cuando bajo + alto &gt; 2³¹ − 1 (arreglos de más de
/// ~1 073 millones de elementos), un error que estuvo nueve años en el JDK.</para>
/// <para>Cada iteración hace <b>una comparación de tres vías</b> (<c>CompareTo</c>: menor, igual o mayor), que
/// se cuenta como 1 comparación de clave. Fallida: ⌊log₂ n⌋ + 1 iteraciones; exitosa: ≈ log₂ n − 1 en promedio.</para>
/// <para>Tiempo: Ω(1) · Θ(log n) · O(log n). Espacio O(1) (iterativa) u O(log n) (recursiva).
/// <b>Requisito:</b> datos ordenados. Si llegan desordenados hay que ordenarlos antes (Θ(n log n)), y ese costo
/// solo se amortiza si se harán muchas búsquedas.</para>
/// </summary>
public static class BusquedaBinaria
{
    /// <summary>Búsqueda binaria iterativa.</summary>
    public static ResultadoBusqueda Iterativa(ReadOnlySpan<int> ordenados, int clave)
    {
        long t0 = Instrumentacion.Inicio();
        int indice = Nucleo(ordenados, clave, out int iteraciones);
        return new ResultadoBusqueda(indice >= 0, indice, iteraciones, iteraciones, iteraciones + 1, Instrumentacion.Desde(t0));
    }

    /// <summary>
    /// Ciclo de la búsqueda binaria iterativa, aislado del cronometraje para que el JIT mantenga el <c>Span</c> en
    /// registros (ver <c>BusquedaSecuencial.IndiceLineal</c>). Devuelve el índice o −1 y las iteraciones hechas.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Nucleo(ReadOnlySpan<int> ordenados, int clave, out int iteraciones)
    {
        int bajo = 0, alto = ordenados.Length - 1;
        iteraciones = 0;
        while (bajo <= alto)
        {
            iteraciones++;
            int medio = PuntoMedio(bajo, alto);         // punto medio sin desbordamiento
            int cmp = ordenados[medio].CompareTo(clave); // una comparación de tres vías
            if (cmp == 0)
            {
                return medio;
            }

            if (cmp < 0)
            {
                bajo = medio + 1;                         // a[medio] < clave → mitad derecha
            }
            else
            {
                alto = medio - 1;                         // a[medio] > clave → mitad izquierda
            }
        }

        return -1;
    }

    /// <summary>
    /// Punto medio seguro de [bajo, alto]: <c>bajo + (alto − bajo) / 2</c>. Con 0 ≤ bajo ≤ alto ≤ int.MaxValue nunca
    /// desborda, a diferencia de <c>(bajo + alto) / 2</c>, que da un número negativo cuando bajo + alto &gt; 2³¹ − 1.
    /// </summary>
    public static int PuntoMedio(int bajo, int alto) => bajo + ((alto - bajo) / 2);

    /// <summary>Búsqueda binaria recursiva (misma lógica; profundidad de recursión ≤ ⌊log₂ n⌋ + 1).</summary>
    public static ResultadoBusqueda Recursiva(int[] ordenados, int clave)
    {
        ArgumentNullException.ThrowIfNull(ordenados);
        long t0 = Instrumentacion.Inicio();
        long iteraciones = 0;
        int indice = Recursiva(ordenados, clave, 0, ordenados.Length - 1, ref iteraciones);
        return new ResultadoBusqueda(indice >= 0, indice, iteraciones, iteraciones, iteraciones + 1, Instrumentacion.Desde(t0));
    }

    private static int Recursiva(int[] a, int clave, int bajo, int alto, ref long iteraciones)
    {
        if (bajo > alto)
        {
            return -1;                                     // caso base: intervalo vacío
        }

        iteraciones++;
        int medio = bajo + ((alto - bajo) / 2);
        int cmp = a[medio].CompareTo(clave);
        return cmp == 0 ? medio
             : cmp < 0 ? Recursiva(a, clave, medio + 1, alto, ref iteraciones)
             : Recursiva(a, clave, bajo, medio - 1, ref iteraciones);
    }

    /// <summary><c>lower_bound</c>: primer índice i con a[i] ≥ clave (n si no existe). Sirve para consultas de rango.</summary>
    public static int LimiteInferior(ReadOnlySpan<int> ordenados, int clave)
    {
        int bajo = 0, alto = ordenados.Length;             // intervalo semiabierto [bajo, alto)
        while (bajo < alto)
        {
            int medio = bajo + ((alto - bajo) / 2);
            if (ordenados[medio] < clave)
            {
                bajo = medio + 1;
            }
            else
            {
                alto = medio;
            }
        }

        return bajo;
    }

    /// <summary><c>upper_bound</c>: primer índice i con a[i] &gt; clave (n si no existe).</summary>
    public static int LimiteSuperior(ReadOnlySpan<int> ordenados, int clave)
    {
        int bajo = 0, alto = ordenados.Length;
        while (bajo < alto)
        {
            int medio = bajo + ((alto - bajo) / 2);
            if (ordenados[medio] <= clave)
            {
                bajo = medio + 1;
            }
            else
            {
                alto = medio;
            }
        }

        return bajo;
    }

    /// <summary>Cantidad de elementos en el rango cerrado [desde, hasta]: upper_bound(hasta) − lower_bound(desde). O(log n).</summary>
    public static int ContarEnRango(ReadOnlySpan<int> ordenados, int desde, int hasta) =>
        hasta < desde ? 0 : LimiteSuperior(ordenados, hasta) - LimiteInferior(ordenados, desde);

    /// <summary>Pasos de la búsqueda binaria (intervalo [bajo, alto], medio y decisión).</summary>
    public static List<PasoBusqueda> Pasos(ReadOnlySpan<int> ordenados, int clave)
    {
        var pasos = new List<PasoBusqueda>();
        int bajo = 0, alto = ordenados.Length - 1;
        while (bajo <= alto)
        {
            int medio = bajo + ((alto - bajo) / 2);
            int cmp = ordenados[medio].CompareTo(clave);
            string v = ordenados[medio].ToString(CultureInfo.InvariantCulture);
            string decision = cmp == 0 ? "¡igual! → encontrado"
                            : cmp < 0 ? $"menor → derecha [{medio + 1}, {alto}]"
                            : $"mayor → izquierda [{bajo}, {medio - 1}]";
            pasos.Add(new PasoBusqueda(medio, v, $"[{bajo}, {alto}] (tamaño {alto - bajo + 1}) · {decision}"));
            if (cmp == 0)
            {
                break;
            }

            if (cmp < 0)
            {
                bajo = medio + 1;
            }
            else
            {
                alto = medio - 1;
            }
        }

        return pasos;
    }
}
