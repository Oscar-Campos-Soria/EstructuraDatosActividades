namespace Tarea4_3_ModeladoRecorridoGrafos.Grafos;

/// <summary>Vértice del grafo: un centro de distribución.</summary>
/// <param name="Indice">Posición 0..V-1 (fila/columna en la matriz).</param>
/// <param name="Nombre">Nombre de la ciudad.</param>
/// <param name="Clave">Clave corta de 3 letras usada en tablas.</param>
public sealed record Vertice(int Indice, string Nombre, string Clave);

/// <summary>Arista ponderada <c>Origen → Destino</c> con su peso (km).</summary>
/// <param name="Origen">Índice del vértice origen.</param>
/// <param name="Destino">Índice del vértice destino.</param>
/// <param name="Peso">Peso no negativo (distancia en km).</param>
public readonly record struct Arista(int Origen, int Destino, double Peso);

/// <summary>
/// Grafo ponderado G = (V, E, w) implementado desde cero.
/// <para>La <b>representación primaria</b> es la <b>lista de adyacencia</b> (<c>List&lt;Arista&gt;[]</c>):
/// espacio O(V + E), ideal para redes dispersas como una red carretera. La <b>matriz de
/// adyacencia</b> equivalente (espacio O(V²), consulta de arista O(1)) se construye bajo demanda
/// con <see cref="ObtenerMatrizAdyacencia"/>.</para>
/// <para>Si el grafo no es dirigido, cada arista {u, v} se guarda en ambas listas.</para>
/// </summary>
public sealed class GrafoPonderado
{
    private readonly List<Vertice> _vertices = [];
    private readonly List<List<Arista>> _adyacencia = [];
    private readonly Dictionary<string, int> _indicePorClave = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Crea un grafo vacío.</summary>
    /// <param name="dirigido"><c>true</c> para un dígrafo (vías de un solo sentido).</param>
    public GrafoPonderado(bool dirigido = false) => EsDirigido = dirigido;

    /// <summary>Indica si las aristas tienen sentido.</summary>
    public bool EsDirigido { get; }

    /// <summary>|V|.</summary>
    public int CantidadVertices => _vertices.Count;

    /// <summary>|E|: aristas lógicas (una por par en un grafo no dirigido).</summary>
    public int CantidadAristas { get; private set; }

    /// <summary>Vértices en orden de índice.</summary>
    public IReadOnlyList<Vertice> Vertices => _vertices;

    /// <summary>
    /// Densidad: E / E_máx, con E_máx = V(V−1)/2 (no dirigido) o V(V−1) (dirigido).
    /// Cerca de 0 = disperso; cerca de 1 = denso.
    /// </summary>
    public double Densidad
    {
        get
        {
            double v = CantidadVertices;
            double maximo = EsDirigido ? v * (v - 1) : v * (v - 1) / 2;
            return maximo == 0 ? 0 : CantidadAristas / maximo;
        }
    }

    /// <summary>Agrega un vértice y devuelve su índice. O(1) amortizado.</summary>
    /// <exception cref="ArgumentException">Si la clave ya existe o está vacía.</exception>
    public int AgregarVertice(string nombre, string clave)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentException.ThrowIfNullOrWhiteSpace(clave);
        if (_indicePorClave.ContainsKey(clave))
        {
            throw new ArgumentException($"Ya existe un vértice con la clave '{clave}'.", nameof(clave));
        }

