using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas;

/// <summary>Pruebas de las funciones de dispersión.</summary>
public class FuncionesHashTests
{
    /// <summary>Todos los métodos devuelven índices en [0, m).</summary>
    [Theory]
    [InlineData(MetodoDispersion.Division)]
    [InlineData(MetodoDispersion.Multiplicacion)]
    [InlineData(MetodoDispersion.Plegamiento)]
    [InlineData(MetodoDispersion.MitadCuadrado)]
    public void Metodos_DevuelvenIndicesEnRango(MetodoDispersion metodo)
    {
        var rnd = new Random(4);
        foreach (int m in new[] { 1, 2, 11, 97, 1_009, 65_537 })
        {
            for (int i = 0; i < 2_000; i++)
            {
                int h = FuncionesHash.Aplicar(metodo, (uint)rnd.Next(), m);
                Assert.InRange(h, 0, m - 1);
            }

            Assert.InRange(FuncionesHash.Aplicar(metodo, uint.MaxValue, m), 0, m - 1);
        }
    }

    /// <summary>Valores conocidos.</summary>
    [Fact]
    public void ValoresConocidos()
    {
        Assert.Equal(96_354u, FuncionesHash.Polinomica("abc"));          // 97·31² + 98·31 + 99
        Assert.NotEqual(FuncionesHash.Polinomica("ab"), FuncionesHash.Polinomica("ba"));
        Assert.Equal(6, FuncionesHash.Division(1_000, 7));                // 1000 = 142·7 + 6
    }

    /// <summary>Corrección del valor anterior (se deja explícita la aritmética).</summary>
    [Fact]
    public void Division_EsElResiduo()
    {
        for (uint k = 0; k < 500; k++)
        {
            Assert.Equal((int)(k % 13), FuncionesHash.Division(k, 13));
        }
    }

    /// <summary>Plegamiento: 123 456 789 → 123 + 456 + 789 = 1 368.</summary>
    [Fact]
    public void Plegamiento_SumaGruposDeTresDigitos() =>
        Assert.Equal(1_368 % 10_007, FuncionesHash.Plegamiento(123_456_789, 10_007));

    /// <summary>Primos.</summary>
    [Theory]
    [InlineData(0, 2)]
    [InlineData(11, 11)]
    [InlineData(12, 13)]
    [InlineData(100_000, 100_003)]
    public void SiguientePrimo(int n, int esperado) => Assert.Equal(esperado, FuncionesHash.SiguientePrimo(n));

    /// <summary>La multiplicación reparte bien claves consecutivas aun con m potencia de 2.</summary>
    [Fact]
    public void Multiplicacion_RepartoUniformeConPotenciaDeDos()
    {
        const int m = 1_024;
        var cubetas = new int[m];
        for (uint k = 0; k < 10 * m; k++)
        {
            cubetas[FuncionesHash.Multiplicacion(k, m)]++;
        }

        Assert.True(cubetas.Max() <= 20);   // promedio 10 por cubeta
        Assert.True(cubetas.Min() >= 1);
    }
}

/// <summary>Pruebas de la tabla hash con encadenamiento separado.</summary>
public class TablaHashEncadenamientoTests
{
    /// <summary>Claves que colisionan en la misma cubeta: colisiones y comparaciones exactas.</summary>
    [Fact]
    public void Colisiones_YComparacionesEnLaCadena()
    {
        var t = new TablaHashEncadenamiento<int, string>(7, double.PositiveInfinity);
        Assert.Equal(0, t.Insertar(0, "a").Colisiones);
        Assert.Equal(1, t.Insertar(7, "b").Colisiones);   // misma cubeta 0
        Assert.Equal(1, t.Insertar(14, "c").Colisiones);
        Assert.Equal(2, t.ColisionesTotales);

        // Se inserta al inicio: la cadena es 14 → 7 → 0.
        Assert.Equal(1, t.Buscar(14, out _).Comparaciones);
        Assert.Equal(3, t.Buscar(0, out string? v).Comparaciones);
        Assert.Equal("a", v);
        ResultadoBusqueda fallida = t.Buscar(21, out _);
        Assert.False(fallida.Encontrado);
        Assert.Equal(3, fallida.Comparaciones);            // recorre la cadena completa
        Assert.Equal(3, t.LongitudMaximaCadena);
    }

