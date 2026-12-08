using System.Globalization;
using System.Text;
using Tarea4_3_ModeladoRecorridoGrafos.Datos;
using Tarea4_3_ModeladoRecorridoGrafos.Grafos;

namespace Tarea4_3_ModeladoRecorridoGrafos.UI;

/// <summary>Presentación en consola del grafo, de sus representaciones y de la traza de Dijkstra.</summary>
public static class VistasGrafo
{
    private const int AnchoCelda = 9;

    /// <summary>Formatea una distancia (∞ si es infinita).</summary>
    public static string F(double d) =>
        double.IsPositiveInfinity(d) ? "∞" : d.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>Mapa ASCII y resumen estructural de la red.</summary>
    public static void MostrarTopologia(GrafoPonderado g)
    {
        ArgumentNullException.ThrowIfNull(g);
        Consola.Subtitulo("Topología de la red de distribución (distancias en km, norte arriba)");
        Console.WriteLine(RedLogistica.MapaAscii);
        Console.WriteLine();
        Console.WriteLine($"  G = (V, E, w)  ·  |V| = {g.CantidadVertices}  ·  |E| = {g.CantidadAristas}  ·  " +
                          $"{(g.EsDirigido ? "dirigido" : "no dirigido")}, ponderado (km)  ·  densidad = " +
                          $"{g.Densidad.ToString("0.000", CultureInfo.InvariantCulture)} (disperso)");
        Console.Write("  Grados: ");
        Console.WriteLine(string.Join("  ", g.Vertices.Select(v => $"{v.Clave}={g.Grado(v.Indice)}")));
        double total = g.Aristas().Sum(a => a.Peso);
        Console.WriteLine($"  Kilómetros totales de la red: {F(total)} km  ·  suma de grados = {g.Vertices.Sum(v => g.Grado(v.Indice))} = 2|E|");
    }

    /// <summary>Lista de adyacencia: para cada vértice, sus vecinos con el peso de la arista.</summary>
    public static void MostrarListaAdyacencia(GrafoPonderado g)
    {
        ArgumentNullException.ThrowIfNull(g);
        Consola.Subtitulo($"Lista de adyacencia · espacio O(V + E) = {g.CantidadVertices} cabeceras + {2 * g.CantidadAristas} entradas");
        foreach (Vertice v in g.Vertices)
        {
            string vecinos = string.Join(" → ", g.Vecinos(v.Indice).Select(a => $"[{g.Vertices[a.Destino].Clave}, {F(a.Peso)}]"));
            Console.WriteLine($"  {v.Indice,2} {v.Clave} {v.Nombre,-16}│ → {vecinos} → null");
        }
    }

