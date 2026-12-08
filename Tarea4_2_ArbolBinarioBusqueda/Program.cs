using System.Text;
using Tarea4_2_ArbolBinarioBusqueda.UI;

namespace Tarea4_2_ArbolBinarioBusqueda;

/// <summary>
/// Punto de entrada. Modos:
/// <list type="bullet">
/// <item><c>dotnet run</c>: menú interactivo.</item>
/// <item><c>dotnet run -- --pruebas</c>: suite automatizada (código de salida 1 si alguna falla).</item>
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
            case "--pruebas":
                return PruebasABB.Ejecutar() ? 0 : 1;
            case "--ayuda":
            case "--help":
            case "-h":
                Console.WriteLine("Uso: dotnet run [-- --pruebas | --ayuda]");
                return 0;
            default:
                Console.Error.WriteLine($"Opción desconocida: {args[0]}. Use --ayuda.");
                return 1;
        }
    }
}