    /// <summary>Insertar una clave existente actualiza el valor sin duplicarla.</summary>
    [Fact]
    public void Insertar_Existente_Actualiza()
    {
        var t = new TablaHashEncadenamiento<string, int>();
        Assert.True(t.Insertar("uno", 1).Nueva);
        Assert.False(t.Insertar("uno", 100).Nueva);
        Assert.Equal(1, t.Count);
        t.Buscar("uno", out int v);
        Assert.Equal(100, v);
    }

    /// <summary>El rehashing mantiene todas las claves y α ≤ máximo.</summary>
    [Fact]
    public void Rehashing_ConservaClaves()
    {
        var t = new TablaHashEncadenamiento<int, int>(5, 0.75);
        for (int i = 0; i < 10_000; i++)
        {
            t.Insertar(i * 31, i);
        }

        Assert.True(t.Redimensionamientos > 0);
        Assert.True(t.FactorCarga <= 0.75);
        Assert.True(FuncionesHash.EsPrimo(t.Capacidad));
        for (int i = 0; i < 10_000; i++)
        {
            Assert.True(t.Buscar(i * 31, out int v).Encontrado);
            Assert.Equal(i, v);
        }
    }

    /// <summary>Eliminar al inicio, en medio y al final de una cadena.</summary>
    [Fact]
    public void Eliminar_EnCualquierPosicionDeLaCadena()
    {
        var t = new TablaHashEncadenamiento<int, int>(7, double.PositiveInfinity);
        foreach (int k in new[] { 0, 7, 14, 21 })
        {
            t.Insertar(k, k);
        }

        Assert.True(t.Eliminar(21));   // inicio
        Assert.True(t.Eliminar(7));    // en medio
        Assert.True(t.Eliminar(0));    // final
        Assert.False(t.Eliminar(0));
        Assert.Equal(1, t.Count);
        Assert.True(t.Buscar(14, out _).Encontrado);
    }

    /// <summary>Comparación aleatoria contra Dictionary (oráculo, solo en pruebas).</summary>
    [Fact]
    public void Aleatorio_CoincideConOraculo()
    {
        var t = new TablaHashEncadenamiento<int, int>();
        var oraculo = new Dictionary<int, int>();
        var rnd = new Random(12);
        for (int op = 0; op < 30_000; op++)
        {
            int k = rnd.Next(5_000);
            switch (rnd.Next(3))
            {
                case 0:
                    t.Insertar(k, op);
                    oraculo[k] = op;
                    break;
                case 1:
                    Assert.Equal(oraculo.Remove(k), t.Eliminar(k));
                    break;
                default:
                    bool esperado = oraculo.TryGetValue(k, out int v);
                    Assert.Equal(esperado, t.Buscar(k, out int obtenido).Encontrado);
                    if (esperado)
                    {
                        Assert.Equal(v, obtenido);
                    }

                    break;
            }
        }

        Assert.Equal(oraculo.Count, t.Count);
    }
}

/// <summary>Pruebas de la tabla hash con direccionamiento abierto.</summary>
public class TablaHashDireccionamientoAbiertoTests
{
    /// <summary>Sondeo lineal: claves con el mismo h₁ ocupan celdas contiguas; sondas exactas.</summary>
    [Fact]
    public void Lineal_SecuenciaDeSondas()
    {
        var t = new TablaHashDireccionamientoAbierto<int, int>(11, 0.9, EstrategiaSondeo.Lineal);
        t.Insertar(3, 0);
        t.Insertar(14, 0);                                    // 14 mod 11 = 3 → celda 4
        ResultadoInsercion r = t.Insertar(25, 0);             // 3 → 4 → 5
        Assert.Equal(2, r.Colisiones);
        Assert.Equal(3, r.Sondas);
        Assert.Equal(5, t.Buscar(25, out _).IndiceOCuba);
        ResultadoBusqueda fallida = t.Buscar(36, out _);      // 3, 4, 5 ocupadas, 6 vacía
        Assert.False(fallida.Encontrado);
        Assert.Equal(4, fallida.Iteraciones);
        Assert.Equal(3, fallida.Comparaciones);
    }

