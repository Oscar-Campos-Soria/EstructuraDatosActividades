using Tarea4_3_ModeladoRecorridoGrafos.Datos;
using Tarea4_3_ModeladoRecorridoGrafos.Grafos;

namespace Tarea4_3_ModeladoRecorridoGrafos.UI;

/// <summary>Pruebas de validación V-01 … V-15 del modelo y del algoritmo.</summary>
public static class PruebasGrafo
{
    private static int _total;
    private static int _aprobadas;

    /// <summary>Ejecuta todas las pruebas; devuelve <c>true</c> si todas pasan.</summary>
    public static bool Ejecutar()
    {
        _total = 0;
        _aprobadas = 0;
        Consola.Titulo("PRUEBAS DE VALIDACIÓN · GrafoPonderado + AlgoritmoDijkstra");
        GrafoPonderado g = RedLogistica.Construir();
        int n = g.CantidadVertices;
        double[,] m = g.ObtenerMatrizAdyacencia();

        Verificar("V-01", "Modelo: 10 vértices, 16 aristas, no dirigido; suma de grados = 2|E|",
            n == 10 && g.CantidadAristas == 16 && g.Vertices.Sum(v => g.Grado(v.Indice)) == 32,
            $"|V| = {n}, |E| = {g.CantidadAristas}, Σ grados = {g.Vertices.Sum(v => g.Grado(v.Indice))}, densidad = {g.Densidad:0.000}");

        int celdas = 0;
        bool equivalentes = true;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i != j && !double.IsPositiveInfinity(m[i, j]))
                {
                    celdas++;
                    equivalentes &= g.ExisteArista(i, j) && g.Peso(i, j).Equals(m[i, j]);
                }
            }
        }

        Verificar("V-02", "Lista ↔ matriz equivalentes: cada celda finita fuera de la diagonal es una entrada de la lista; matriz simétrica",
            equivalentes && celdas == 2 * g.CantidadAristas && Simetrica(m, n),
            $"celdas con arista = {celdas} = 2·|E|; simétrica = {Simetrica(m, n)}");

        Ruta("V-03", g, "MCV", "SLP", 640, "MCV SAL MAT SLP");
        Ruta("V-04", g, "NLD", "TRC", 585, "NLD MTY SAL TRC");
        Ruta("V-05", g, "PNG", "ZAC", 805, "PNG SAB MCV SAL ZAC");
        Ruta("V-06", g, "MTY", "SLP", 520, "MTY MAT SLP");

        ResultadoDijkstra mismo = AlgoritmoDijkstra.Ejecutar(g, g.IndiceDe("SAL"), g.IndiceDe("SAL"));
        Verificar("V-07", "Origen = destino (SAL → SAL): distancia 0, ruta [SAL], 1 iteración",
            mismo.Distancias[g.IndiceDe("SAL")] == 0 && mismo.ReconstruirRuta(g.IndiceDe("SAL")).Count == 1 && mismo.Pasos.Count == 1,
            $"d = {mismo.Distancias[g.IndiceDe("SAL")]}, ruta = {Claves(g, mismo.ReconstruirRuta(g.IndiceDe("SAL")))}, iteraciones = {mismo.Pasos.Count}");

        bool igualHeap = true, igualFw = true, simetrica = true, sumaOk = true, triangular = true;
        double[,] fw = AlgoritmoDijkstra.FloydWarshall(g);
        for (int s = 0; s < n; s++)
        {
            ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, s);
            double[] h = AlgoritmoDijkstra.DistanciasConMonticulo(g, s);
            for (int t = 0; t < n; t++)
            {
                igualHeap &= r.Distancias[t].Equals(h[t]);
                igualFw &= r.Distancias[t].Equals(fw[s, t]);
                simetrica &= r.Distancias[t].Equals(AlgoritmoDijkstra.Ejecutar(g, t).Distancias[s]);
                List<int> ruta = r.ReconstruirRuta(t);
                double suma = 0;
                for (int k = 1; k < ruta.Count; k++)
                {
                    suma += g.Peso(ruta[k - 1], ruta[k]);
                }

                sumaOk &= suma.Equals(r.Distancias[t]) && ruta[0] == s && ruta[^1] == t;
            }

            foreach (Arista a in g.Aristas().Concat(g.Aristas().Select(x => new Arista(x.Destino, x.Origen, x.Peso))))
            {
                triangular &= r.Distancias[a.Destino] <= r.Distancias[a.Origen] + a.Peso;
            }
        }

        Verificar("V-08", "Dijkstra O(V²) = Dijkstra con montículo binario (PriorityQueue) para los 10 orígenes",
            igualHeap, $"100 pares comparados, coinciden = {igualHeap}");
        Verificar("V-09", "Dijkstra desde cada origen = Floyd–Warshall (todos los pares, O(V³))",
            igualFw, $"100 pares comparados, coinciden = {igualFw}");
        Verificar("V-10", "Simetría d(u,v) = d(v,u) en el grafo no dirigido",
            simetrica, $"simétrica = {simetrica}");
        Verificar("V-11", "Ruta reconstruida válida: inicia en s, termina en t y la suma de sus tramos = d(s,t) (100 pares)",
            sumaOk, $"todas válidas = {sumaOk}");
        Verificar("V-12", "Optimalidad local: d(v) ≤ d(u) + w(u,v) para toda arista y todo origen (ninguna arista puede relajarse más)",
            triangular, $"se cumple = {triangular}");

        int mcv = g.IndiceDe("MCV"), slp = g.IndiceDe("SAL");
        ResultadoDijkstra completo = AlgoritmoDijkstra.Ejecutar(g, mcv);
        ResultadoDijkstra temprano = AlgoritmoDijkstra.Ejecutar(g, mcv, slp);
        Verificar("V-13", "Parada temprana MCV → SAL: misma distancia (190 km) con menos iteraciones que la ejecución completa",
            temprano.Distancias[slp].Equals(completo.Distancias[slp]) && temprano.Pasos.Count < completo.Pasos.Count && temprano.ParadaTemprana,
            $"completo: {completo.Pasos.Count} iteraciones; con destino: {temprano.Pasos.Count} iteraciones; d = {VistasGrafo.F(temprano.Distancias[slp])} km");

        GrafoPonderado aislado = RedLogistica.Construir();
        int cuatro = aislado.AgregarVertice("Cuatro Ciénegas", "CCG");
        ResultadoDijkstra ri = AlgoritmoDijkstra.Ejecutar(aislado, aislado.IndiceDe("MCV"));
        Verificar("V-14", "Vértice inalcanzable (CCG sin aristas): d = ∞, ruta vacía, sin excepción",
            !ri.EsAlcanzable(cuatro) && ri.ReconstruirRuta(cuatro).Count == 0 && ri.Pasos.Count == 10,
            $"d(MCV, CCG) = {VistasGrafo.F(ri.Distancias[cuatro])}, ruta = [{Claves(aislado, ri.ReconstruirRuta(cuatro))}], iteraciones = {ri.Pasos.Count} (CCG nunca se fija)");

        int rechazos = 0;
        foreach (Action intento in new Action[]
                 {
                     () => g.AgregarArista("MCV", "SAB", 10),   // duplicada
                     () => g.AgregarArista("MCV", "MCV", 5),    // bucle
                     () => g.AgregarArista("MCV", "ZAC", -50),  // peso negativo
                     () => g.AgregarArista("MCV", "XYZ", 50),   // vértice inexistente
                 })
        {
            try
            {
                intento();
            }
            catch (ArgumentException)
            {
                rechazos++;
            }
            catch (KeyNotFoundException)
            {
                rechazos++;
            }
        }

        var dirigido = new GrafoPonderado(dirigido: true);
        int a1 = dirigido.AgregarVertice("Almacén", "ALM");
        int b1 = dirigido.AgregarVertice("Planta", "PLA");
        dirigido.AgregarArista(a1, b1, 40);
        ResultadoDijkstra rd = AlgoritmoDijkstra.Ejecutar(dirigido, b1);
        Verificar("V-15", "Validaciones: arista duplicada, bucle, peso negativo y vértice inexistente rechazados; dígrafo ALM→PLA sin regreso",
            rechazos == 4 && g.CantidadAristas == 16 && !rd.EsAlcanzable(a1) && AlgoritmoDijkstra.Ejecutar(dirigido, a1).Distancias[b1] == 40,
            $"rechazos = {rechazos}/4, |E| sigue en {g.CantidadAristas}; dígrafo: d(ALM,PLA) = 40, d(PLA,ALM) = {VistasGrafo.F(rd.Distancias[a1])}");

        Console.WriteLine();
        string resumen = $"RESULTADO: {_aprobadas}/{_total} pruebas aprobadas.";
        if (_aprobadas == _total)
        {
            Consola.Exito(resumen);
        }
        else
        {
            Consola.Error(resumen);
        }

        return _aprobadas == _total;
    }

    private static void Ruta(string id, GrafoPonderado g, string o, string d, double km, string ruta)
    {
        ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, g.IndiceDe(o));
        string obtenida = Claves(g, r.ReconstruirRuta(g.IndiceDe(d)));
        Verificar(id, $"Ruta óptima {o} → {d}: esperado {km} km por [{ruta}]",
            r.Distancias[g.IndiceDe(d)].Equals(km) && obtenida == ruta,
            $"d = {VistasGrafo.F(r.Distancias[g.IndiceDe(d)])} km, ruta = [{obtenida}]");
    }

    private static string Claves(GrafoPonderado g, List<int> ruta) => string.Join(" ", ruta.Select(i => g.Vertices[i].Clave));

    private static bool Simetrica(double[,] m, int n)
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (!m[i, j].Equals(m[j, i]))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static void Verificar(string id, string escenario, bool ok, string salida)
    {
        _total++;
        if (ok)
        {
            _aprobadas++;
        }

        Console.WriteLine($"\n[{id}] {escenario}");
        Console.WriteLine($"   Resultado: {salida}");
        if (ok)
        {
            Consola.Exito("PASA");
        }
        else
        {
            Consola.Error("FALLA");
        }
    }
}