    /// <summary>Matriz de adyacencia equivalente (∞ = sin arista, 0 en la diagonal).</summary>
    public static void MostrarMatrizAdyacencia(GrafoPonderado g)
    {
        ArgumentNullException.ThrowIfNull(g);
        double[,] m = g.ObtenerMatrizAdyacencia();
        int n = g.CantidadVertices;
        int conArista = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i != j && !double.IsPositiveInfinity(m[i, j]))
                {
                    conArista++;
                }
            }
        }

        Consola.Subtitulo($"Matriz de adyacencia {n}×{n} · espacio O(V²) = {n * n} celdas, {conArista} con arista ({100.0 * conArista / (n * n):0.0} %)");
        ImprimirMatriz(g, m);
        Console.WriteLine($"  Simétrica (grafo no dirigido): {EsSimetrica(m, n)}");
    }

    /// <summary>Imprime una matriz V×V con las claves como encabezados.</summary>
    public static void ImprimirMatriz(GrafoPonderado g, double[,] m)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(m);
        int n = g.CantidadVertices;
        var sb = new StringBuilder("        ");
        foreach (Vertice v in g.Vertices)
        {
            sb.Append(v.Clave.PadLeft(6));
        }

        Console.WriteLine(sb.ToString());
        Console.WriteLine("       ┌" + new string('─', 6 * n + 1));
        for (int i = 0; i < n; i++)
        {
            sb.Clear().Append($"   {g.Vertices[i].Clave} │");
            for (int j = 0; j < n; j++)
            {
                sb.Append(F(m[i, j]).PadLeft(6));
            }

            Console.WriteLine(sb.ToString());
        }
    }

    /// <summary>
    /// Traza completa de Dijkstra: (1) bitácora de relajaciones por iteración y (2) tabla de iteraciones
    /// con d[v]/pred[v] por columna.
    /// </summary>
    public static void MostrarTraza(GrafoPonderado g, ResultadoDijkstra r)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(r);
        string s = g.Vertices[r.Origen].Clave;
        Consola.Subtitulo($"Traza de Dijkstra desde {s} ({g.Vertices[r.Origen].Nombre}) · relajaciones por iteración");
        Console.WriteLine($"  Inicialización: d[{s}] = 0; d[v] = ∞ para v ≠ {s}; pred[v] = —; S = ∅");
        foreach (PasoDijkstra p in r.Pasos)
        {
            string u = g.Vertices[p.Seleccionado].Clave;
            Console.WriteLine($"  It {p.Iteracion,2}: u = {u} (mín. d entre no visitados = {F(p.DistanciaSeleccionado)}) → se fija; " +
                              $"S = {{{string.Join(", ", Enumerable.Range(0, p.Visitados.Length).Where(i => p.Visitados[i]).Select(i => g.Vertices[i].Clave))}}}");
            foreach (Relajacion x in p.Relajaciones)
            {
                string v = g.Vertices[x.Vecino].Clave;
                string linea = x.YaVisitado
                    ? $"         {u}→{v} (w={F(x.Peso)}): {v} ya está en S, se omite"
                    : x.Mejoro
                        ? $"         {u}→{v} (w={F(x.Peso)}): {F(p.DistanciaSeleccionado)} + {F(x.Peso)} = {F(x.Candidata)} < {F(x.DistanciaAnterior)} ⇒ d[{v}] = {F(x.Candidata)}, pred[{v}] = {u}  ✔"
                        : $"         {u}→{v} (w={F(x.Peso)}): {F(p.DistanciaSeleccionado)} + {F(x.Peso)} = {F(x.Candidata)} ≥ {F(x.DistanciaAnterior)} ⇒ sin cambio";
                Console.WriteLine(linea);
            }
        }

        if (r.ParadaTemprana)
        {
            Consola.Nota("Parada temprana: el destino ya tiene distancia definitiva; no hace falta fijar el resto.");
        }

        MostrarTablaIteraciones(g, r);
    }

    /// <summary>Tabla clásica de Dijkstra: una fila por iteración, una columna por vértice (d/pred).</summary>
    public static void MostrarTablaIteraciones(GrafoPonderado g, ResultadoDijkstra r)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(r);
        Consola.Subtitulo("Tabla de iteraciones  (d/pred = tentativa · *d = se fija en esa iteración · ✓ = ya definitivo)");
        var sb = new StringBuilder("  It │ Fija │");
        foreach (Vertice v in g.Vertices)
        {
            sb.Append(Centrar(v.Clave, AnchoCelda));
        }

        string encabezado = sb.ToString();
        Console.WriteLine(encabezado);
        Console.WriteLine("  ───┼──────┼" + new string('─', AnchoCelda * g.CantidadVertices));

        sb.Clear().Append("   0 │  —   │");
        foreach (Vertice v in g.Vertices)
        {
            sb.Append(Centrar(v.Indice == r.Origen ? "0/—" : F(r.DistanciasIniciales[v.Indice]), AnchoCelda));
        }

        Console.WriteLine(sb.ToString());

        bool[] antes = new bool[g.CantidadVertices];
        foreach (PasoDijkstra p in r.Pasos)
        {
            sb.Clear().Append($"  {p.Iteracion,2} │ {g.Vertices[p.Seleccionado].Clave,-4} │");
            for (int i = 0; i < g.CantidadVertices; i++)
            {
                string celda;
                if (antes[i])
                {
                    celda = "✓";
                }
                else if (i == p.Seleccionado)
                {
                    celda = "*" + F(p.Distancias[i]);
                }
                else if (double.IsPositiveInfinity(p.Distancias[i]))
                {
                    celda = "∞";
                }
                else
                {
                    celda = $"{F(p.Distancias[i])}/{(p.Predecesores[i] < 0 ? "—" : g.Vertices[p.Predecesores[i]].Clave)}";
                }

                sb.Append(Centrar(celda, AnchoCelda));
            }

            Console.WriteLine(sb.ToString());
            antes[p.Seleccionado] = true;
        }
    }

    /// <summary>Detalle tramo por tramo de la ruta óptima hacia <paramref name="destino"/>.</summary>
    public static void MostrarRuta(GrafoPonderado g, ResultadoDijkstra r, int destino)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(r);
        Vertice o = g.Vertices[r.Origen];
        Vertice t = g.Vertices[destino];
        Consola.Subtitulo($"Ruta óptima {o.Clave} → {t.Clave}");
        List<int> ruta = r.ReconstruirRuta(destino);
        if (ruta.Count == 0)
        {
            Consola.Error($"{t.Nombre} es inalcanzable desde {o.Nombre} (d = ∞).");
            return;
        }

        Console.WriteLine($"  {string.Join(" → ", ruta.Select(i => g.Vertices[i].Nombre))}");
        Console.WriteLine("  ┌────────────┬────────┬───────────┬──────────────────────────────────────────┐");
        Console.WriteLine("  │ Tramo      │   km   │ Acumulado │ Vía                                      │");
        Console.WriteLine("  ├────────────┼────────┼───────────┼──────────────────────────────────────────┤");
        double acumulado = 0;
        for (int k = 1; k < ruta.Count; k++)
        {
            double w = g.Peso(ruta[k - 1], ruta[k]);
            acumulado += w;
            string a = g.Vertices[ruta[k - 1]].Clave, b = g.Vertices[ruta[k]].Clave;
            Console.WriteLine($"  │ {a} → {b,-5}│ {F(w),6} │ {F(acumulado),9} │ {Via(a, b),-40} │");
        }

        Console.WriteLine("  └────────────┴────────┴───────────┴──────────────────────────────────────────┘");
        Consola.Exito($"Distancia mínima: {F(r.Distancias[destino])} km · {ruta.Count - 1} tramo(s) · tiempo estimado " +
                      $"{RedLogistica.Tiempo(r.Distancias[destino])} a {RedLogistica.VelocidadPromedioKmH} km/h · " +
                      $"{r.Pasos.Count} iteración(es){(r.ParadaTemprana ? " (parada temprana)" : string.Empty)}");
    }

    /// <summary>Tabla de rutas óptimas desde el origen hacia todos los destinos (árbol de caminos mínimos).</summary>
    public static void MostrarTodasLasRutas(GrafoPonderado g, ResultadoDijkstra r)
    {
        ArgumentNullException.ThrowIfNull(g);
        ArgumentNullException.ThrowIfNull(r);
        Consola.Subtitulo($"Rutas óptimas desde {g.Vertices[r.Origen].Nombre} hacia todos los centros");
        Console.WriteLine("  ┌─────────────────┬────────┬─────────┬──────┬──────────────────────────────────────┐");
        Console.WriteLine("  │ Destino         │  km    │ Tiempo  │ Pred │ Ruta                                 │");
        Console.WriteLine("  ├─────────────────┼────────┼─────────┼──────┼──────────────────────────────────────┤");
        foreach (Vertice v in g.Vertices.OrderBy(v => r.Distancias[v.Indice]))
        {
            List<int> ruta = r.ReconstruirRuta(v.Indice);
            string pred = r.Predecesores[v.Indice] < 0 ? "—" : g.Vertices[r.Predecesores[v.Indice]].Clave;
            string texto = ruta.Count == 0 ? "(inalcanzable)" : string.Join("→", ruta.Select(i => g.Vertices[i].Clave));
            string tiempo = double.IsPositiveInfinity(r.Distancias[v.Indice]) ? "—" : RedLogistica.Tiempo(r.Distancias[v.Indice]);
            Console.WriteLine($"  │ {v.Nombre,-15} │ {F(r.Distancias[v.Indice]),6} │ {tiempo,7} │ {pred,-4} │ {texto,-36} │");
        }

        Console.WriteLine("  └─────────────────┴────────┴─────────┴──────┴──────────────────────────────────────┘");
    }

    /// <summary>Matriz de distancias mínimas entre todos los pares (Dijkstra desde cada origen).</summary>
    public static void MostrarTodosLosPares(GrafoPonderado g)
    {
        ArgumentNullException.ThrowIfNull(g);
        int n = g.CantidadVertices;
        var m = new double[n, n];
        for (int s = 0; s < n; s++)
        {
            ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, s);
            for (int t = 0; t < n; t++)
            {
                m[s, t] = r.Distancias[t];
            }
        }

        Consola.Subtitulo($"Matriz de distancias mínimas (km) · Dijkstra ejecutado desde los {n} orígenes");
        ImprimirMatriz(g, m);
    }

    /// <summary>Vía carretera registrada para el tramo a–b.</summary>
    public static string Via(string a, string b)
    {
        foreach (var t in RedLogistica.Tramos)
        {
            if ((t.A == a && t.B == b) || (t.A == b && t.B == a))
            {
                return t.Via;
            }
        }

        return "—";
    }

    private static bool EsSimetrica(double[,] m, int n)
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

    private static string Centrar(string texto, int ancho)
    {
        int relleno = Math.Max(0, ancho - texto.Length);
        int izq = relleno / 2;
        return new string(' ', izq) + texto + new string(' ', relleno - izq);
    }
}
