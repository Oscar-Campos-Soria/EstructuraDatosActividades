using Spectre.Console;
using Spectre.Console.Rendering;
using Tarea2_3_LaberintoBacktracking.Core;
using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>
/// Animación en vivo (<see cref="LiveDisplay"/>) del solucionador recursivo. El observador
/// se ejecuta DENTRO de la recursión: cada cuadro muestra el estado real del Call Stack.
/// El costo del render y de las pausas se excluye de la telemetría.
/// </summary>
public static class AnimadorLaberinto
{
    /// <summary>Genera, anima la resolución y muestra el resumen final.</summary>
    /// <param name="lado">Lado del laberinto cuadrado (se normaliza a impar).</param>
    /// <param name="retardoMs">Pausa entre pasos en milisegundos.</param>
    /// <param name="semilla">Semilla reproducible (null = aleatoria).</param>
    public static void Ejecutar(int lado, int retardoMs, int? semilla)
    {
        int n = Laberinto.NormalizarDimension(lado);
        var generador = new GeneradorLaberinto();
        generador.Generar(9, 9, 1); // Calentamiento JIT de Tallar (fuera de la medición).
        var telGen = new TelemetriaRecursion();
        Laberinto laberinto = generador.Generar(n, n, semilla, telGen);
        int pasillos = laberinto.ContarPasillos();

        AnsiConsole.Write(new Rule($"[bold yellow]Animación del backtracking · {laberinto.Dimensiones} · semilla {laberinto.Semilla} · {retardoMs} ms/paso[/]").LeftJustified());

        var telSol = new TelemetriaRecursion();
        var solucionador = new SolucionadorBacktracking();
        bool exito = false;

        // Calentamiento: con TieredCompilation=false el primer llamado compila Explorar con
        // optimización completa; se hace fuera de la medición para no contaminar el tiempo.
        solucionador.Resolver(laberinto.Clonar(), new TelemetriaRecursion(), _ => { });

        AnsiConsole.Live(Vista(laberinto, null, telSol, pasillos, "Preparando…"))
            .AutoClear(false)
            .Overflow(VerticalOverflow.Ellipsis)
            .Cropping(VerticalOverflowCropping.Bottom)
            .Start(ctx =>
            {
                exito = solucionador.Resolver(laberinto, telSol, ev =>
                {
                    ctx.UpdateTarget(Vista(laberinto, ev, telSol, pasillos, Describir(ev)));
                    ctx.Refresh();
                    if (retardoMs > 0)
                    {
                        // El retroceso se mantiene un poco más en pantalla para que se perciba el "pop".
                        Thread.Sleep(ev.Tipo == TipoPaso.Retroceso ? retardoMs + (retardoMs / 2) : retardoMs);
                    }
                });

                string estado = exito ? "[bold lime]✔ Salida encontrada: la pila se desenrolló con éxito[/]" : "[bold red]✘ No existe ruta[/]";
                ctx.UpdateTarget(Vista(laberinto, null, telSol, pasillos, estado));
                ctx.Refresh();
            });

        // Medición limpia: la animación excluye el render del reloj, pero las pausas enfrían
        // cachés y bajan la frecuencia de la CPU. Se re-ejecuta sin observador (mejor de 5).
        TelemetriaRecursion telLimpia = MedirSinObservador(solucionador, laberinto, 5);

        AnsiConsole.WriteLine();
        AnsiConsole.Write(VistaTelemetria.Tabla(telLimpia, telGen, pasillos));
        AnsiConsole.MarkupLine(
            $"[grey]Tiempo del solucionador: ejecución limpia sin animación (mejor de 5). " +
            $"Durante la animación el reloj excluyó render y pausas y marcó {telSol.TiempoMicrosegundos:N1} µs (inflado por cachés frías).[/]");
    }

    private static TelemetriaRecursion MedirSinObservador(SolucionadorBacktracking solucionador, Laberinto laberinto, int repeticiones)
    {
        TelemetriaRecursion? mejor = null;
        for (int i = 0; i < repeticiones; i++)
        {
            var tel = new TelemetriaRecursion();
            solucionador.Resolver(laberinto.Clonar(), tel);
            if (mejor is null || tel.Ticks < mejor.Ticks)
            {
                mejor = tel;
            }
        }

        return mejor!;
    }

    private static IRenderable Vista(Laberinto lab, EventoPaso? ev, TelemetriaRecursion tel, int pasillos, string estado)
    {
        var panelLab = new Panel(RenderizadorLaberinto.Construir(lab, ev))
            .Header($"[bold] Laberinto {lab.Dimensiones} [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey35);

        // Barra escalada contra V (peor caso teórico de profundidad):
        // █ = marcos vivos ahora, ▒ = pico alcanzado, ░ = capacidad restante hasta V.
        const int anchoBarra = 20;
        int escala = Math.Max(1, pasillos);
        int actual = Math.Min(anchoBarra, (int)Math.Ceiling((double)tel.ProfundidadActual / escala * anchoBarra));
        int pico = Math.Clamp((int)Math.Ceiling((double)tel.ProfundidadMaximaAlcanzada / escala * anchoBarra), actual, anchoBarra);
        string barra = $"[deepskyblue1]{new string('█', actual)}[/][grey50]{new string('▒', pico - actual)}[/][grey23]{new string('░', anchoBarra - pico)}[/]";

        var datos = new Grid().AddColumn().AddColumn(new GridColumn().RightAligned());
        datos.AddRow("[grey]Evento[/]", estado);
        datos.AddRow("[grey]Profundidad actual[/]", $"[bold deepskyblue1]{tel.ProfundidadActual:N0}[/]");
        datos.AddRow("[grey]Pila / V[/]", barra);
        datos.AddRow("[grey]Profundidad máxima[/]", $"[bold cyan]{tel.ProfundidadMaximaAlcanzada:N0}[/]");
        datos.AddRow("[grey]Llamadas recursivas[/]", $"{tel.TotalLlamadasRecursivas:N0}");
        datos.AddRow("[grey]Retrocesos[/]", $"[yellow]{tel.TotalRetrocesos:N0}[/]");
        datos.AddRow("[grey]Ruta confirmada[/]", $"[lime]{tel.LongitudRutaSolucion:N0}[/]");
        datos.AddRow("[grey]V (pasillos)[/]", $"{pasillos:N0}");
        datos.AddRow("[grey]Tiempo puro (µs)[/]", $"{tel.TiempoMicrosegundos:N1}");

        var panelDatos = new Panel(datos)
            .Header("[bold] Call Stack en vivo [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey35);

        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow(panelLab, panelDatos);

        return new Rows(grid, RenderizadorLaberinto.Leyenda());
    }

    private static string Describir(EventoPaso ev) => ev.Tipo switch
    {
        TipoPaso.Avance => $"[deepskyblue1]▶ push ({ev.Fila},{ev.Columna})[/]",
        TipoPaso.Retroceso => $"[red]◀ backtrack ({ev.Fila},{ev.Columna})[/]",
        _ => $"[lime]✔ ruta ({ev.Fila},{ev.Columna})[/]",
    };
}
