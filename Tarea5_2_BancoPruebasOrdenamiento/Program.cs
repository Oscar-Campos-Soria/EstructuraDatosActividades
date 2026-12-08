using System.Globalization;
using System.Text;
using Spectre.Console;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;
using Tarea5_2_BancoPruebasOrdenamiento.Benchmark;
using Tarea5_2_BancoPruebasOrdenamiento.UI;
using Tarea5_2_BancoPruebasOrdenamiento.Web;

namespace Tarea5_2_BancoPruebasOrdenamiento;

/// <summary>
/// Punto de entrada. Modos:
/// <code>
/// dotnet run                                   TUI interactiva (menú con flechas)
/// dotnet run -c Release -- --benchmark         banco completo no interactivo (+ CSV/JSON)
///            [--rapido] [--tamanos 10000,50000] [--externos 100000,1000000] [--bufer 4096]
/// dotnet run -c Release -- --web [--puerto 5055] [--sin-navegador]   dashboard web
/// dotnet run -- --pruebas                      pruebas de corrección (exit 1 si alguna falla)
/// dotnet run -- --demo | --fichas | --ayuda
/// </code>
/// </summary>
public static class Program
{
    /// <summary>Main.</summary>
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (Console.IsOutputRedirected)
        {
            AnsiConsole.Profile.Width = 150;   // salida capturada (README/reporte): tablas sin recortes
        }

        string modo = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
        try
        {
            if (Opcion(args, "--bufer") is { } bufer)
            {
                ConfiguracionES.TamanoBufer = int.Parse(bufer, CultureInfo.InvariantCulture);
            }

            switch (modo)
            {
                case "":
                    AplicacionTui.Ejecutar();
                    return 0;

                case "--benchmark":
                    AplicacionTui.Banner();
                    bool rapido = args.Contains("--rapido");
                    IReadOnlyList<int> tamanos = Lista(Opcion(args, "--tamanos")) ?? (rapido ? [1_000, 5_000] : [10_000, 50_000, 100_000]);
                    var config = new ConfiguracionBanco
                    {
                        TamanosInternos = tamanos,
                        TamanosExternos = Lista(Opcion(args, "--externos")) ?? tamanos,
                    };
                    List<ResultadoEjecucion> r = AplicacionTui.Correr(config);
                    VistaResultados.MostrarTablas(r);
                    VistaResultados.MostrarGraficas(r);
                    return r.All(x => x.Verificado) ? 0 : 1;

                case "--web":
                    int puerto = int.Parse(Opcion(args, "--puerto") ?? "5055", CultureInfo.InvariantCulture);
                    using (var servidor = new ServidorDashboard(puerto))
                    {
                        servidor.Iniciar(abrirNavegador: !args.Contains("--sin-navegador"));
                        AnsiConsole.MarkupLine($"[green]Dashboard en[/] [link]{servidor.Url}[/] [grey](Ctrl+C para salir)[/]");
                        // Ctrl+C (SIGINT) o `kill` (SIGTERM): se cierra el servidor de forma ordenada.
                        using var salir = new ManualResetEventSlim();
                        void Detener(System.Runtime.InteropServices.PosixSignalContext ctx)
                        {
                            ctx.Cancel = true;
                            salir.Set();
                        }

                        using var sigint = System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGINT, Detener);
                        using var sigterm = System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM, Detener);
                        salir.Wait();
                        AnsiConsole.MarkupLine("[grey]Servidor detenido.[/]");
                    }

                    return 0;

                case "--pruebas":
                    return PruebasCorreccion.Ejecutar() ? 0 : 1;

                case "--demo":
                    AplicacionTui.Demo();
                    return 0;

                case "--fichas":
                    VistaResultados.MostrarFichas();
                    return 0;

                case "--ayuda":
                case "--help":
                case "-h":
                    Console.WriteLine("""
                        Uso: dotnet run [-c Release] -- [modo] [opciones]
                          (sin modo)        TUI interactiva
                          --benchmark       banco completo no interactivo; exporta resultados/resultados_benchmark.{csv,json}
                              --rapido               N = 1 000 y 5 000
                              --tamanos a,b,c        tamaños de los algoritmos internos
                              --externos a,b,c       tamaños de los algoritmos externos (por defecto, los mismos)
                              --bufer bytes          búfer de E/S por archivo (por defecto 4096)
                          --web [--puerto 5055] [--sin-navegador]   dashboard web local
                          --pruebas         pruebas de corrección
                          --demo            ordena 20 números con cada algoritmo interno
                          --fichas          tabla de complejidades
                        """);
                    return 0;

                default:
                    AnsiConsole.MarkupLine($"[red]Opción desconocida:[/] {Markup.Escape(args[0])}. Usa --ayuda.");
                    return 1;
            }
        }
        catch (FormatException ex)
        {
            AnsiConsole.MarkupLine($"[red]Argumento inválido:[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    }

    private static string? Opcion(string[] args, string nombre)
    {
        int i = Array.IndexOf(args, nombre);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    private static int[]? Lista(string? texto) =>
        texto is null ? null : [.. texto.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => int.Parse(t.Trim(), CultureInfo.InvariantCulture))];
}
