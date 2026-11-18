using System.Diagnostics;
using Spectre.Console;
using Tarea2_2_CatalogoRecursivo.Core;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Presenta los resultados de <see cref="Benchmarker"/> en tablas estilizadas.
/// </summary>
internal static class BenchmarkRenderer
{
    /// <summary>Tabla comparativa Iterativo vs. Recursivo para una sola prueba.</summary>
    public static void MostrarComparativa(BenchmarkResult r)
    {
        bool recursivoGana = r.TicksRecursivo < r.TicksIterativo;
        string resultadoColor = r.ResultadosCoinciden ? Exito : Error;

        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.DeepSkyBlue1)
            .Title($"[bold]Comparativa · {Esc(r.Algoritmo)} ({Esc(r.Entrada)})[/]")
            .Caption($"[{Tenue}]Promedio de ≥ {r.Repeticiones} repeticiones (≥ 5 ms) · Stopwatch.Frequency = {Stopwatch.Frequency:N0} ticks/s[/]")
            .AddColumn(new TableColumn("[bold]Métrica[/]"))
            .AddColumn(new TableColumn($"[bold {Aviso}]Recursivo[/]").RightAligned())
            .AddColumn(new TableColumn($"[bold {Info}]Iterativo[/]").RightAligned());

        tabla.AddRow("Resultado",
            $"[{resultadoColor}]{Numero(r.ResultadoRecursivo)}[/]",
            $"[{resultadoColor}]{Numero(r.ResultadoIterativo)}[/]");
        tabla.AddRow("Tiempo (µs)",
            Resaltar(Numero(r.MicrosegundosRecursivo), recursivoGana),
            Resaltar(Numero(r.MicrosegundosIterativo), !recursivoGana));
        tabla.AddRow("Ticks", Numero(r.TicksRecursivo, 1), Numero(r.TicksIterativo, 1));
        tabla.AddRow("Llamadas a la función", Numero(r.LlamadasRecursivas), "1 (ciclo)");
        tabla.AddRow("Profundidad máx. Call Stack", r.ProfundidadMaxima.ToString(), "1");
        tabla.AddRow("Complejidad temporal", Esc(r.ComplejidadRecursiva.Temporal), Esc(r.ComplejidadIterativa.Temporal));
        tabla.AddRow("Complejidad espacial", Esc(r.ComplejidadRecursiva.Espacial), Esc(r.ComplejidadIterativa.Espacial));

        AnsiConsole.Write(tabla);
        AnsiConsole.MarkupLine(Veredicto(r));
    }

    /// <summary>Tabla resumen de la suite completa de benchmarking.</summary>
    public static void MostrarSuite(IReadOnlyList<BenchmarkResult> resultados)
    {
        // Tabla 1: resultados y tiempos.
        var rendimiento = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.MediumPurple1)
            .Title("[bold]Suite de benchmarking · Rendimiento[/]")
            .Caption($"[{Tenue}]Tiempos promedio en µs · Stopwatch.Frequency = {Stopwatch.Frequency:N0} ticks/s[/]")
            .AddColumn(new TableColumn("[bold]Algoritmo[/]").NoWrap())
            .AddColumn(new TableColumn("[bold]Entrada[/]"))
            .AddColumn(new TableColumn("[bold]Resultado[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]✔[/]").Centered())
            .AddColumn(new TableColumn($"[bold {Aviso}]Rec µs[/]").RightAligned().NoWrap())
            .AddColumn(new TableColumn($"[bold {Info}]Iter µs[/]").RightAligned().NoWrap())
            .AddColumn(new TableColumn("[bold]Rec/Iter[/]").RightAligned().NoWrap());

        // Tabla 2: estructura del Call Stack y complejidad teórica.
        var estructura = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.MediumPurple1)
            .Title("[bold]Suite de benchmarking · Call Stack y Big-O[/]")
            .AddColumn(new TableColumn("[bold]Algoritmo[/]").NoWrap())
            .AddColumn(new TableColumn("[bold]Llamadas[/]").RightAligned().NoWrap())
            .AddColumn(new TableColumn("[bold]Prof. máx.[/]").RightAligned())
            .AddColumn(new TableColumn($"[bold {Aviso}]Big-O recursivo[/]").NoWrap())
            .AddColumn(new TableColumn($"[bold {Info}]Big-O iterativo[/]").NoWrap());

        foreach (BenchmarkResult r in resultados)
        {
            rendimiento.AddRow(
                $"[bold]{Esc(r.Algoritmo)}[/]",
                Esc(r.Entrada),
                Compacto(r.ResultadoRecursivo),
                r.ResultadosCoinciden ? $"[{Exito}]✔[/]" : $"[{Error}]✘[/]",
                Numero(r.MicrosegundosRecursivo),
                Numero(r.MicrosegundosIterativo),
                $"{Numero(r.FactorRecursivoSobreIterativo, 1)}×");

            estructura.AddRow(
                $"[bold]{Esc(r.Algoritmo)}[/]",
                Numero(r.LlamadasRecursivas),
                r.ProfundidadMaxima.ToString(),
                Esc(r.ComplejidadRecursiva),
                Esc(r.ComplejidadIterativa));
        }

        AnsiConsole.Write(rendimiento);
        AnsiConsole.Write(estructura);

        bool todos = resultados.All(r => r.ResultadosCoinciden);
        AnsiConsole.MarkupLine(todos
            ? $"[bold {Exito}]✔ Todos los algoritmos producen el mismo resultado en ambos enfoques.[/]"
            : $"[bold {Error}]✘ Hay discrepancias entre los enfoques recursivo e iterativo.[/]");
    }

    /// <summary>Notación científica para valores muy grandes (p. ej. 20! ≈ 2.433e+18).</summary>
    private static string Compacto(long valor) =>
        Math.Abs(valor) >= 1_000_000_000 ? valor.ToString("0.###e+0") : Numero(valor);

    private static string Resaltar(string texto, bool ganador) =>
        ganador ? $"[bold {Exito}]{texto} ⚡[/]" : texto;

    private static string Veredicto(BenchmarkResult r)
    {
        string coincidencia = r.ResultadosCoinciden
            ? $"[bold {Exito}]✔ Ambos enfoques coinciden.[/]"
            : $"[bold {Error}]✘ Los resultados NO coinciden.[/]";

        double factor = r.FactorRecursivoSobreIterativo;
        string rapidez = factor switch
        {
            double.PositiveInfinity => "El iterativo fue demasiado rápido para medirlo.",
            >= 1 => $"El enfoque [bold {Info}]iterativo[/] fue [bold]{Numero(factor, 1)}×[/] más rápido.",
            _ => $"El enfoque [bold {Aviso}]recursivo[/] fue [bold]{Numero(1 / factor, 1)}×[/] más rápido."
        };

        return $"{coincidencia} {rapidez}";
    }
}
