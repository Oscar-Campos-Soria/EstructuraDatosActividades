using System.Globalization;
using Spectre.Console;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Web;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.UI;

/// <summary><see cref="IProgress{T}"/> síncrono.</summary>
/// <typeparam name="T">Tipo del avance.</typeparam>
public sealed class ProgresoSincrono<T>(Action<T> accion) : IProgress<T>
{
    /// <inheritdoc />
    public void Report(T value) => accion(value);
}

/// <summary>Interfaz de terminal con Spectre.Console.</summary>
public static class AplicacionTui
{
    /// <summary>Claves de la demostración: varias colisionan en m = 11 (5, 16, 27, 38 → 5; 3, 14 → 3).</summary>
    public static readonly int[] ClavesDemo = [5, 16, 27, 38, 3, 14, 9, 21, 60];

    private const string OpCompleto = "▶  Experimento completo  (N = 1 000 · 10 000 · 50 000 · 100 000 · K = 1 000 · α = 0.25 … 0.90)";
    private const string OpRapido = "⚡ Experimento rápido     (N = 1 000 y 10 000 · K = 200)";
    private const string OpPaso = "⌕  Búsqueda individual paso a paso";
    private const string OpDemo = "▦  Demostración de tabla hash: cubetas, colisiones y lápidas (m = 11)";
    private const string OpAlfa = "α  Impacto del factor de carga (solo tablas hash)";
    private const string OpResultados = "▤  Ver últimos resultados guardados";
    private const string OpFichas = "≡  Fichas teóricas";
    private const string OpPruebas = "✓  Verificación integrada";
    private const string OpWeb = "◎  Dashboard web  (http://localhost:5066)";
    private const string OpSalir = "✕  Salir";

    /// <summary>Encabezado.</summary>
    public static void Banner()
    {
        AnsiConsole.Write(new FigletText("Search Lab").Color(Color.MediumPurple1));
        AnsiConsole.Write(new Rule("[bold]Tarea 6.2 · Evaluación empírica de métodos de búsqueda[/]").RuleStyle("grey").LeftJustified());
        AnsiConsole.MarkupLine("[grey]Secuencial · Centinela · Binaria · Hash (encadenamiento, doble dispersión, sondeo lineal) — .NET 10 en Fedora[/]");
        AnsiConsole.WriteLine();
    }

