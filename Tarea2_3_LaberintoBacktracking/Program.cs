using System.Text;
using Spectre.Console;
using Tarea2_3_LaberintoBacktracking.UI;

namespace Tarea2_3_LaberintoBacktracking;

/// <summary>Punto de entrada. Modos: menú interactivo, --analisis, --demo, --estres N M [semilla].</summary>
public static class Program
{
    /// <summary>Main.</summary>
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            string modo = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
            switch (modo)
            {
                case "":
                    MenuPrincipal.Ejecutar();
                    break;

                case "--analisis":
                case "--análisis":
                    MenuPrincipal.Banner();
                    VistaAnalisis.EjecutarYMostrar();
                    break;

                case "--demo":
                    MenuPrincipal.Demo();
                    break;

                case "--estres":
                    MenuPrincipal.Banner();
                    int filas = args.Length > 1 && int.TryParse(args[1], out int f) ? f : 301;
                    int columnas = args.Length > 2 && int.TryParse(args[2], out int c) ? c : filas;
                    int? semilla = args.Length > 3 && int.TryParse(args[3], out int s) && s > 0 ? s : null;
                    PruebaEstres.Ejecutar(filas, columnas, semilla);
                    break;

                case "--ayuda":
                case "--help":
                case "-h":
                    MostrarAyuda();
                    break;

                default:
                    AnsiConsole.MarkupLine($"[red]Opción desconocida:[/] {Markup.Escape(args[0])}");
                    MostrarAyuda();
                    return 1;
            }

            return 0;
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex, ExceptionFormats.ShortenEverything);
            return 2;
        }
    }

    private static void MostrarAyuda()
    {
        var tabla = new Table().Border(TableBorder.Rounded).AddColumn("Comando").AddColumn("Descripción");
        tabla.AddRow("dotnet run", "Menú interactivo");
        tabla.AddRow("dotnet run -- --analisis", "Estudio multi-profundidad (tabla + gráficas + diagnóstico + CSV)");
        tabla.AddRow("dotnet run -- --demo", "Animación 15x15 + estudio completo (no interactivo)");
        tabla.AddRow("dotnet run -- --estres N [[M]] [[semilla]]", "Prueba de estrés no interactiva");
        tabla.AddRow("dotnet run -- --ayuda", "Esta ayuda");
        AnsiConsole.Write(tabla);
    }
}
