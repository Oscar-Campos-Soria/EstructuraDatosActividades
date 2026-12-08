namespace Tarea4_3_ModeladoRecorridoGrafos.Grafos;

/// <summary>Intento de relajación de la arista <c>u → v</c> durante una iteración.</summary>
/// <param name="Vecino">Índice de v.</param>
/// <param name="Peso">w(u, v).</param>
/// <param name="DistanciaAnterior">d[v] antes de relajar.</param>
/// <param name="Candidata">d[u] + w(u, v).</param>
/// <param name="Mejoro"><c>true</c> si la candidata fue menor y se actualizó d[v] y pred[v].</param>
/// <param name="YaVisitado"><c>true</c> si v ya tenía distancia definitiva (no se evalúa).</param>
public sealed record Relajacion(int Vecino, double Peso, double DistanciaAnterior, double Candidata, bool Mejoro, bool YaVisitado);

/// <summary>Una iteración del ciclo principal de Dijkstra (fila de la tabla de traza).</summary>
/// <param name="Iteracion">Número de iteración (1..V).</param>
/// <param name="Seleccionado">Vértice no visitado con la menor distancia tentativa: se fija.</param>
/// <param name="DistanciaSeleccionado">Su distancia definitiva.</param>
/// <param name="Relajaciones">Aristas salientes evaluadas.</param>
/// <param name="Distancias">Copia de d[] al terminar la iteración.</param>
/// <param name="Predecesores">Copia de pred[] al terminar la iteración.</param>
/// <param name="Visitados">Copia del conjunto S de vértices definitivos.</param>
public sealed record PasoDijkstra(
    int Iteracion, int Seleccionado, double DistanciaSeleccionado, IReadOnlyList<Relajacion> Relajaciones,
    double[] Distancias, int[] Predecesores, bool[] Visitados);

/// <summary>Resultado completo de una ejecución de Dijkstra desde un origen.</summary>
public sealed class ResultadoDijkstra
{
    internal ResultadoDijkstra(int origen, double[] distancias, int[] predecesores, IReadOnlyList<PasoDijkstra> pasos,
                               double[] distanciasIniciales, bool paradaTemprana)
    {
        Origen = origen;
        Distancias = distancias;
        Predecesores = predecesores;
        Pasos = pasos;
        DistanciasIniciales = distanciasIniciales;
        ParadaTemprana = paradaTemprana;
    }

    /// <summary>Vértice origen s.</summary>
    public int Origen { get; }

    /// <summary>d[v] = longitud del camino más corto s ⇝ v (∞ si es inalcanzable).</summary>
    public IReadOnlyList<double> Distancias { get; }

    /// <summary>pred[v] en el árbol de caminos mínimos (-1 para el origen o inalcanzables).</summary>
    public IReadOnlyList<int> Predecesores { get; }

    /// <summary>Traza paso a paso.</summary>
    public IReadOnlyList<PasoDijkstra> Pasos { get; }

    /// <summary>Estado de d[] tras la inicialización (iteración 0).</summary>
    public IReadOnlyList<double> DistanciasIniciales { get; }

    /// <summary><c>true</c> si el algoritmo se detuvo al fijar el destino solicitado.</summary>
    public bool ParadaTemprana { get; }

    /// <summary>Indica si <paramref name="destino"/> es alcanzable desde el origen.</summary>
    public bool EsAlcanzable(int destino) => !double.IsPositiveInfinity(Distancias[destino]);

    /// <summary>
    /// Reconstruye el camino s ⇝ destino siguiendo <c>pred[]</c> hacia atrás y luego invirtiéndolo. O(V).
    /// </summary>
    /// <returns>Secuencia de índices desde el origen; vacía si el destino es inalcanzable.</returns>
    public List<int> ReconstruirRuta(int destino)
    {
        var ruta = new List<int>();
        if (!EsAlcanzable(destino))
        {
            return ruta;
        }

        for (int v = destino; v != -1; v = Predecesores[v])
        {
            ruta.Add(v);
        }

        ruta.Reverse();
        return ruta;
    }
}

