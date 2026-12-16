using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas;

/// <summary>Pruebas de la búsqueda secuencial (estándar, centinela y corte anticipado).</summary>
public class BusquedaSecuencialTests
{
    private static readonly int[] Datos = [42, 7, 19, 3, 88, 7, 51];

    /// <summary>Encuentra la primera ocurrencia y cuenta comparaciones = posición + 1.</summary>
    [Theory]
    [InlineData(42, 0)]
    [InlineData(7, 1)]
    [InlineData(51, 6)]
    public void Estandar_Exitosa_DevuelvePrimeraOcurrenciaYComparacionesExactas(int clave, int indice)
    {
        ResultadoBusqueda r = BusquedaSecuencial.Estandar(Datos, clave);
        Assert.True(r.Encontrado);
        Assert.Equal(indice, r.IndiceOCuba);
        Assert.Equal(indice + 1, r.Comparaciones);
        Assert.Equal(indice + 1, r.ComparacionesLimite);   // una comparación de control por elemento visitado
    }

    /// <summary>Una búsqueda fallida recorre los n elementos: n comparaciones de clave y n + 1 de control.</summary>
    [Fact]
    public void Estandar_Fallida_RecorreTodo()
    {
        ResultadoBusqueda r = BusquedaSecuencial.Estandar(Datos, 1000);
        Assert.False(r.Encontrado);
        Assert.Equal(-1, r.IndiceOCuba);
        Assert.Equal(Datos.Length, r.Comparaciones);
        Assert.Equal(Datos.Length + 1, r.ComparacionesLimite);
    }

    /// <summary>El centinela elimina las comparaciones de control del ciclo y restaura la posición extra.</summary>
    [Fact]
    public void Centinela_EliminaComparacionesDeControlYRestauraElArreglo()
    {
        int[] conEspacio = [.. Datos, -999];
        ResultadoBusqueda fallida = BusquedaSecuencial.ConCentinela(conEspacio, 1000);
        Assert.False(fallida.Encontrado);
        Assert.Equal(Datos.Length + 1, fallida.Comparaciones);   // n + 1: incluye la que encuentra al centinela
        Assert.Equal(1, fallida.ComparacionesLimite);
        Assert.Equal(-999, conEspacio[^1]);                       // posición extra restaurada

        ResultadoBusqueda exitosa = BusquedaSecuencial.ConCentinela(conEspacio, 88);
        Assert.True(exitosa.Encontrado);
        Assert.Equal(4, exitosa.IndiceOCuba);
    }

    /// <summary>El centinela no confunde la posición extra con un dato aunque contenga la clave buscada.</summary>
    [Fact]
    public void Centinela_NoReportaLaPosicionExtraComoEncontrada()
    {
        int[] conEspacio = [1, 2, 3, 77];   // datos = 1, 2, 3; el 77 es basura en la posición extra
        Assert.False(BusquedaSecuencial.ConCentinela(conEspacio, 77).Encontrado);
    }

    /// <summary>Con datos ordenados, el corte anticipado se detiene en el primer elemento mayor.</summary>
    [Fact]
    public void OrdenadaConCorte_SeDetieneAntes()
    {
        int[] ord = [10, 20, 30, 40, 50];
        ResultadoBusqueda r = BusquedaSecuencial.OrdenadaConCorte(ord, 25);
        Assert.False(r.Encontrado);
        Assert.Equal(3, r.Iteraciones);   // 10, 20, 30 (30 ≥ 25 ⇒ corte)
        Assert.True(BusquedaSecuencial.OrdenadaConCorte(ord, 40).Encontrado);
        Assert.False(BusquedaSecuencial.OrdenadaConCorte(ord, 99).Encontrado);
    }

    /// <summary>Arreglo vacío.</summary>
    [Fact]
    public void Vacio_NoEncuentraNiLanza()
    {
        Assert.False(BusquedaSecuencial.Estandar([], 1).Encontrado);
        Assert.False(BusquedaSecuencial.ConCentinela([0], 1).Encontrado);
    }
}