    /// <summary>Doble dispersión: el paso h₂ = 1 + k mod (m−1) separa claves con el mismo h₁.</summary>
    [Fact]
    public void DobleDispersion_PasoPropio()
    {
        var t = new TablaHashDireccionamientoAbierto<int, int>(11, 0.9, EstrategiaSondeo.DobleDispersion);
        Assert.Equal(7, t.Paso(16));                          // 1 + 16 mod 10
        t.Insertar(5, 0);
        t.Insertar(16, 0);                                    // h₁ = 5 ocupada → 5 + 7 = 12 mod 11 = 1
        Assert.Equal(1, t.Buscar(16, out _).IndiceOCuba);
    }

    /// <summary>Las lápidas no cortan la búsqueda y se reutilizan al insertar.</summary>
    [Theory]
    [InlineData(EstrategiaSondeo.Lineal)]
    [InlineData(EstrategiaSondeo.DobleDispersion)]
    public void Lapidas(EstrategiaSondeo sondeo)
    {
        var t = new TablaHashDireccionamientoAbierto<int, int>(11, 0.9, sondeo);
        foreach (int k in new[] { 5, 16, 27 })
        {
            t.Insertar(k, k);
        }

        Assert.True(t.Eliminar(16));
        Assert.Equal(1, t.Borradas);
        Assert.True(t.Buscar(27, out int v).Encontrado);      // pasa por la lápida y continúa
        Assert.Equal(27, v);
        Assert.False(t.Buscar(16, out _).Encontrado);
        Assert.Contains(t.Instantanea(), c => c.Estado == nameof(EstadoCelda.Borrada));
    }

    /// <summary>α ≥ 1 no se permite en direccionamiento abierto.</summary>
    [Fact]
    public void FactorDeCargaInvalido_Lanza() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new TablaHashDireccionamientoAbierto<int, int>(11, 1.0));

    /// <summary>Con α objetivo 0.9 sin redimensionar, la tabla funciona y las sondas fallidas crecen.</summary>
    [Fact]
    public void AlfaAlto_SinRedimensionar()
    {
        int m = FuncionesHash.SiguientePrimo(1_112);   // n / α = 1000 / 0.9
        var t = new TablaHashDireccionamientoAbierto<int, int>(m, 0.999, EstrategiaSondeo.Lineal);
        var rnd = new Random(8);
        var claves = Enumerable.Range(0, 1_000).Select(_ => rnd.Next(1, int.MaxValue)).Distinct().ToArray();
        foreach (int k in claves)
        {
            t.Insertar(k, k);
        }

        Assert.Equal(0, t.Redimensionamientos);
        Assert.All(claves, k => Assert.True(t.Buscar(k, out _).Encontrado));
        double sondasFallidas = Enumerable.Range(0, 500).Average(i => t.Buscar(-i - 1, out _).Iteraciones);
        Assert.True(sondasFallidas > 5);               // teoría lineal: ½(1 + 1/(1−0.9)²) ≈ 50
    }

    /// <summary>Comparación aleatoria contra Dictionary, con muchas eliminaciones (lápidas y reconstrucciones).</summary>
    [Theory]
    [InlineData(EstrategiaSondeo.Lineal)]
    [InlineData(EstrategiaSondeo.DobleDispersion)]
    public void Aleatorio_CoincideConOraculo(EstrategiaSondeo sondeo)
    {
        var t = new TablaHashDireccionamientoAbierto<string, int>(11, 0.7, sondeo);
        var oraculo = new Dictionary<string, int>();
        var rnd = new Random(21);
        for (int op = 0; op < 30_000; op++)
        {
            string k = $"k{rnd.Next(3_000)}";
            switch (rnd.Next(3))
            {
                case 0:
                    Assert.Equal(!oraculo.ContainsKey(k), t.Insertar(k, op).Nueva);
                    oraculo[k] = op;
                    break;
                case 1:
                    Assert.Equal(oraculo.Remove(k), t.Eliminar(k));
                    break;
                default:
                    bool esperado = oraculo.TryGetValue(k, out int v);
                    Assert.Equal(esperado, t.Buscar(k, out int obtenido).Encontrado);
                    if (esperado)
                    {
                        Assert.Equal(v, obtenido);
                    }

                    break;
            }
        }

        Assert.Equal(oraculo.Count, t.Count);
        Assert.True(t.FactorCarga < 0.7 + 1e-9);
    }
}
