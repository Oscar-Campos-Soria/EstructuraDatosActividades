using System.Globalization;
using Spectre.Console;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.UI;

/// <summary>Tablas y gráficas de resultados con Spectre.Console.</summary>
public static class VistaResultados
{
    private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-MX");

    /// <summary>Número con separador de miles.</summary>
    public static string Num(double n, string formato = "N0") => n.ToString(formato, Es);

    /// <summary>Nanosegundos con unidad legible.</summary>
    public static string Ns(double ns) => ns >= 1e6 ? (ns / 1e6).ToString("0.00", Es) + " ms" : ns >= 1e3 ? (ns / 1e3).ToString("0.00", Es) + " µs" : ns.ToString("0.0", Es) + " ns";

    /// <summary>Panel con el entorno de ejecución.</summary>
    public static void MostrarEntorno(EntornoEjecucion e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var g = new Grid().AddColumn().AddColumn();
        g.AddRow("[grey]Fecha[/]", Markup.Escape(e.Fecha));
        g.AddRow("[grey]Sistema[/]", Markup.Escape(e.SistemaOperativo));
        g.AddRow("[grey]CPU[/]", Markup.Escape($"{e.Procesador} · {e.NucleosLogicos} hilos"));
        g.AddRow("[grey]Runtime[/]", Markup.Escape($"{e.Runtime} · {e.Compilacion}"));
        g.AddRow("[grey]Semilla / K[/]", $"{e.Semilla} / {e.K:N0} consultas por lote");
        AnsiConsole.Write(new Panel(g).Header("[bold]Entorno[/]").RoundedBorder().BorderColor(Color.Grey));
    }

    /// <summary>
    /// Tablas del experimento de tamaño: una por escenario, con comparaciones promedio y tiempo por búsqueda
    /// para cada N. En cada columna de tiempo, el más rápido va en verde y el más lento en rojo.
    /// </summary>
    public static void MostrarTamano(IReadOnlyList<ResultadoExperimento> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        var filas = resultados.Where(r => r.Experimento == "Tamano").ToList();
        int[] ns = [.. filas.Select(r => r.N).Distinct().Order()];
        foreach (string esc in new[] { "Exitosa", "Fallida" })
        {
            var t = new Table().RoundedBorder().BorderColor(Color.SteelBlue)
                .Title($"[bold]Búsquedas {esc.ToLowerInvariant()}s · comparaciones promedio / tiempo por búsqueda[/]");
            t.AddColumn("[bold]Algoritmo[/]");
            foreach (int n in ns)
            {
                t.AddColumn(new TableColumn($"[bold]N = {Num(n)}[/]").RightAligned());
            }

            t.AddColumn(new TableColumn("[bold]✓[/]").Centered());
            foreach (var porAlg in filas.Where(r => r.Escenario == esc).GroupBy(r => r.Algoritmo))
            {
                var celdas = new List<string> { $"[bold]{Markup.Escape(porAlg.Key)}[/]" };
                foreach (int n in ns)
                {
                    ResultadoExperimento? r = porAlg.FirstOrDefault(x => x.N == n);
                    if (r is null)
                    {
                        celdas.Add("—");
                        continue;
                    }

                    var col = filas.Where(x => x.Escenario == esc && x.N == n).ToList();
                    string color = r.NsReloj <= col.Min(x => x.NsReloj) ? "green bold" : r.NsReloj >= col.Max(x => x.NsReloj) ? "red bold" : "white";
                    celdas.Add($"{Num(r.ComparacionesProm, "N2")} [grey]/[/] [{color}]{Ns(r.NsReloj)}[/]");
                }

                celdas.Add(porAlg.All(x => x.Verificado) ? "[green]✔[/]" : "[red]✘[/]");
                t.AddRow(celdas.ToArray());
            }

            AnsiConsole.Write(t);
        }

        var c = new Table().RoundedBorder().BorderColor(Color.Grey).Title("[grey]Costo de construcción de la estructura (previo a buscar)[/]");
        c.AddColumn("Algoritmo");
        foreach (int n in ns)
        {
            c.AddColumn(new TableColumn($"N = {Num(n)}").RightAligned());
        }

        foreach (var porAlg in filas.Where(r => r.Escenario == "Construccion").GroupBy(r => r.Algoritmo))
        {
            var celdas = new List<string> { Markup.Escape(porAlg.Key) };
            foreach (int n in ns)
            {
                ResultadoExperimento? r = porAlg.FirstOrDefault(x => x.N == n);
                celdas.Add(r is null ? "—" : r.Capacidad > 0
                    ? $"{Num(r.RelojMs, "N3")} ms · α={r.AlfaReal:0.00} · col={Num(r.Colisiones)}"
                    : $"{Num(r.RelojMs, "N3")} ms");
            }

            c.AddRow(celdas.ToArray());
        }

        AnsiConsole.Write(c);
    }