/// <summary>Pruebas de la búsqueda binaria.</summary>
public class BusquedaBinariaTests
{
    private static int[] Ordenados(int n, int semilla)
    {
        var rnd = new Random(semilla);
        int[] a = Enumerable.Range(0, n).Select(_ => rnd.Next(-1_000_000, 1_000_000)).Distinct().ToArray();
        Array.Sort(a);
        return a;
    }

    /// <summary>Iterativa y recursiva coinciden con un oráculo lineal en arreglos aleatorios de varios tamaños.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(1_000)]
    [InlineData(65_537)]
    public void IterativaYRecursiva_CoincidenConOraculo(int n)
    {
        int[] a = Ordenados(n, n);
        var rnd = new Random(1);
        for (int q = 0; q < 2_000; q++)
        {
            int clave = q % 2 == 0 ? a[rnd.Next(a.Length)] : rnd.Next(-1_000_001, 1_000_001);
            int esperado = Array.IndexOf(a, clave);   // oráculo (solo en las pruebas)
            ResultadoBusqueda it = BusquedaBinaria.Iterativa(a, clave);
            ResultadoBusqueda rec = BusquedaBinaria.Recursiva(a, clave);
            Assert.Equal(esperado >= 0, it.Encontrado);
            Assert.Equal(esperado, it.IndiceOCuba);
            Assert.Equal(it.IndiceOCuba, rec.IndiceOCuba);
            Assert.Equal(it.Iteraciones, rec.Iteraciones);
        }
    }

    /// <summary>Nunca se hacen más de ⌊log₂ n⌋ + 1 iteraciones.</summary>
    [Theory]
    [InlineData(1_000, 10)]
    [InlineData(100_000, 17)]
    public void Iteraciones_AcotadasPorLogaritmo(int n, int cota)
    {
        int[] a = Enumerable.Range(0, n).Select(i => i * 3).ToArray();
        for (int x = -2; x < (3 * n) + 2; x += 5)
        {
            Assert.True(BusquedaBinaria.Iterativa(a, x).Iteraciones <= cota);
        }
    }

    /// <summary>El punto medio seguro no desborda con índices cercanos a int.MaxValue; la forma ingenua sí.</summary>
    [Fact]
    public void PuntoMedio_NoDesborda()
    {
        int bajo = int.MaxValue - 10, alto = int.MaxValue;
        int seguro = BusquedaBinaria.PuntoMedio(bajo, alto);
        int ingenuo = unchecked(bajo + alto) / 2;
        Assert.Equal(int.MaxValue - 5, seguro);
        Assert.True(ingenuo < 0);
    }

    /// <summary>lower_bound / upper_bound / conteo en rango con duplicados.</summary>
    [Theory]
    [InlineData(2, 1, 4)]
    [InlineData(0, 0, 0)]
    [InlineData(5, 4, 6)]
    [InlineData(10, 7, 7)]
    [InlineData(3, 4, 4)]
    public void Limites_ConDuplicados(int clave, int inferior, int superior)
    {
        int[] a = [1, 2, 2, 2, 5, 5, 9];
        Assert.Equal(inferior, BusquedaBinaria.LimiteInferior(a, clave));
        Assert.Equal(superior, BusquedaBinaria.LimiteSuperior(a, clave));
        Assert.Equal(superior - inferior, a.Count(x => x == clave));
    }

    /// <summary>Consulta de rango [desde, hasta].</summary>
    [Fact]
    public void ContarEnRango_CoincideConConteoLineal()
    {
        int[] a = Ordenados(5_000, 3);
        var rnd = new Random(9);
        for (int q = 0; q < 500; q++)
        {
            int x = rnd.Next(-1_000_000, 1_000_000), y = rnd.Next(-1_000_000, 1_000_000);
            Assert.Equal(a.Count(v => v >= x && v <= y), BusquedaBinaria.ContarEnRango(a, x, y));
        }
    }

    /// <summary>Arreglo vacío.</summary>
    [Fact]
    public void Vacio_NoEncuentra()
    {
        Assert.False(BusquedaBinaria.Iterativa([], 3).Encontrado);
        Assert.Equal(0, BusquedaBinaria.Iterativa([], 3).Iteraciones);
        Assert.Equal(0, BusquedaBinaria.LimiteInferior([], 3));
    }
}
