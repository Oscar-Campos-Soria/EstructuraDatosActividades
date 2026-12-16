using System.Runtime.CompilerServices;


namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>
/// Búsqueda secuencial (lineal): examina los elementos uno por uno desde el inicio.
/// <list type="bullet">
/// <item><b>Estándar</b>: arreglo sin orden. Por iteración hace 2 comparaciones: la de control <c>i &lt; n</c>
/// y la de clave <c>a[i] == x</c>. Exitosa: (n + 1)/2 comparaciones de clave en promedio; fallida: n.</item>
/// <item><b>Con centinela</b>: se copia la clave buscada en una posición extra <c>a[n]</c>, así que el ciclo
/// siempre termina al encontrarla y la comparación de control desaparece del ciclo interno: 1 comparación
/// por iteración en lugar de 2.</item>
/// <item><b>Con corte anticipado</b> (arreglo ordenado): se detiene al ver un elemento mayor que la clave.
/// Las búsquedas fallidas cuestan (n + 1)/2 en promedio en lugar de n.</item>
/// </list>
/// Tiempo: Ω(1) · Θ(n) · O(n). Espacio O(1). Sin requisitos sobre los datos (salvo la variante ordenada).
/// </summary>
public static class BusquedaSecuencial
{
    /// <summary>
    /// Búsqueda lineal estándar sobre <paramref name="datos"/> (cualquier orden). Cada iteración evalúa la condición
    /// de control <c>i &lt; n</c> y la comparación de clave <c>a[i] == x</c>. Los contadores se derivan del índice
    /// final (comparaciones = i + 1, control = i + 1, o n y n + 1 si falla), así que el ciclo interno no hace ningún
    /// trabajo extra de instrumentación y su costo es comparable con la variante de centinela.
    /// </summary>
    public static ResultadoBusqueda Estandar(ReadOnlySpan<int> datos, int clave)
    {
        long t0 = Instrumentacion.Inicio();
        int n = datos.Length;
        int i = IndiceLineal(datos, clave);
        return i < n
            ? new ResultadoBusqueda(true, i, i + 1, i + 1, i + 1, Instrumentacion.Desde(t0))
            : new ResultadoBusqueda(false, -1, n, n, n + 1, Instrumentacion.Desde(t0));
    }

    /// <summary>
    /// Ciclo interno de la búsqueda estándar, aislado en su propio método (<see cref="MethodImplOptions.NoInlining"/>).
    /// Si quedara en el mismo método que la lectura del reloj (una llamada P/Invoke en línea), el JIT de .NET vuelca
    /// el puntero del <c>Span</c> a la pila y lo recarga en cada iteración (~5 ciclos extra por elemento). Aislado,
    /// el ciclo queda en registros: cargar, comparar, incrementar y saltar.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int IndiceLineal(ReadOnlySpan<int> datos, int clave)
    {
        int i = 0;
        while (i < datos.Length && datos[i] != clave)   // 2 comparaciones por iteración: i < n y a[i] != clave
        {
            i++;
        }

        return i;
    }

    /// <summary>
    /// Búsqueda lineal con centinela. <paramref name="datosConEspacio"/> debe tener <b>una posición extra</b> al
    /// final (longitud n + 1), que el método sobrescribe con la clave y luego restaura.
    /// </summary>
    /// <param name="datosConEspacio">Arreglo de n + 1 posiciones; las n primeras son los datos.</param>
    /// <param name="clave">Clave a buscar.</param>
    public static ResultadoBusqueda ConCentinela(int[] datosConEspacio, int clave)
    {
        ArgumentNullException.ThrowIfNull(datosConEspacio);
        ArgumentOutOfRangeException.ThrowIfLessThan(datosConEspacio.Length, 1);
        long t0 = Instrumentacion.Inicio();
        int n = datosConEspacio.Length - 1;
        int respaldo = datosConEspacio[n];
        datosConEspacio[n] = clave;         // centinela: garantiza que el ciclo termina

        int i = 0;
        while (datosConEspacio[i] != clave) // una sola comparación por iteración
        {
            i++;
        }

        datosConEspacio[n] = respaldo;
        long comparaciones = i + 1;
        bool encontrado = i < n;            // única comparación de control, fuera del ciclo
        return new ResultadoBusqueda(encontrado, encontrado ? i : -1, comparaciones, i + 1, 1, Instrumentacion.Desde(t0));
    }

    /// <summary>Búsqueda lineal con corte anticipado sobre datos <b>ordenados</b> ascendentemente.</summary>
    public static ResultadoBusqueda OrdenadaConCorte(ReadOnlySpan<int> ordenados, int clave)
    {
        long t0 = Instrumentacion.Inicio();
        long comparaciones = 0;
        for (int i = 0; i < ordenados.Length; i++)
        {
            comparaciones++;
            if (ordenados[i] >= clave)      // primer elemento ≥ clave: aquí está o ya no puede estar
            {
                comparaciones++;
                bool ok = ordenados[i] == clave;
                return new ResultadoBusqueda(ok, ok ? i : -1, comparaciones, i + 1, i + 1, Instrumentacion.Desde(t0));
            }
        }

        return new ResultadoBusqueda(false, -1, comparaciones, ordenados.Length, ordenados.Length + 1, Instrumentacion.Desde(t0));
    }

    /// <summary>Pasos de la búsqueda estándar (para la vista paso a paso). Se detiene a los <paramref name="maximo"/> pasos.</summary>
    public static List<PasoBusqueda> Pasos(ReadOnlySpan<int> datos, int clave, int maximo = 60)
    {
        var pasos = new List<PasoBusqueda>();
        for (int i = 0; i < datos.Length && pasos.Count < maximo; i++)
        {
            bool igual = datos[i] == clave;
            pasos.Add(new PasoBusqueda(i, datos[i].ToString(System.Globalization.CultureInfo.InvariantCulture),
                                       igual ? "¡igual! → encontrado" : "distinto → siguiente"));
            if (igual)
            {
                break;
            }
        }

        return pasos;
    }
}