    /// <summary>Tabla del experimento de factor de carga (teoría frente a medición).</summary>
    public static void MostrarFactorCarga(IReadOnlyList<ResultadoExperimento> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        var filas = resultados.Where(r => r.Experimento == "FactorCarga" && r.Escenario != "Construccion").ToList();
        if (filas.Count == 0)
        {
            return;
        }

        var t = new Table().RoundedBorder().BorderColor(Color.SteelBlue)
            .Title($"[bold]Impacto del factor de carga α (N = {Num(filas[0].N)}) · medido frente a teoría[/]");
        t.AddColumn("α").AddColumn("Tabla").AddColumn("Escenario").AddColumn(new TableColumn("Comparaciones").RightAligned())
         .AddColumn(new TableColumn("Sondas").RightAligned()).AddColumn(new TableColumn("Teoría").RightAligned())
         .AddColumn(new TableColumn("Máx.").RightAligned()).AddColumn(new TableColumn("Tiempo").RightAligned())
         .AddColumn(new TableColumn("Colisiones al insertar").RightAligned());
        foreach (ResultadoExperimento r in filas.OrderBy(r => r.AlfaObjetivo).ThenBy(r => r.Algoritmo).ThenBy(r => r.Escenario))
        {
            double medido = r.MetricaTeoria == "sondas" ? r.IteracionesProm : r.ComparacionesProm;
            double error = r.Teoria > 0 ? (medido - r.Teoria) / r.Teoria : 0;
            string colorErr = Math.Abs(error) <= 0.10 ? "green" : Math.Abs(error) <= 0.25 ? "yellow" : "red";
            t.AddRow($"{r.AlfaReal:0.000}", Markup.Escape(r.Algoritmo), r.Escenario, Num(r.ComparacionesProm, "N3"), Num(r.IteracionesProm, "N3"),
                     $"[{colorErr}]{Num(r.Teoria, "N3")} {r.MetricaTeoria[..4]}.[/]", Num(r.IteracionesMax), Ns(r.NsReloj), Num(r.Colisiones));
        }

        AnsiConsole.Write(t);
        AnsiConsole.MarkupLine("[grey]Color de la teoría: verde = medición a ±10 %, amarillo = ±25 %, rojo = más lejos.[/]");
    }

    /// <summary>Gráficos de barras (escala log₁₀) de comparaciones y tiempo con el N mayor.</summary>
    public static void MostrarGraficas(IReadOnlyList<ResultadoExperimento> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        var filas = resultados.Where(r => r.Experimento == "Tamano" && r.Escenario != "Construccion").ToList();
        if (filas.Count == 0)
        {
            return;
        }

        int n = filas.Max(r => r.N);
        foreach (string esc in new[] { "Exitosa", "Fallida" })
        {
            var lista = filas.Where(r => r.N == n && r.Escenario == esc).OrderBy(r => r.ComparacionesProm).ToList();
            var g = new BarChart().Width(Math.Min(110, Math.Max(60, AnsiConsole.Profile.Width - 4))).ShowValues(false)
                .Label($"[bold]Comparaciones promedio · N = {Num(n)} · {esc.ToLowerInvariant()}s[/] [grey](barra en escala log₁₀)[/]");
            foreach (ResultadoExperimento r in lista)
            {
                Color color = r.Id.StartsWith("hash", StringComparison.Ordinal) ? Color.Green : r.Id == "binaria" ? Color.SteelBlue1 : Color.Red;
                g.AddItem($"{r.Algoritmo} · {Num(r.ComparacionesProm, "N2")} comp. · {Ns(r.NsReloj)}", Math.Round(Math.Log10(1 + r.ComparacionesProm), 3), color);
            }

            AnsiConsole.Write(new Panel(g).RoundedBorder().BorderColor(Color.Grey));
        }
    }

    /// <summary>Fichas teóricas.</summary>
    public static void MostrarFichas()
    {
        var t = new Table().RoundedBorder().BorderColor(Color.SteelBlue).Title("[bold]Fichas teóricas (Tarea 6.1)[/]");
        t.AddColumn("Id").AddColumn("Método").AddColumn("Requisito").AddColumn("Mejor Ω").AddColumn("Promedio Θ").AddColumn("Peor O").AddColumn("Espacio");
        foreach (FichaBusqueda f in Catalogo.Fichas)
        {
            t.AddRow(f.Id, $"[bold]{Markup.Escape(f.Nombre)}[/]", Markup.Escape(f.Requisito), f.Mejor, Markup.Escape(f.Promedio), f.Peor, f.Espacio);
        }

        AnsiConsole.Write(t);
    }
}
