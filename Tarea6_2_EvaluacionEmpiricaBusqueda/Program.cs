using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Spectre.Console;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;
using Tarea6_2_EvaluacionEmpiricaBusqueda.UI;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Web;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda;

/// <summary>
/// Punto de entrada. Modos:
/// <code>
/// dotnet run                                       TUI interactiva (menú con flechas)
/// dotnet run -c Release -- --experimento           experimento completo no interactivo (+ CSV/JSON)
///            [--rapido] [--tamanos 1000,10000] [--k 1000] [--sin-alfa]
/// dotnet run -c Release -- --web [--puerto 5066] [--sin-navegador]   dashboard web
/// dotnet run -- --pruebas                          verificación integrada (las pruebas xUnit: dotnet test Pruebas)
/// dotnet run -- --paso-a-paso N [clave|exitosa|fallida]   búsqueda individual con pasos
/// dotnet run -- --demo-hash | --fichas | --ayuda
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
            AnsiConsole.Profile.Width = 160;   // salida capturada: tablas sin recortes
        }

        string modo = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
        try
        {
            switch (modo)
            {
                case "":
                    AplicacionTui.Ejecutar();
                    return 0;

                case "--experimento":
                    AplicacionTui.Banner();
                    bool rapido = args.Contains("--rapido");
                    var config = new ConfiguracionExperimento
                    {
                        Tamanos = Lista(Opcion(args, "--tamanos")) ?? (rapido ? [1_000, 10_000] : [1_000, 10_000, 50_000, 100_000]),
                        K = int.Parse(Opcion(args, "--k") ?? (rapido ? "200" : "1000"), CultureInfo.InvariantCulture),
                        NAlfa = rapido ? 10_000 : 50_000,
                        IncluirFactorCarga = !args.Contains("--sin-alfa"),
                    };
                    List<ResultadoExperimento> r = AplicacionTui.Correr(config);
                    VistaResultados.MostrarTamano(r);
                    VistaResultados.MostrarFactorCarga(r);
                    VistaResultados.MostrarGraficas(r);
                    return r.All(x => x.Verificado) ? 0 : 1;

                case "--web":
                    int puerto = int.Parse(Opcion(args, "--puerto") ?? "5066", CultureInfo.InvariantCulture);
                    using (var servidor = new ServidorDashboard(puerto))
                    {
                        servidor.Iniciar(abrirNavegador: !args.Contains("--sin-navegador"));
                        AnsiConsole.MarkupLine($"[green]Dashboard en[/] [link]{servidor.Url}[/] [grey](Ctrl+C para salir)[/]");
                        using var salir = new ManualResetEventSlim();
                        void Detener(PosixSignalContext ctx)
                        {
                            ctx.Cancel = true;
                            salir.Set();
                        }

                        using var sigint = PosixSignalRegistration.Create(PosixSignal.SIGINT, Detener);
                        using var sigterm = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Detener);
                        salir.Wait();
                        AnsiConsole.MarkupLine("[grey]Servidor detenido.[/]");
                    }

                    return 0;

                case "--pruebas":
                    return VerificacionRapida.Ejecutar() ? 0 : 1;

                case "--paso-a-paso":
                    int n = int.Parse(args.Length > 1 ? args[1] : "16", CultureInfo.InvariantCulture);
                    ConjuntoPrueba c = GeneradorClaves.Generar(n, 50, 2026);
                    string q = args.Length > 2 ? args[2] : "exitosa";
                    int clave = q == "exitosa" ? c.Exitosas[0] : q == "fallida" ? c.Fallidas[0] : int.Parse(q, CultureInfo.InvariantCulture);
                    AplicacionTui.PasoAPaso(c, clave);
                    return 0;

                case "--demo-hash":
                    AplicacionTui.DemostracionHash();
                    return 0;

                case "--fichas":
                    VistaResultados.MostrarFichas();
                    return 0;

                case "--ayuda":
                case "--help":
                case "-h":
                    Console.WriteLine("""
                        Uso: dotnet run [-c Release] -- [modo] [opciones]
                          (sin modo)                  TUI interactiva
                          --experimento               experimento completo; exporta resultados/resultados_busqueda.{csv,json}
                              --rapido                N = 1 000 y 10 000, K = 200
                              --tamanos a,b,c         tamaños N
                              --k K                   consultas por lote
                              --sin-alfa              omite el experimento de factor de carga
                          --web [--puerto 5066] [--sin-navegador]   dashboard web local
                          --pruebas                   verificación integrada (pruebas unitarias: dotnet test Pruebas)
                          --paso-a-paso N [clave|exitosa|fallida]   búsqueda con pasos
                          --demo-hash                 tabla hash pequeña: colisiones, sondas y lápidas
                          --fichas                    complejidades teóricas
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
