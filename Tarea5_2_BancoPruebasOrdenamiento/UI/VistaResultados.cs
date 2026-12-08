using System.Globalization;
using Spectre.Console;
using Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

namespace Tarea5_2_BancoPruebasOrdenamiento.UI;

/// <summary>Tablas coloreadas y gráficos de barras de los resultados del banco.</summary>
public static class VistaResultados
{
    private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-MX");

    /// <summary>Formatea milisegundos con unidad legible.</summary>
    public static string Ms(double ms) => ms >= 1000 ? (ms / 1000).ToString("0.00", Es) + " s" : ms.ToString(ms < 10 ? "0.000" : "0.0", Es) + " ms";

    /// <summary>Formatea un conteo grande.</summary>
    public static string Num(long n) => n.ToString("N0", Es);

    /// <summary>Muestra el entorno de ejecución.</summary>
    public static void MostrarEntorno(EntornoEjecucion e)
    {
        ArgumentNullException.ThrowIfNull(e);
        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow("[grey]Fecha[/]", Markup.Escape(e.Fecha));
        grid.AddRow("[grey]Sistema[/]", Markup.Escape(e.SistemaOperativo));
        grid.AddRow("[grey]CPU[/]", Markup.Escape($"{e.Procesador} · {e.NucleosLogicos} hilos"));
        grid.AddRow("[grey]Runtime[/]", Markup.Escape($"{e.Runtime} · {e.Compilacion}"));
        grid.AddRow("[grey]Semilla / búfer E/S[/]", $"{e.Semilla} / {e.BuferBytes} B");
        AnsiConsole.Write(new Panel(grid).Header("[bold]Entorno[/]").RoundedBorder().BorderColor(Color.Grey));
    }

    /// <summary>
    /// Para cada N: tabla de tiempos (reloj y CPU) por algoritmo y condición. En cada columna, el
    /// tiempo más rápido va en verde y el más lento en rojo. Después, una tabla de operaciones.
    /// </summary>
    public static void MostrarTablas(IReadOnlyList<ResultadoEjecucion> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        string[] condiciones = [.. resultados.Select(r => r.Condicion).Distinct()];
        foreach (int n in resultados.Select(r => r.N).Distinct().Order())
        {
            var deN = resultados.Where(r => r.N == n).ToList();
            var tabla = new Table().RoundedBorder().BorderColor(Color.SteelBlue)
                .Title($"[bold]N = {Num(n)} · tiempo de reloj / tiempo de CPU[/]");
            tabla.AddColumn("[bold]Algoritmo[/]").AddColumn("[bold]Tipo[/]");
            foreach (string c in condiciones)
            {
                tabla.AddColumn(new TableColumn($"[bold]{c}[/]").RightAligned());
            }

            tabla.AddColumn(new TableColumn("[bold]✓[/]").Centered());

            foreach (var porAlg in deN.GroupBy(r => r.Algoritmo))
            {
                var celdas = new List<string> { $"[bold]{Markup.Escape(porAlg.Key)}[/]", porAlg.First().Tipo == "Interno" ? "[aqua]Interno[/]" : "[orange1]Externo[/]" };
                foreach (string c in condiciones)
                {
                    ResultadoEjecucion? r = porAlg.FirstOrDefault(x => x.Condicion == c);
                    if (r is null)
                    {
                        celdas.Add("[grey]—[/]");
                        continue;
                    }

                    var columna = deN.Where(x => x.Condicion == c).ToList();
                    double min = columna.Min(x => x.TiempoRelojMs), max = columna.Max(x => x.TiempoRelojMs);
                    string color = r.TiempoRelojMs <= min ? "green bold" : r.TiempoRelojMs >= max ? "red bold" : "white";
                    celdas.Add($"[{color}]{Ms(r.TiempoRelojMs)}[/] [grey]/ {Ms(r.TiempoCpuMs)}[/]");
                }

                celdas.Add(porAlg.All(x => x.Verificado) ? "[green]✔[/]" : "[red]✘[/]");
                tabla.AddRow(celdas.ToArray());
            }

            AnsiConsole.Write(tabla);

            var ops = new Table().RoundedBorder().BorderColor(Color.Grey).Title($"[grey]N = {Num(n)} · operaciones[/]");
            ops.AddColumn("Algoritmo").AddColumn("Condición").AddColumn(new TableColumn("Comparaciones").RightAligned())
               .AddColumn(new TableColumn("Escrituras").RightAligned()).AddColumn(new TableColumn("Lect. disco").RightAligned())
               .AddColumn(new TableColumn("Pasadas").RightAligned()).AddColumn("Observación");
            foreach (ResultadoEjecucion r in deN)
            {
                ops.AddRow(Markup.Escape(r.Algoritmo), r.Condicion, Num(r.Comparaciones), Num(r.Escrituras),
                           r.LecturasDisco == 0 ? "—" : Num(r.LecturasDisco), r.Pasadas.ToString(Es), Markup.Escape(r.Observacion));
            }

            AnsiConsole.Write(ops);
            AnsiConsole.WriteLine();
        }
    }

