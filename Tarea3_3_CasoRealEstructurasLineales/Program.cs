using System;
using System.Text;
using Tarea3_3_CasoRealEstructurasLineales.UI;

namespace Tarea3_3_CasoRealEstructurasLineales;

/// <summary>
/// Punto de entrada del Sistema de Despacho y Control de Tráfico Aéreo. Modos:
/// <list type="bullet">
/// <item><c>dotnet run</c>: menú interactivo.</item>
/// <item><c>dotnet run -- --simulacion</c>: simulación automática.</item>
/// <item><c>dotnet run -- --pruebas</c>: casos de prueba CP-01…CP-12 (código de salida 1 si alguno falla).</item>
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
            case "--simulacion":
            case "--simulación":
                Simulacion.Ejecutar();
                return 0;
            case "--pruebas":
                return PruebasAutomatizadas.Ejecutar() ? 0 : 1;
            case "--ayuda":
            case "--help":
            case "-h":
                Console.WriteLine("Uso: dotnet run [-- --simulacion | --pruebas | --ayuda]");
                return 0;
            default:
                Console.Error.WriteLine($"Opción desconocida: {args[0]}. Use --ayuda.");
                return 1;
        }
    }
}
