using Spectre.Console;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;
using Tarea5_2_BancoPruebasOrdenamiento.Benchmark;
using Tarea5_2_BancoPruebasOrdenamiento.Web;

namespace Tarea5_2_BancoPruebasOrdenamiento.UI;

/// <summary><see cref="IProgress{T}"/> síncrono: notifica en el mismo hilo (Progress&lt;T&gt; usa el pool).</summary>
/// <typeparam name="T">Tipo del avance.</typeparam>
public sealed class ProgresoSincrono<T>(Action<T> accion) : IProgress<T>
{
    /// <inheritdoc />
    public void Report(T value) => accion(value);
}

/// <summary>Interfaz de terminal (TUI) con Spectre.Console.</summary>
public static class AplicacionTui
{
    private const string OpCompleto = "▶  Ejecutar banco completo  (10 000 · 50 000 · 100 000 × 3 condiciones × 7 algoritmos)";
    private const string OpRapido = "⚡ Ejecutar banco rápido    (1 000 · 5 000)";
    private const string OpPersonalizado = "⚙  Ejecución personalizada  (elegir algoritmos, tamaños y condiciones)";
    private const string OpResultados = "▤  Ver últimos resultados guardados";
    private const string OpDemo = "◆  Demostración con 20 números";
    private const string OpFichas = "≡  Fichas técnicas de complejidad";
    private const string OpPruebas = "✓  Pruebas de corrección";
    private const string OpWeb = "◎  Abrir dashboard web  (http://localhost:5055)";
    private const string OpSalir = "✕  Salir";

    /// <summary>Encabezado de la aplicación.</summary>
    public static void Banner()
    {
        AnsiConsole.Write(new FigletText("Sort Bench").Color(Color.SteelBlue1));
        AnsiConsole.Write(new Rule("[bold]Tarea 5.2 · Banco de pruebas de métodos de ordenamiento internos y externos[/]").RuleStyle("grey").LeftJustified());
        AnsiConsole.MarkupLine("[grey]Burbuja · Quicksort · ShellSort · Radix · Intercalación · Mezcla Directa · Mezcla Natural — .NET 10 en Fedora[/]");
        AnsiConsole.WriteLine();
    }

    /// <summary>Bucle del menú principal (navegable con flechas).</summary>
    public static void Ejecutar()
    {
        Banner();
        while (true)
        {
            string op = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold]¿Qué deseas hacer?[/] [grey](↑/↓ y Enter)[/]")
                .HighlightStyle(new Style(Color.Black, Color.SteelBlue1))
                .PageSize(12)
                .AddChoices(OpCompleto, OpRapido, OpPersonalizado, OpResultados, OpDemo, OpFichas, OpPruebas, OpWeb, OpSalir));

            switch (op)
            {
                case OpCompleto:
                    CorrerYMostrar(new ConfiguracionBanco());
                    break;
                case OpRapido:
                    CorrerYMostrar(new ConfiguracionBanco { TamanosInternos = [1_000, 5_000], TamanosExternos = [1_000, 5_000] });
                    break;
                case OpPersonalizado:
                    CorrerYMostrar(PedirConfiguracion());
                    break;
                case OpResultados:
                    InformeBanco? informe = Exportador.Cargar();
                    if (informe is null)
                    {
                        AnsiConsole.MarkupLine("[yellow]No hay resultados guardados todavía. Ejecuta el banco primero.[/]");
                        break;
                    }

                    VistaResultados.MostrarEntorno(informe.Entorno);
                    VistaResultados.MostrarTablas(informe.Resultados);
                    VistaResultados.MostrarGraficas(informe.Resultados);
                    break;
                case OpDemo:
                    Demo();
                    break;
                case OpFichas:
                    VistaResultados.MostrarFichas();
                    break;
                case OpPruebas:
                    PruebasCorreccion.Ejecutar();
                    break;
                case OpWeb:
                    using (var servidor = new ServidorDashboard(5055))
                    {
                        servidor.Iniciar(abrirNavegador: true);
                        AnsiConsole.MarkupLine("[green]Dashboard activo en[/] [link]http://localhost:5055[/]. [grey]Pulsa Enter para detenerlo y volver al menú.[/]");
                        Console.ReadLine();
                    }

                    break;
                default:
                    return;
            }

