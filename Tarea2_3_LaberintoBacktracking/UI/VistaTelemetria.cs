using System.Diagnostics;
using Spectre.Console;
using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>Tablas reutilizables para mostrar una o dos telemetrías.</summary>
public static class VistaTelemetria
{
    /// <summary>Tabla comparativa Generador vs. Solucionador.</summary>
    public static Table Tabla(TelemetriaRecursion solucionador, TelemetriaRecursion? generador, int pasillos)
    {
        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .Title("[bold]Telemetría de la recursión[/]")
            .AddColumn("[bold]Métrica[/]")
            .AddColumn(new TableColumn("[bold]Solucionador (backtracking)[/]").RightAligned());

        if (generador is not null)
        {
            tabla.AddColumn(new TableColumn("[bold]Generador (DFS aleatorio)[/]").RightAligned());
        }

        void Fila(string metrica, string sol, string gen)
        {
            if (generador is null)
            {
                tabla.AddRow(metrica, sol);
            }
            else
            {
                tabla.AddRow(metrica, sol, gen);
            }
        }

        TelemetriaRecursion g = generador ?? new TelemetriaRecursion();

        Fila("Celdas transitables V", $"{pasillos:N0}", $"{pasillos:N0}");
        Fila("Total llamadas recursivas", $"{solucionador.TotalLlamadasRecursivas:N0}", $"{g.TotalLlamadasRecursivas:N0}");
        Fila("Llamadas / V", $"{(double)solucionador.TotalLlamadasRecursivas / Math.Max(1, pasillos):0.00}", $"{(double)g.TotalLlamadasRecursivas / Math.Max(1, pasillos):0.00}");
        Fila("[bold]Profundidad máxima (marcos)[/]", $"[bold cyan]{solucionador.ProfundidadMaximaAlcanzada:N0}[/]", $"[bold cyan]{g.ProfundidadMaximaAlcanzada:N0}[/]");
        Fila("Profundidad actual al terminar", $"{solucionador.ProfundidadActual:N0}", $"{g.ProfundidadActual:N0}");
        Fila("Retrocesos (callejones)", $"{solucionador.TotalRetrocesos:N0}", $"{g.TotalRetrocesos:N0}");
        Fila("Longitud ruta solución (celdas)", solucionador.Exito ? $"[lime]{solucionador.LongitudRutaSolucion:N0}[/]" : "[red]sin solución[/]", "—");
        Fila("Tiempo (µs)", $"{solucionador.TiempoMicrosegundos:N1}", $"{g.TiempoMicrosegundos:N1}");
        Fila($"Ticks Stopwatch ({Stopwatch.Frequency / 1_000_000.0:0.#} MHz)", $"{solucionador.Ticks:N0}", $"{g.Ticks:N0}");
        Fila("Memoria heap asignada", Bytes(solucionador.MemoriaAsignadaBytes), Bytes(g.MemoriaAsignadaBytes));
        Fila("Bytes por marco (medido)", Marco(solucionador), Marco(g));
        Fila("Pila estimada en el pico", Bytes(solucionador.EstimacionPilaBytes), Bytes(g.EstimacionPilaBytes));

        return tabla;
    }

    /// <summary>Formatea bytes en B/KiB/MiB.</summary>
    public static string Bytes(double b) => b switch
    {
        >= 1024 * 1024 => $"{b / (1024.0 * 1024.0):N2} MiB",
        >= 1024 => $"{b / 1024.0:N1} KiB",
        _ => $"{b:N0} B",
    };

    private static string Marco(TelemetriaRecursion t) =>
        t.BytesPorMarcoMedido > 0 ? $"{t.BytesPorMarcoMedido} B" : $"~{TelemetriaRecursion.BytesPorMarcoPorDefecto} B (est.)";
}