    /// <summary>
    /// Gráficos de barras horizontales del tiempo de reloj para el N mayor, una gráfica por condición.
    /// La longitud de la barra es log₁₀(1 + ms), porque Burbuja tarda miles de veces más que el resto;
    /// la etiqueta muestra el valor real.
    /// </summary>
    public static void MostrarGraficas(IReadOnlyList<ResultadoEjecucion> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        if (resultados.Count == 0)
        {
            return;
        }

        int n = resultados.Max(r => r.N);
        foreach (var porCond in resultados.Where(r => r.N == n).GroupBy(r => r.Condicion))
        {
            var lista = porCond.OrderBy(r => r.TiempoRelojMs).ToList();
            double max = lista.Max(r => r.TiempoRelojMs);
            var grafica = new BarChart().Width(Math.Min(110, Math.Max(60, AnsiConsole.Profile.Width - 4)))
                .Label($"[bold]Tiempo de reloj · N = {Num(n)} · {porCond.Key}[/] [grey](barra en escala log₁₀)[/]")
                .ShowValues(false);
            foreach (ResultadoEjecucion r in lista)
            {
                Color color = r.TiempoRelojMs >= max ? Color.Red : r == lista[0] ? Color.Green : r.Tipo == "Externo" ? Color.Orange1 : Color.SteelBlue1;
                grafica.AddItem($"{r.Algoritmo} · {Ms(r.TiempoRelojMs)}", Math.Round(Math.Log10(1 + r.TiempoRelojMs), 3), color);
            }

            AnsiConsole.Write(new Panel(grafica).RoundedBorder().BorderColor(Color.Grey));
        }
    }

    /// <summary>Fichas técnicas de los 7 algoritmos.</summary>
    public static void MostrarFichas()
    {
        var t = new Table().RoundedBorder().BorderColor(Color.SteelBlue).Title("[bold]Fichas técnicas[/]");
        t.AddColumn("Id").AddColumn("Algoritmo").AddColumn("Tipo").AddColumn("Estrategia").AddColumn("Mejor Ω")
         .AddColumn("Promedio Θ").AddColumn("Peor O").AddColumn("Espacio").AddColumn("Estable");
        foreach (EntradaCatalogo e in Catalogo.Todos)
        {
            var f = e.Ficha;
            t.AddRow(e.Id, $"[bold]{Markup.Escape(f.Nombre)}[/]", f.Tipo.ToString(), Markup.Escape(f.Estrategia), Markup.Escape(f.Mejor),
                     Markup.Escape(f.Promedio), Markup.Escape(f.Peor), Markup.Escape(f.Espacio), f.Estable ? "[green]Sí[/]" : "[red]No[/]");
        }

        AnsiConsole.Write(t);
    }
}
