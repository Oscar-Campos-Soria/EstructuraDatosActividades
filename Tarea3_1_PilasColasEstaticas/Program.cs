using System;
using System.Text;
using Tarea3_1_PilasColasEstaticas.UI;

namespace Tarea3_1_PilasColasEstaticas;

/// <summary>
/// Punto de entrada. Modos:
/// <list type="bullet">
/// <item><c>dotnet run</c>: menú interactivo.</item>
/// <item><c>dotnet run -- --demo</c>: demostración automática de casos límite.</item>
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
                MenuInteractivo.Ejecutar();
                return 0;

            case "--demo":
                DemoAutomatica.Ejecutar();
                return 0;

            case "--ayuda":
            case "-h":
            case "--help":
                Console.WriteLine("Uso: dotnet run [-- --demo | --ayuda]");
                return 0;

            default:
                Console.Error.WriteLine($"Opción desconocida: {args[0]}. Use --ayuda.");
                return 1;
        }
    }
}
