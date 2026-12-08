using System.Text;
using Tarea3_2_EstructurasDinamicas.UI;

namespace Tarea3_2_EstructurasDinamicas;

/// <summary>
/// Punto de entrada. Modos:
/// <list type="bullet">
/// <item><c>dotnet run</c>: menú interactivo.</item>
/// <item><c>dotnet run -- --demo</c>: lista doble + colecciones nativas (no interactivo).</item>
/// <item><c>dotnet run -c Release -- --benchmark</c>: mediciones de memoria, caché y GC.</item>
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
                DemoListaDoble.Ejecutar();
                DemoColeccionesNativas.Ejecutar();
                return 0;
            case "--benchmark":
                MedicionMemoria.Ejecutar();
                return 0;
            case "--ayuda":
            case "--help":
            case "-h":
                Console.WriteLine("Uso: dotnet run [-c Release] [-- --demo | --benchmark | --ayuda]");
                return 0;
            default:
                Console.Error.WriteLine($"Opción desconocida: {args[0]}. Use --ayuda.");
                return 1;
        }
    }
}
