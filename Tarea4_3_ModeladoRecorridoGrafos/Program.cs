using System.Text;
using Tarea4_3_ModeladoRecorridoGrafos.Datos;
using Tarea4_3_ModeladoRecorridoGrafos.Grafos;
using Tarea4_3_ModeladoRecorridoGrafos.UI;

namespace Tarea4_3_ModeladoRecorridoGrafos;

/// <summary>
/// Punto de entrada del Sistema de Optimización de Rutas de Distribución Logística. Modos:
/// <list type="bullet">
/// <item><c>dotnet run</c>: menú interactivo.</item>
/// <item><c>dotnet run -- --demo</c>: demostración completa no interactiva.</item>
/// <item><c>dotnet run -- --pruebas</c>: pruebas V-01…V-15 (código de salida 1 si alguna falla).</item>
/// <item><c>dotnet run -- --dot [ORIGEN [DESTINO]]</c>: exporta el grafo a DOT (Graphviz); con origen
/// resalta el árbol de caminos mínimos y con destino, la ruta óptima.</item>
/// </list>
/// </summary>
public static class Program
{
    /// <summary>Main.</summary>
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string modo = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
        switch (modo)
        {
            case "":
                MenuPrincipal.Ejecutar();
                return 0;
            case "--demo":
                MenuPrincipal.Demo();
                return 0;
            case "--pruebas":
                return PruebasGrafo.Ejecutar() ? 0 : 1;
            case "--dot":
                return ExportarDot(args);
            case "--ayuda":
            case "--help":
            case "-h":
                Console.WriteLine("Uso: dotnet run [-- --demo | --pruebas | --dot [ORIGEN [DESTINO]] | --ayuda]");
                return 0;
            default:
                Console.Error.WriteLine($"Opción desconocida: {args[0]}. Use --ayuda.");
                return 1;
        }
    }

    private static int ExportarDot(string[] args)
    {
        GrafoPonderado g = RedLogistica.Construir();
        if (args.Length == 1)
        {
            Console.Write(ExportadorDot.Exportar(g, "Red logística: 10 centros, 16 tramos (km)"));
            return 0;
        }

        int o = g.IndiceDe(args[1]);
        ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, o);
        if (args.Length == 2)
        {
            Console.Write(ExportadorDot.Exportar(g, $"Árbol de caminos mínimos desde {g.Vertices[o].Nombre}", arbol: r));
            return 0;
        }

        int d = g.IndiceDe(args[2]);
        Console.Write(ExportadorDot.Exportar(g,
            $"Ruta óptima {g.Vertices[o].Nombre} → {g.Vertices[d].Nombre}: {VistasGrafo.F(r.Distancias[d])} km",
            ruta: r.ReconstruirRuta(d)));
        return 0;
    }
}
