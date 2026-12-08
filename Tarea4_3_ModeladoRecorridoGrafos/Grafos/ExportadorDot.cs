using System.Globalization;
using System.Text;

namespace Tarea4_3_ModeladoRecorridoGrafos.Grafos;

/// <summary>
/// Genera la descripción del grafo en lenguaje DOT de Graphviz, para renderizarla como SVG vectorial:
/// <c>dotnet run -- --dot MCV SLP | neato -n -Tsvg -o red.svg</c>.
/// Se puede resaltar una ruta o el árbol de caminos mínimos de un resultado de Dijkstra.
/// </summary>
public static class ExportadorDot
{
    /// <summary>Posiciones (pulgadas) para una disposición aproximadamente geográfica (norte arriba).</summary>
    private static readonly Dictionary<string, (double X, double Y)> Posiciones = new()
    {
        ["PNG"] = (6.3, 13.4), ["SAB"] = (4.4, 12.0), ["NLD"] = (8.8, 11.6), ["MCV"] = (4.4, 10.0),
        ["MTY"] = (8.2, 8.7), ["SAL"] = (5.2, 7.9), ["TRC"] = (0.9, 8.6), ["ZAC"] = (2.0, 3.8),
        ["MAT"] = (7.4, 5.0), ["SLP"] = (5.2, 2.4),
    };

    /// <summary>Exporta el grafo a DOT.</summary>
    /// <param name="g">Grafo.</param>
    /// <param name="titulo">Etiqueta del diagrama.</param>
    /// <param name="ruta">Ruta a resaltar (índices), o <c>null</c>.</param>
    /// <param name="arbol">Resultado de Dijkstra cuyo árbol de caminos mínimos se resalta, o <c>null</c>.</param>
    public static string Exportar(GrafoPonderado g, string titulo, IReadOnlyList<int>? ruta = null, ResultadoDijkstra? arbol = null)
    {
        ArgumentNullException.ThrowIfNull(g);
        var enRuta = new HashSet<(int, int)>();
        var nodosRuta = new HashSet<int>(ruta ?? []);
        if (ruta is not null)
        {
            for (int k = 1; k < ruta.Count; k++)
            {
                enRuta.Add((Math.Min(ruta[k - 1], ruta[k]), Math.Max(ruta[k - 1], ruta[k])));
            }
        }

        var enArbol = new HashSet<(int, int)>();
        if (arbol is not null)
        {
            for (int v = 0; v < g.CantidadVertices; v++)
            {
                int p = arbol.Predecesores[v];
                if (p >= 0)
                {
                    enArbol.Add((Math.Min(p, v), Math.Max(p, v)));
                }
            }
        }

        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine(g.EsDirigido ? "digraph Red {" : "graph Red {");
        sb.AppendLine($"  graph [label=\"{titulo}\", labelloc=t, fontsize=20, fontname=\"DejaVu Sans Bold\", bgcolor=white, pad=0.3];");
        sb.AppendLine("  node  [shape=box, style=\"rounded,filled\", fillcolor=\"#eef5fc\", color=\"#0b3d6e\", penwidth=1.6, fontname=\"DejaVu Sans\", fontsize=13, width=1.5, height=0.62, fixedsize=true];");
        sb.AppendLine("  edge  [color=\"#8a9bb0\", penwidth=1.8, fontname=\"DejaVu Sans Bold\", fontsize=12, fontcolor=\"#33475b\"];");

        foreach (Vertice v in g.Vertices)
        {
            (double x, double y) = Posiciones.TryGetValue(v.Clave, out var p) ? p : (v.Indice * 1.5, 0);
            string estilo = string.Empty;
            if (nodosRuta.Contains(v.Indice))
            {
                bool extremo = ruta![0] == v.Indice || ruta[^1] == v.Indice;
                estilo = extremo ? ", fillcolor=\"#c0392b\", fontcolor=white, color=\"#7b241c\"" : ", fillcolor=\"#f5b7b1\", color=\"#c0392b\"";
            }
            else if (arbol is not null && v.Indice == arbol.Origen)
            {
                estilo = ", fillcolor=\"#0b3d6e\", fontcolor=white";
            }

            string extra = arbol is not null && !double.IsPositiveInfinity(arbol.Distancias[v.Indice])
                ? $"\\nd = {arbol.Distancias[v.Indice].ToString("0", ci)} km" : string.Empty;
            string alto = extra.Length > 0 ? ", height=0.85" : string.Empty;
            sb.AppendLine(ci, $"  {v.Clave} [label=\"{v.Nombre}\\n({v.Clave}){extra}\", pos=\"{x.ToString(ci)},{y.ToString(ci)}!\"{estilo}{alto}];");
        }

        string conector = g.EsDirigido ? "->" : "--";
        foreach (Arista a in g.Aristas())
        {
            var clave = (Math.Min(a.Origen, a.Destino), Math.Max(a.Origen, a.Destino));
            string estilo = enRuta.Contains(clave)
                ? ", color=\"#c0392b\", penwidth=5, fontcolor=\"#c0392b\""
                : enArbol.Contains(clave)
                    ? ", color=\"#1f7a4d\", penwidth=4, fontcolor=\"#1f7a4d\""
                    : (ruta is not null || arbol is not null ? ", style=dashed" : string.Empty);
            sb.AppendLine(ci, $"  {g.Vertices[a.Origen].Clave} {conector} {g.Vertices[a.Destino].Clave} [label=\" {a.Peso.ToString("0", ci)} \"{estilo}];");
        }

        sb.AppendLine("}");
        return sb.ToString();
    }
}