/// <summary>
/// Algoritmo de Dijkstra (1959) para caminos mínimos de una fuente con pesos no negativos.
/// <para>Implementación <b>O(V²)</b> con selección lineal del mínimo. Es la variante clásica que se
/// enseña con tabla de traza, y es óptima para grafos pequeños o densos. También se incluye
/// <see cref="DistanciasConMonticulo"/> (O((V + E) log V)) como verificación cruzada, y
/// <see cref="FloydWarshall"/> (O(V³)) para validar todos los pares.</para>
/// <para><b>Invariante:</b> al fijar u (agregarlo a S), d[u] ya es la distancia mínima real. Esto es
/// cierto porque todo camino alternativo saldría de S por algún vértice con distancia ≥ d[u] y los
/// pesos no negativos no pueden reducirla.</para>
/// </summary>
public static class AlgoritmoDijkstra
{
    /// <summary>Ejecuta Dijkstra desde <paramref name="origen"/> registrando la traza completa.</summary>
    /// <param name="grafo">Grafo con pesos ≥ 0.</param>
    /// <param name="origen">Vértice fuente s.</param>
    /// <param name="destino">Si se indica, termina en cuanto el destino se fija (parada temprana).</param>
    public static ResultadoDijkstra Ejecutar(GrafoPonderado grafo, int origen, int? destino = null)
    {
        ArgumentNullException.ThrowIfNull(grafo);
        int n = grafo.CantidadVertices;
        ArgumentOutOfRangeException.ThrowIfNegative(origen);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(origen, n);

        // Inicialización: d[s] = 0, d[v] = ∞, pred[v] = -1, S = ∅.
        var d = new double[n];
        var pred = new int[n];
        var visitado = new bool[n];
        Array.Fill(d, double.PositiveInfinity);
        Array.Fill(pred, -1);
        d[origen] = 0;
        double[] iniciales = (double[])d.Clone();

        var pasos = new List<PasoDijkstra>();
        bool paradaTemprana = false;

        for (int iteracion = 1; iteracion <= n; iteracion++)
        {
            // 1) Seleccionar u ∉ S con d[u] mínima (desempate: menor índice). O(V).
            int u = -1;
            for (int v = 0; v < n; v++)
            {
                if (!visitado[v] && (u == -1 || d[v] < d[u]))
                {
                    u = v;
                }
            }

            if (u == -1 || double.IsPositiveInfinity(d[u]))
            {
                break;  // lo que queda es inalcanzable
            }

            // 2) Fijar u: su distancia ya es definitiva.
            visitado[u] = true;

            // 3) Relajar cada arista (u, v): si d[u] + w < d[v] ⇒ d[v] = d[u] + w, pred[v] = u.
            var relajaciones = new List<Relajacion>();
            foreach (Arista a in grafo.Vecinos(u))
            {
                int v = a.Destino;
                double anterior = d[v];
                double candidata = d[u] + a.Peso;
                if (visitado[v])
                {
                    relajaciones.Add(new Relajacion(v, a.Peso, anterior, candidata, false, true));
                    continue;
                }

                bool mejora = candidata < d[v];
                if (mejora)
                {
                    d[v] = candidata;
                    pred[v] = u;
                }

                relajaciones.Add(new Relajacion(v, a.Peso, anterior, candidata, mejora, false));
            }

            pasos.Add(new PasoDijkstra(iteracion, u, d[u], relajaciones,
                                       (double[])d.Clone(), (int[])pred.Clone(), (bool[])visitado.Clone()));

            if (destino == u)
            {
                paradaTemprana = iteracion < n;
                break;
            }
        }

        return new ResultadoDijkstra(origen, d, pred, pasos, iniciales, paradaTemprana);
    }

    /// <summary>
    /// Variante con montículo binario (<see cref="PriorityQueue{TElement, TPriority}"/> de .NET) y
    /// eliminación perezosa de entradas obsoletas. O((V + E) log V). Solo se usa para verificar.
    /// </summary>
    public static double[] DistanciasConMonticulo(GrafoPonderado grafo, int origen)
    {
        ArgumentNullException.ThrowIfNull(grafo);
        var d = new double[grafo.CantidadVertices];
        Array.Fill(d, double.PositiveInfinity);
        d[origen] = 0;
        var heap = new PriorityQueue<int, double>();
        heap.Enqueue(origen, 0);
        while (heap.TryDequeue(out int u, out double du))
        {
            if (du > d[u])
            {
                continue;  // entrada obsoleta
            }

            foreach (Arista a in grafo.Vecinos(u))
            {
                double c = du + a.Peso;
                if (c < d[a.Destino])
                {
                    d[a.Destino] = c;
                    heap.Enqueue(a.Destino, c);
                }
            }
        }

        return d;
    }

    /// <summary>Floyd–Warshall: distancias mínimas entre todos los pares, O(V³). Solo se usa para verificar.</summary>
    public static double[,] FloydWarshall(GrafoPonderado grafo)
    {
        ArgumentNullException.ThrowIfNull(grafo);
        double[,] m = grafo.ObtenerMatrizAdyacencia();
        int n = grafo.CantidadVertices;
        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (m[i, k] + m[k, j] < m[i, j])
                    {
                        m[i, j] = m[i, k] + m[k, j];
                    }
                }
            }
        }

        return m;
    }
}
