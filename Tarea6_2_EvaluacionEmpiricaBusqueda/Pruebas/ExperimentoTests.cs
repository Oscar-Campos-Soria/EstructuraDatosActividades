using Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas;

/// <summary>Pruebas del generador, la teoría, el experimento y la exportación.</summary>
public class ExperimentoTests
{
    /// <summary>Claves distintas, fallidas ausentes y generación reproducible.</summary>
    [Fact]
    public void Generador_ClavesDistintasFallidasAusentesYReproducible()
    {
        ConjuntoPrueba a = GeneradorClaves.Generar(10_000, 1_000, 2026);
        ConjuntoPrueba b = GeneradorClaves.Generar(10_000, 1_000, 2026);
        Assert.Equal(a.Datos, b.Datos);
        Assert.Equal(10_000, a.Datos.Distinct().Count());
        var conjunto = a.Datos.ToHashSet();   // oráculo de prueba
        Assert.All(a.Exitosas, x => Assert.Contains(x, conjunto));
        Assert.All(a.Fallidas, x => Assert.DoesNotContain(x, conjunto));
        Assert.Equal(1_000, a.Fallidas.Distinct().Count());
        Assert.All(a.Datos, x => Assert.True(x > 0));
    }

    /// <summary>Valores teóricos de referencia.</summary>
    [Fact]
    public void Teoria_ValoresConocidos()
    {
        Assert.Equal(50_000.5, Catalogo.Teoria("secuencial", Escenario.Exitosa, 100_000, 0).Valor, 6);
        Assert.Equal(100_000, Catalogo.Teoria("secuencial", Escenario.Fallida, 100_000, 0).Valor);
        Assert.Equal(16.61, Catalogo.Teoria("binaria", Escenario.Fallida, 100_000, 0).Valor, 2);
        Assert.Equal(1.25, Catalogo.Teoria("hash-encadenamiento", Escenario.Exitosa, 1, 0.5).Valor, 6);
        Assert.Equal(10, Catalogo.Teoria("hash-doble", Escenario.Fallida, 1, 0.9).Valor, 6);
        Assert.Equal(50.5, Catalogo.Teoria("hash-lineal", Escenario.Fallida, 1, 0.9).Valor, 6);
    }

    /// <summary>Un experimento pequeño produce filas verificadas para los 6 métodos y el de α.</summary>
    [Fact]
    public void ExperimentoPequeno_TodoVerificado()
    {
        var exp = new ExperimentoBusqueda(new ConfiguracionExperimento
        {
            Tamanos = [500, 2_000], K = 100, NAlfa = 3_000, Alfas = [0.5, 0.9],
        });
        List<ResultadoExperimento> r = exp.Ejecutar();
        Assert.Equal(exp.ContarMediciones(), r.Count);
        Assert.All(r, x => Assert.True(x.Verificado, $"{x.Algoritmo} {x.Escenario} N = {x.N}"));

        ResultadoExperimento seq = r.Single(x => x.Experimento == "Tamano" && x.Id == "secuencial" && x.N == 2_000 && x.Escenario == "Fallida");
        Assert.Equal(2_000, seq.ComparacionesProm);   // fallida recorre todo
        ResultadoExperimento bin = r.Single(x => x.Experimento == "Tamano" && x.Id == "binaria" && x.N == 2_000 && x.Escenario == "Fallida");
        Assert.InRange(bin.ComparacionesProm, 10, 11); // ⌊log₂ 2000⌋ + {0, 1}
        Assert.Contains(r, x => x.Experimento == "FactorCarga" && Math.Abs(x.AlfaReal - 0.9) < 0.01);
    }

    /// <summary>CSV con encabezado y JSON que se puede volver a leer.</summary>
    [Fact]
    public void Exportador_CsvYJson()
    {
        var exp = new ExperimentoBusqueda(new ConfiguracionExperimento { Tamanos = [300], K = 20, IncluirFactorCarga = false });
        List<ResultadoExperimento> r = exp.Ejecutar();
        string csv = Exportador.ACsv(r);
        Assert.StartsWith("experimento,algoritmo_id,", csv, StringComparison.Ordinal);
        Assert.Equal(r.Count + 1, csv.Trim().Split('\n').Length);

        string dir = Path.Combine(Path.GetTempPath(), $"exp_{Guid.NewGuid():N}");
        try
        {
            Exportador.Guardar(new InformeExperimento(exp.Entorno(), r), dir);
            InformeExperimento? leido = Exportador.Cargar(dir);
            Assert.NotNull(leido);
            Assert.Equal(r.Count, leido.Resultados.Count);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