        int indice = _vertices.Count;
        _vertices.Add(new Vertice(indice, nombre, clave.ToUpperInvariant()));
        _adyacencia.Add([]);
        _indicePorClave[clave] = indice;
        return indice;
    }

    /// <summary>
    /// Agrega una arista ponderada. Rechaza pesos negativos (Dijkstra los exige ≥ 0), bucles
    /// y aristas repetidas. O(grado(u)).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si un índice no existe o el peso es negativo, NaN o infinito.</exception>
    /// <exception cref="ArgumentException">Si es un bucle o la arista ya existe.</exception>
    public void AgregarArista(int origen, int destino, double peso)
    {
        ValidarIndice(origen);
        ValidarIndice(destino);
        if (double.IsNaN(peso) || double.IsInfinity(peso) || peso < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(peso), peso, "El peso debe ser un número finito no negativo (requisito de Dijkstra).");
        }

        if (origen == destino)
        {
            throw new ArgumentException($"No se permiten bucles ({_vertices[origen].Clave} → {_vertices[origen].Clave}).");
        }

        if (ExisteArista(origen, destino))
        {
            throw new ArgumentException($"La arista {_vertices[origen].Clave} → {_vertices[destino].Clave} ya existe.");
        }

        _adyacencia[origen].Add(new Arista(origen, destino, peso));
        if (!EsDirigido)
        {
            _adyacencia[destino].Add(new Arista(destino, origen, peso));
        }

        CantidadAristas++;
    }

    /// <summary>Versión por clave de <see cref="AgregarArista(int, int, double)"/>.</summary>
    public void AgregarArista(string origen, string destino, double peso) => AgregarArista(IndiceDe(origen), IndiceDe(destino), peso);

    /// <summary>Índice del vértice con la clave o el nombre dado (sin distinguir mayúsculas).</summary>
    /// <exception cref="KeyNotFoundException">Si no existe.</exception>
    public int IndiceDe(string claveONombre)
    {
        ArgumentNullException.ThrowIfNull(claveONombre);
        if (_indicePorClave.TryGetValue(claveONombre.Trim(), out int i))
        {
            return i;
        }

        foreach (Vertice v in _vertices)
        {
            if (string.Equals(v.Nombre, claveONombre.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return v.Indice;
            }
        }

        throw new KeyNotFoundException($"No existe la ciudad '{claveONombre}'.");
    }

    /// <summary>Aristas que salen de <paramref name="vertice"/> (su lista de adyacencia). O(1).</summary>
    public IReadOnlyList<Arista> Vecinos(int vertice)
    {
        ValidarIndice(vertice);
        return _adyacencia[vertice];
    }

    /// <summary>Grado (número de aristas incidentes en un grafo no dirigido; de salida en uno dirigido).</summary>
    public int Grado(int vertice) => Vecinos(vertice).Count;

    /// <summary>Indica si existe la arista <c>origen → destino</c>. O(grado) con lista.</summary>
    public bool ExisteArista(int origen, int destino)
    {
        foreach (Arista a in _adyacencia[origen])
        {
            if (a.Destino == destino)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Peso de la arista <c>origen → destino</c> o ∞ si no existe.</summary>
    public double Peso(int origen, int destino)
    {
        foreach (Arista a in _adyacencia[origen])
        {
            if (a.Destino == destino)
            {
                return a.Peso;
            }
        }

        return double.PositiveInfinity;
    }

    /// <summary>
    /// Construye la matriz de adyacencia equivalente: <c>M[i,j] = w(i,j)</c>, <c>0</c> en la
    /// diagonal y <c>∞</c> si no hay arista. O(V² + E).
    /// </summary>
    public double[,] ObtenerMatrizAdyacencia()
    {
        int n = CantidadVertices;
        var m = new double[n, n];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                m[i, j] = i == j ? 0 : double.PositiveInfinity;
            }

            foreach (Arista a in _adyacencia[i])
            {
                m[i, a.Destino] = a.Peso;
            }
        }

        return m;
    }

    /// <summary>Todas las aristas lógicas (sin repetir el sentido inverso si no es dirigido).</summary>
    public IEnumerable<Arista> Aristas()
    {
        for (int i = 0; i < _adyacencia.Count; i++)
        {
            foreach (Arista a in _adyacencia[i])
            {
                if (EsDirigido || a.Origen < a.Destino)
                {
                    yield return a;
                }
            }
        }
    }

    private void ValidarIndice(int i)
    {
        if (i < 0 || i >= _vertices.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(i), i, $"Índice de vértice inválido (0-{_vertices.Count - 1}).");
        }
    }
}