            AnsiConsole.WriteLine();
        }
    }

    /// <summary>Ejecuta el banco con barras de progreso (o líneas de texto si la salida no es interactiva) y exporta.</summary>
    public static List<ResultadoEjecucion> Correr(ConfiguracionBanco config)
    {
        var banco = new BancoPruebas(config);
        EntornoEjecucion entorno = banco.Entorno();
        VistaResultados.MostrarEntorno(entorno);
        List<ResultadoEjecucion> resultados;

        if (AnsiConsole.Profile.Capabilities.Interactive && !Console.IsOutputRedirected)
        {
            resultados = AnsiConsole.Progress()
                .AutoClear(false)
                .Columns(new TaskDescriptionColumn { Alignment = Justify.Left }, new ProgressBarColumn(), new PercentageColumn(),
                         new ElapsedTimeColumn(), new SpinnerColumn())
                .Start(ctx =>
                {
                    var tarea = ctx.AddTask("[bold]Banco de pruebas[/]", maxValue: banco.ContarEjecuciones());
                    var actual = ctx.AddTask("[grey]preparando…[/]", maxValue: 1).IsIndeterminate();
                    return banco.Ejecutar(new ProgresoSincrono<AvanceBanco>(a =>
                    {
                        tarea.Value = a.Hechas;
                        actual.Description = $"[grey]{Markup.Escape(a.Descripcion)}[/]";
                        if (a.Hechas == a.Total)
                        {
                            actual.IsIndeterminate(false);
                            actual.Value = actual.MaxValue;
                        }
                    }));
                });
        }
        else
        {
            int total = banco.ContarEjecuciones();
            int k = 0;
            resultados = banco.Ejecutar(alTerminar: r => AnsiConsole.MarkupLine(
                $"[grey][[{++k,3}/{total}]][/] {Markup.Escape(r.Algoritmo),-22} {r.Condicion,-10} N = {VistaResultados.Num(r.N),8}  " +
                $"reloj {VistaResultados.Ms(r.TiempoRelojMs),11}  cpu {VistaResultados.Ms(r.TiempoCpuMs),11}  {(r.Verificado ? "[green]✔ ordenado[/]" : "[red]✘ ERROR[/]")}"));
        }

        (string csv, string json) = Exportador.Guardar(new InformeBanco(entorno, resultados));
        AnsiConsole.MarkupLine($"[green]✔[/] Resultados exportados: [link]{Markup.Escape(csv)}[/] y [link]{Markup.Escape(json)}[/]");
        return resultados;
    }

    private static void CorrerYMostrar(ConfiguracionBanco config)
    {
        List<ResultadoEjecucion> r = Correr(config);
        VistaResultados.MostrarTablas(r);
        VistaResultados.MostrarGraficas(r);
        int malos = r.Count(x => !x.Verificado);
        AnsiConsole.MarkupLine(malos == 0
            ? $"[green bold]✔ Las {r.Count} ejecuciones produjeron salidas correctamente ordenadas.[/]"
            : $"[red bold]✘ {malos} ejecuciones NO quedaron ordenadas.[/]");
    }

    private static ConfiguracionBanco PedirConfiguracion()
    {
        List<string> algs = AnsiConsole.Prompt(new MultiSelectionPrompt<string>()
            .Title("Algoritmos [grey](Espacio para marcar)[/]").PageSize(10)
            .UseConverter(id => $"{Catalogo.Ficha(id).Nombre} [grey]({Catalogo.Ficha(id).Tipo})[/]")
            .AddChoices(Catalogo.Todos.Select(e => e.Id))
            .Select("quicksort").Select("shellsort").Select("radix").Select("mezcla-natural"));
        List<int> tamanos = AnsiConsole.Prompt(new MultiSelectionPrompt<int>()
            .Title("Tamaños N").AddChoices(1_000, 5_000, 10_000, 50_000, 100_000, 250_000, 1_000_000)
            .UseConverter(n => n.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("es-MX")))
            .Select(10_000).Select(50_000));
        List<Condicion> conds = AnsiConsole.Prompt(new MultiSelectionPrompt<Condicion>()
            .Title("Condiciones iniciales").AddChoices(Enum.GetValues<Condicion>())
            .Select(Condicion.Aleatorio).Select(Condicion.Ordenado).Select(Condicion.Inverso));
        if (algs.Contains("burbuja") && tamanos.Any(t => t > 100_000))
        {
            AnsiConsole.MarkupLine("[yellow]Aviso: Burbuja es O(n²); con N > 100 000 puede tardar varios minutos.[/]");
        }

        return new ConfiguracionBanco { Algoritmos = algs, TamanosInternos = tamanos, TamanosExternos = tamanos, Condiciones = conds };
    }

    /// <summary>Ordena 20 números aleatorios con cada algoritmo interno y muestra contadores.</summary>
    public static void Demo()
    {
        int[] datos = GeneradorDatos.Generar(Condicion.Aleatorio, 20, 5).Select(x => x / 10_000).ToArray();
        AnsiConsole.MarkupLine($"[bold]Entrada:[/] {string.Join(' ', datos)}");
        var t = new Table().RoundedBorder().AddColumn("Algoritmo").AddColumn("Salida")
            .AddColumn(new TableColumn("Comp.").RightAligned()).AddColumn(new TableColumn("Escr.").RightAligned())
            .AddColumn(new TableColumn("Pasadas").RightAligned());
        foreach ((string _, IOrdenamientoInterno alg) in Catalogo.Internos)
        {
            int[] copia = (int[])datos.Clone();
            var c = new Contadores();
            alg.Ordenar(copia, c);
            t.AddRow(Markup.Escape(alg.Ficha.Nombre), string.Join(' ', copia), c.Comparaciones.ToString(System.Globalization.CultureInfo.InvariantCulture),
                     c.Escrituras.ToString(System.Globalization.CultureInfo.InvariantCulture), c.Pasadas.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        AnsiConsole.Write(t);
        AnsiConsole.MarkupLine($"[grey]Brechas de ShellSort (Ciura) para n = 100 000: {string.Join(", ", Algoritmos.Internos.ShellSort.Brechas(Algoritmos.Internos.SecuenciaShell.Ciura, 100_000))}[/]");
        AnsiConsole.MarkupLine($"[grey]Brechas de Knuth para n = 100 000: {string.Join(", ", Algoritmos.Internos.ShellSort.Brechas(Algoritmos.Internos.SecuenciaShell.Knuth, 100_000))}[/]");
    }
}