    /// <summary>Menú principal navegable con flechas.</summary>
    public static void Ejecutar()
    {
        Banner();
        while (true)
        {
            string op = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[bold]¿Qué deseas hacer?[/] [grey](↑/↓ y Enter)[/]")
                .HighlightStyle(new Style(Color.Black, Color.MediumPurple1))
                .PageSize(12)
                .AddChoices(OpCompleto, OpRapido, OpPaso, OpDemo, OpAlfa, OpResultados, OpFichas, OpPruebas, OpWeb, OpSalir));
            switch (op)
            {
                case OpCompleto:
                    CorrerYMostrar(new ConfiguracionExperimento());
                    break;
                case OpRapido:
                    CorrerYMostrar(new ConfiguracionExperimento { Tamanos = [1_000, 10_000], K = 200, NAlfa = 10_000 });
                    break;
                case OpPaso:
                    PasoAPasoInteractivo();
                    break;
                case OpDemo:
                    DemostracionHash();
                    break;
                case OpAlfa:
                    CorrerYMostrar(new ConfiguracionExperimento { Tamanos = [], Algoritmos = ["hash-encadenamiento", "hash-doble", "hash-lineal"] });
                    break;
                case OpResultados:
                    InformeExperimento? inf = Exportador.Cargar();
                    if (inf is null)
                    {
                        AnsiConsole.MarkupLine("[yellow]Aún no hay resultados guardados.[/]");
                        break;
                    }

                    VistaResultados.MostrarEntorno(inf.Entorno);
                    VistaResultados.MostrarTamano(inf.Resultados);
                    VistaResultados.MostrarFactorCarga(inf.Resultados);
                    VistaResultados.MostrarGraficas(inf.Resultados);
                    break;
                case OpFichas:
                    VistaResultados.MostrarFichas();
                    break;
                case OpPruebas:
                    VerificacionRapida.Ejecutar();
                    break;
                case OpWeb:
                    using (var s = new ServidorDashboard(5066))
                    {
                        s.Iniciar(abrirNavegador: true);
                        AnsiConsole.MarkupLine("[green]Dashboard activo en[/] [link]http://localhost:5066[/]. [grey]Enter para detenerlo.[/]");
                        Console.ReadLine();
                    }

                    break;
                default:
                    return;
            }

            AnsiConsole.WriteLine();
        }
    }

    /// <summary>Ejecuta el experimento con barra de progreso (o líneas de texto sin terminal) y exporta CSV/JSON.</summary>
    public static List<ResultadoExperimento> Correr(ConfiguracionExperimento config)
    {
        var exp = new ExperimentoBusqueda(config);
        EntornoEjecucion entorno = exp.Entorno();
        VistaResultados.MostrarEntorno(entorno);
        List<ResultadoExperimento> r;
        if (AnsiConsole.Profile.Capabilities.Interactive && !Console.IsOutputRedirected)
        {
            r = AnsiConsole.Progress().AutoClear(false)
                .Columns(new TaskDescriptionColumn { Alignment = Justify.Left }, new ProgressBarColumn(), new PercentageColumn(), new ElapsedTimeColumn(), new SpinnerColumn())
                .Start(ctx =>
                {
                    var tarea = ctx.AddTask("[bold]Experimento[/]", maxValue: exp.ContarMediciones());
                    var actual = ctx.AddTask("[grey]preparando…[/]", maxValue: 1).IsIndeterminate();
                    return exp.Ejecutar(new ProgresoSincrono<AvanceExperimento>(a =>
                    {
                        tarea.Value = a.Hechas;
                        actual.Description = $"[grey]{Markup.Escape(a.Descripcion)}[/]";
                        if (a.Hechas == a.Total)
                        {
                            actual.IsIndeterminate(false);
                            actual.Value = 1;
                        }
                    }));
                });
        }
        else
        {
            int total = exp.ContarMediciones(), k = 0;
            r = exp.Ejecutar(alTerminar: x => AnsiConsole.MarkupLine(
                $"[grey][[{++k,3}/{total}]][/] {x.Experimento,-11} {Markup.Escape(x.Algoritmo),-25} N = {VistaResultados.Num(x.N),7} " +
                (x.AlfaObjetivo > 0 ? $"α = {x.AlfaObjetivo:0.00} " : string.Empty) + $"{x.Escenario,-12} " +
                (x.Escenario == "Construccion"
                    ? $"{VistaResultados.Num(x.RelojMs, "N3")} ms"
                    : $"comp. {VistaResultados.Num(x.ComparacionesProm, "N2"),10}  sondas {VistaResultados.Num(x.IteracionesProm, "N2"),10}  {VistaResultados.Ns(x.NsReloj),10}/búsq.") +
                $"  {(x.Verificado ? "[green]✔[/]" : "[red]✘[/]")}"));
        }

        (string csv, string json) = Exportador.Guardar(new InformeExperimento(entorno, r));
        AnsiConsole.MarkupLine($"[green]✔[/] Resultados exportados: [link]{Markup.Escape(csv)}[/] y [link]{Markup.Escape(json)}[/]");
        return r;
    }

    private static void CorrerYMostrar(ConfiguracionExperimento config)
    {
        List<ResultadoExperimento> r = Correr(config);
        VistaResultados.MostrarTamano(r);
        VistaResultados.MostrarFactorCarga(r);
        VistaResultados.MostrarGraficas(r);
        int malas = r.Count(x => !x.Verificado);
        AnsiConsole.MarkupLine(malas == 0 ? $"[green bold]✔ Las {r.Count} mediciones dieron respuestas correctas.[/]" : $"[red bold]✘ {malas} mediciones con respuestas incorrectas.[/]");
    }

    private static void PasoAPasoInteractivo()
    {
        int n = AnsiConsole.Prompt(new SelectionPrompt<int>().Title("Tamaño del conjunto").AddChoices(16, 1_000, 100_000)
            .UseConverter(x => VistaResultados.Num(x)));
        string tipo = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("Consulta").AddChoices("exitosa (aleatoria)", "fallida (aleatoria)", "clave manual"));
        ConjuntoPrueba c = GeneradorClaves.Generar(n, 50, 2026);
        int clave = tipo.StartsWith("exitosa", StringComparison.Ordinal) ? c.Exitosas[0]
                  : tipo.StartsWith("fallida", StringComparison.Ordinal) ? c.Fallidas[0]
                  : AnsiConsole.Ask<int>("Clave a buscar:");
        PasoAPaso(c, clave);
    }

    /// <summary>Busca <paramref name="clave"/> con los 6 métodos y muestra contadores y pasos.</summary>
    public static void PasoAPaso(ConjuntoPrueba c, int clave)
    {
        ArgumentNullException.ThrowIfNull(c);
        int n = c.Datos.Length;
        AnsiConsole.Write(new Rule($"[bold]Buscar {clave:N0} en N = {n:N0}[/] {(c.Datos.Contains(clave) ? "[green](existe)[/]" : "[red](no existe)[/]")}").LeftJustified());
        if (n <= 16)
        {
            AnsiConsole.MarkupLine($"[grey]Datos (orden de llegada): {string.Join(' ', c.Datos)}[/]");
        }

        var resumen = new Table().RoundedBorder().AddColumn("Método").AddColumn("Resultado").AddColumn(new TableColumn("Comparaciones").RightAligned())
            .AddColumn(new TableColumn("Iteraciones/sondas").RightAligned()).AddColumn(new TableColumn("Control i<n").RightAligned()).AddColumn(new TableColumn("Tiempo").RightAligned());
        var arbol = new Tree("[bold]Pasos[/]");
        foreach (FichaBusqueda f in Catalogo.Fichas)
        {
            IBuscador b = Catalogo.Construir(f.Id, c.Datos, 0, out _);
            _ = b.Buscar(clave);                         // calentamiento: la 1.ª llamada incluye caché fría
            ResultadoBusqueda r = b.Buscar(clave);
            resumen.AddRow($"[bold]{Markup.Escape(f.Nombre)}[/]", r.Encontrado ? $"[green]encontrado en {r.IndiceOCuba}[/]" : "[red]no existe[/]",
                           r.Comparaciones.ToString("N0", CultureInfo.CurrentCulture), r.Iteraciones.ToString("N0", CultureInfo.CurrentCulture),
                           r.ComparacionesLimite.ToString("N0", CultureInfo.CurrentCulture), VistaResultados.Ns(r.Nanosegundos));
            List<PasoBusqueda> pasos = b.Pasos(clave);
            TreeNode nodo = arbol.AddNode($"[bold]{Markup.Escape(f.Nombre)}[/] [grey]({pasos.Count} pasos{(pasos.Count >= 60 ? "+, se muestran 8" : string.Empty)})[/]");
            foreach (PasoBusqueda p in pasos.Take(8))
            {
                nodo.AddNode(Markup.Escape($"[{p.Posicion}] {p.Valor}  {p.Decision}"));
            }

            if (pasos.Count > 8)
            {
                nodo.AddNode($"[grey]… {pasos.Count - 8}{(pasos.Count >= 60 ? "+" : string.Empty)} pasos más[/]");
            }
        }

        AnsiConsole.Write(resumen);
        AnsiConsole.Write(arbol);
    }

    /// <summary>Demostración visual con m = 11: encadenamiento, doble dispersión y sondeo lineal, más lápidas.</summary>
    public static void DemostracionHash()
    {
        var enc = new TablaHashEncadenamiento<int, int>(11, double.PositiveInfinity);
        var dob = new TablaHashDireccionamientoAbierto<int, int>(11, 0.95, EstrategiaSondeo.DobleDispersion);
        var lin = new TablaHashDireccionamientoAbierto<int, int>(11, 0.95, EstrategiaSondeo.Lineal);
        var ins = new Table().RoundedBorder().Title("[bold]Inserción de las claves (m = 11, h₁ = k mod 11)[/]")
            .AddColumn("Clave").AddColumn("h₁").AddColumn("Encadenamiento").AddColumn("Doble dispersión (h₂ = 1 + k mod 10)").AddColumn("Sondeo lineal");
        foreach (int k in ClavesDemo)
        {
            ResultadoInsercion a = enc.Insertar(k, k), b = dob.Insertar(k, k), c = lin.Insertar(k, k);
            ins.AddRow(k.ToString(CultureInfo.InvariantCulture), (k % 11).ToString(CultureInfo.InvariantCulture),
                       a.Colisiones > 0 ? "[yellow]colisión → al inicio de la cadena[/]" : "cubeta libre",
                       $"{(b.Colisiones > 0 ? "[yellow]" : string.Empty)}{b.Colisiones} colisión(es), {b.Sondas} sonda(s) → celda {dob.Buscar(k, out _).IndiceOCuba}{(b.Colisiones > 0 ? "[/]" : string.Empty)}",
                       $"{(c.Colisiones > 0 ? "[yellow]" : string.Empty)}{c.Colisiones} colisión(es), {c.Sondas} sonda(s) → celda {lin.Buscar(k, out _).IndiceOCuba}{(c.Colisiones > 0 ? "[/]" : string.Empty)}");
        }

        AnsiConsole.Write(ins);
        MostrarTablas(enc, dob, lin, "Estado tras insertar 9 claves (α = 9/11 ≈ 0.82)");

        AnsiConsole.MarkupLine("[bold]Eliminar 16[/] → en encadenamiento se quita el nodo; en direccionamiento abierto la celda queda como [red]lápida †[/].");
        enc.Eliminar(16);
        dob.Eliminar(16);
        lin.Eliminar(16);
        MostrarTablas(enc, dob, lin, "Tras eliminar 16");
        foreach ((string nombre, ITablaHash<int, int> t) in new (string, ITablaHash<int, int>)[] { ("Encadenamiento", enc), ("Doble dispersión", dob), ("Sondeo lineal", lin) })
        {
            ResultadoBusqueda r = t.Buscar(38, out _);
            AnsiConsole.MarkupLine($"[bold]Buscar 38 · {nombre}[/]: {r.Comparaciones} comparación(es), {r.Iteraciones} sonda(s)");
            foreach (PasoBusqueda p in t.Pasos(38))
            {
                AnsiConsole.MarkupLine($"   [grey]→[/] {Markup.Escape(p.Decision)}");
            }
        }
    }

    private static void MostrarTablas(TablaHashEncadenamiento<int, int> enc, TablaHashDireccionamientoAbierto<int, int> dob,
                                      TablaHashDireccionamientoAbierto<int, int> lin, string titulo)
    {
        var cadenas = new Tree($"[bold]Encadenamiento separado[/] [grey](α = {enc.FactorCarga:0.00})[/]");
        foreach (CeldaVisible c in enc.Instantanea())
        {
            cadenas.AddNode(c.Claves.Count == 0 ? $"[grey][[{c.Indice,2}]] → null[/]" : $"[[{c.Indice,2}]] → {string.Join(" → ", c.Claves)} → null");
        }

        var celdas = new Table().RoundedBorder().Title($"[bold]{titulo}[/]").AddColumn("Celda");
        for (int i = 0; i < dob.Capacidad; i++)
        {
            celdas.AddColumn(new TableColumn(i.ToString(CultureInfo.InvariantCulture)).Centered());
        }

        celdas.AddRow([.. new[] { "Doble disp." }.Concat(dob.Instantanea().Select(Celda))]);
        celdas.AddRow([.. new[] { "Lineal" }.Concat(lin.Instantanea().Select(Celda))]);
        AnsiConsole.Write(new Columns(new Panel(cadenas).RoundedBorder(), celdas));
    }

    private static string Celda(CeldaVisible c) => c.Estado switch
    {
        "Ocupada" => $"[bold]{c.Claves[0]}[/]",
        "Borrada" => "[red]†[/]",
        _ => "[grey]·[/]",
    };
}
