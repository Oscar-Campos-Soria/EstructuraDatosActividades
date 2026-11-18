using Spectre.Console;
using Tarea2_3_LaberintoBacktracking.Core;
using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>
/// Prueba de estrés con dimensiones y semilla arbitrarias. Antes de recursar se estima la
/// profundidad de peor caso y se dimensiona la pila del hilo para que el proceso NO muera
/// por <see cref="StackOverflowException"/> (que en .NET no es capturable).
/// </summary>
public static class PruebaEstres
{
    /// <summary>Lado máximo admitido (≈ 4 M de celdas; la pila requerida cabe en 2 GiB).</summary>
    public const int LadoMaximo = 2001;

    /// <summary>Ejecuta la prueba con los parámetros dados.</summary>
    public static void Ejecutar(int filasSolicitadas, int columnasSolicitadas, int? semilla)
    {
        int filas = Laberinto.NormalizarDimension(Math.Min(filasSolicitadas, LadoMaximo));
        int columnas = Laberinto.NormalizarDimension(Math.Min(columnasSolicitadas, LadoMaximo));

        // 1) Calibración: medir el tamaño real de marco en un laberinto diminuto.
        (int marcoSol, int marcoGen) = Calibrar();

        // 2) Peor caso: generador apila hasta C nodos; solucionador hasta V ≈ 2C - 1 celdas.
        long nodos = (long)((filas - 1) / 2) * ((columnas - 1) / 2);
        long vPeor = (2 * nodos) - 1;
        long pilaRequerida = Math.Max(nodos * marcoGen, vPeor * marcoSol);
        long pilaHilo = Math.Clamp((pilaRequerida * 2) + (16L * 1024 * 1024), 16L * 1024 * 1024, EjecutorPilaAmplia.PilaMaximaBytes);

        AnsiConsole.Write(new Rule($"[bold yellow]Prueba de estrés · {filas}x{columnas}[/]").LeftJustified());
        AnsiConsole.MarkupLine($"[grey]Marco medido:[/] solucionador {marcoSol} B, generador {marcoGen} B");
        AnsiConsole.MarkupLine($"[grey]Peor caso teórico:[/] {vPeor:N0} marcos (solucionador) / {nodos:N0} marcos (generador) ⇒ pila requerida ≈ {VistaTelemetria.Bytes(pilaRequerida)}");
        AnsiConsole.MarkupLine($"[grey]Hilo dedicado con pila de[/] [bold]{VistaTelemetria.Bytes(pilaHilo)}[/]");

        Laberinto laberinto = null!;
        var telGen = new TelemetriaRecursion();
        var telSol = new TelemetriaRecursion();

        AnsiConsole.Status().Spinner(Spinner.Known.Dots).Start("Generando y resolviendo…", _ =>
        {
            laberinto = EjecutorPilaAmplia.Ejecutar(
                () =>
                {
                    Laberinto lab = new GeneradorLaberinto().Generar(filas, columnas, semilla, telGen);
                    new SolucionadorBacktracking().Resolver(lab, telSol);
                    return lab;
                },
                pilaHilo);
        });

        int pasillos = laberinto.ContarPasillos();
        AnsiConsole.MarkupLine($"[grey]Semilla usada:[/] [bold]{laberinto.Semilla}[/]  [grey](repítela para reproducir el mismo laberinto)[/]");
        AnsiConsole.WriteLine();

        int anchoNecesario = (laberinto.Columnas * 2) + 4;
        if (anchoNecesario <= AnsiConsole.Profile.Width && laberinto.Filas <= 75)
        {
            AnsiConsole.Write(new Panel(RenderizadorLaberinto.Construir(laberinto))
                .Header($"[bold] {laberinto.Dimensiones} resuelto [/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Grey35));
            AnsiConsole.Write(RenderizadorLaberinto.Leyenda());
            AnsiConsole.WriteLine();
        }
        else
        {
            AnsiConsole.MarkupLine($"[grey]Laberinto demasiado grande para dibujarse en {AnsiConsole.Profile.Width} columnas; se muestran solo métricas.[/]");
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(VistaTelemetria.Tabla(telSol, telGen, pasillos));
        AnsiConsole.WriteLine();
        AnsiConsole.Write(TablaRiesgo(telSol, telGen));
    }

    private static Table TablaRiesgo(TelemetriaRecursion sol, TelemetriaRecursion gen)
    {
        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .Title("[bold]¿Habría desbordado la pila?[/]")
            .AddColumn("[bold]Pila disponible[/]")
            .AddColumn(new TableColumn("[bold]Solucionador[/]").Centered())
            .AddColumn(new TableColumn("[bold]Generador[/]").Centered());

        foreach (UmbralPila u in AnalizadorProfundidad.CalcularUmbrales(sol.BytesPorMarco, gen.BytesPorMarco))
        {
            tabla.AddRow(
                Markup.Escape(u.Descripcion),
                Riesgo(sol.EstimacionPilaBytes, u.BytesPila),
                Riesgo(gen.EstimacionPilaBytes, u.BytesPila));
        }

        return tabla;
    }

    private static string Riesgo(long usados, long disponibles)
    {
        double uso = (double)usados / disponibles;
        return uso switch
        {
            >= 1.0 => $"[bold red]✘ DESBORDA ({uso:P0})[/]",
            >= 0.75 => $"[yellow]⚠ riesgo ({uso:P0})[/]",
            _ => $"[lime]✔ seguro ({uso:P1})[/]",
        };
    }

    private static (int Solucionador, int Generador) Calibrar() =>
        EjecutorPilaAmplia.Ejecutar(() =>
        {
            var tg = new TelemetriaRecursion();
            var ts = new TelemetriaRecursion();
            Laberinto lab = new GeneradorLaberinto().Generar(9, 9, 1, tg);
            new SolucionadorBacktracking().Resolver(lab, ts);
            return (ts.BytesPorMarco, tg.BytesPorMarco);
        });
}
