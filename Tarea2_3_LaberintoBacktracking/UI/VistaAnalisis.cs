using System.Diagnostics;
using System.Globalization;
using Spectre.Console;
using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>Presentación del estudio multi-profundidad: tabla, gráficas y diagnóstico.</summary>
public static class VistaAnalisis
{
    /// <summary>Ruta por defecto del CSV exportado.</summary>
    public const string RutaCsv = "resultados/analisis_profundidad.csv";

    /// <summary>Ejecuta el estudio con indicador de progreso y muestra todos los resultados.</summary>
    public static ReporteAnalisis EjecutarYMostrar(bool exportarCsv = true)
    {
        AnsiConsole.Write(new Rule("[bold yellow]Estudio de comportamiento por profundidad de llamada[/]").LeftJustified());

        var analizador = new AnalizadorProfundidad();
        ReporteAnalisis reporte = null!;

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("yellow"))
            .Start("Ejecutando pruebas controladas…", ctx =>
            {
                var progreso = new SincronoProgress(msg => ctx.Status($"[yellow]{Markup.Escape(msg)}[/]"));
                reporte = analizador.Ejecutar(progreso: progreso);
            });

        Mostrar(reporte);

        if (exportarCsv)
        {
            string ruta = AnalizadorProfundidad.ExportarCsv(reporte, RutaCsv);
            AnsiConsole.MarkupLine($"[grey]Datos exportados a[/] [underline]{Markup.Escape(ruta)}[/]");
        }

        return reporte;
    }

    /// <summary>Muestra tabla + gráficas + diagnóstico de un reporte ya calculado.</summary>
    public static void Mostrar(ReporteAnalisis r)
    {
        AnsiConsole.MarkupLine(
            $"[grey]Semillas por tamaño:[/] {string.Join(", ", r.Semillas)}   " +
            $"[grey]Repeticiones (mejor tiempo):[/] {r.Repeticiones}   " +
            $"[grey]TieredCompilation:[/] {(AppContext.TryGetSwitch("System.Runtime.TieredCompilation", out bool t) ? t.ToString() : "?")}   " +
            $"[grey]Stopwatch:[/] {Stopwatch.Frequency / 1_000_000.0:0.#} MHz   " +
            $"[grey]Duración:[/] {r.SegundosTotales:0.00} s");
        AnsiConsole.WriteLine();

        AnsiConsole.Write(TablaComparativa(r));
        AnsiConsole.WriteLine();
        AnsiConsole.Write(Graficas(r));
        AnsiConsole.WriteLine();
        AnsiConsole.Write(TablaUmbrales(r));
        AnsiConsole.WriteLine();
        AnsiConsole.Write(Diagnostico(r));
    }

    private static Rows TablaComparativa(ReporteAnalisis r)
    {
        // Dividida en dos tablas para que quepa en terminales de 80 columnas (captura para el PDF).
        Table recursion = NuevaTabla(
            "[bold]A. Comportamiento de la recursión (promedio por tamaño)[/]",
            "[grey]V = celdas transitables · Prof. = pico de marcos simultáneos del Call Stack[/]",
            "Tamaño", "V", "Total\nllamadas", "Llam.\n/V", "Prof.\nmáx", "Prof.\npeor", "Prof.\n/V", "Retro-\ncesos", "Ruta\n(celdas)");

        Table costo = NuevaTabla(
            "[bold]B. Costo en tiempo y memoria[/]",
            $"[grey]Ticks de Stopwatch a {Stopwatch.Frequency / 1_000_000.0:0.#} MHz · Pila = Prof. máx × {r.BytesMarcoSolucionador} B/marco (medido)[/]",
            "Tamaño", "Tiempo\n(µs)", "Ticks", "Heap\n(B)", "Pila\nestimada", "Prof.\ngenerador", "Tiempo\ngen. (µs)");

        foreach (ResultadoNivel n in r.Niveles)
        {
            recursion.AddRow(
                $"[bold]{n.Etiqueta}[/]",
                $"{n.Pasillos:N0}",
                $"{n.TotalLlamadas:N0}",
                $"{n.LlamadasPorVertice:0.00}",
                $"[cyan]{n.ProfundidadMaxima:N0}[/]",
                $"{n.ProfundidadMaximaPeorSemilla:N0}",
                $"{n.ProfundidadPorVertice:0.00}",
                $"[yellow]{n.Retrocesos:N0}[/]",
                $"[lime]{n.LongitudRuta:N0}[/]");

            costo.AddRow(
                $"[bold]{n.Etiqueta}[/]",
                $"[magenta]{n.TiempoMicrosegundos:N1}[/]",
                $"{n.Ticks:N0}",
                $"{n.MemoriaHeapBytes:N0}",
                VistaTelemetria.Bytes(n.PilaEstimadaBytes),
                $"{n.ProfundidadMaximaGenerador:N0}",
                $"{n.TiempoGeneradorMicrosegundos:N1}");
        }

        return new Rows(recursion, new Text(string.Empty), costo);

        static Table NuevaTabla(string titulo, string pie, params string[] encabezados)
        {
            var tabla = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey).Title(titulo).Caption(pie);
            foreach (string e in encabezados)
            {
                tabla.AddColumn(new TableColumn($"[bold]{e}[/]").RightAligned());
            }

            tabla.Columns[0].LeftAligned();
            return tabla;
        }
    }

    private static Grid Graficas(ReporteAnalisis r)
    {
        int ancho = Math.Clamp((AnsiConsole.Profile.Width / 2) - 4, 30, 70);

        var profundidad = new BarChart()
            .Width(ancho)
            .Label("[bold cyan]Profundidad máxima del Call Stack (marcos)[/]")
            .CenterLabel()
            .UseValueFormatter(v => v.ToString("N0", CultureInfo.CurrentCulture));

        var tiempo = new BarChart()
            .Width(ancho)
            .Label("[bold magenta]Tiempo de ejecución (µs)[/]")
            .CenterLabel()
            .UseValueFormatter(v => v.ToString("N1", CultureInfo.CurrentCulture));

        foreach (ResultadoNivel n in r.Niveles)
        {
            profundidad.AddItem(n.Etiqueta, Math.Round(n.ProfundidadMaxima), Color.DeepSkyBlue1);
            tiempo.AddItem(n.Etiqueta, Math.Round(n.TiempoMicrosegundos, 1), Color.Magenta1);
        }

        var grid = new Grid().AddColumn().AddColumn();
        grid.AddRow(
            new Panel(profundidad).Border(BoxBorder.Rounded).BorderColor(Color.Grey35),
            new Panel(tiempo).Border(BoxBorder.Rounded).BorderColor(Color.Grey35));
        return grid;
    }

    private static Table TablaUmbrales(ReporteAnalisis r)
    {
        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .Title("[bold]Umbral teórico de StackOverflowException[/]")
            .Caption($"[grey]Marco medido: solucionador {r.BytesMarcoSolucionador} B · generador {r.BytesMarcoGenerador} B (incluye stackalloc de 16 B)[/]")
            .AddColumn("[bold]Tamaño de pila[/]")
            .AddColumn(new TableColumn("[bold]Prof. límite\nsolucionador[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Lado N crítico\n(peor caso)[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Prof. límite\ngenerador[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Lado N crítico\ngenerador[/]").RightAligned());

        foreach (UmbralPila u in r.Umbrales)
        {
            tabla.AddRow(
                Markup.Escape(u.Descripcion),
                $"{u.ProfundidadLimiteSolucionador:N0}",
                $"[red]{u.LadoCriticoSolucionador:N0}x{u.LadoCriticoSolucionador:N0}[/]",
                $"{u.ProfundidadLimiteGenerador:N0}",
                $"[red]{u.LadoCriticoGenerador:N0}x{u.LadoCriticoGenerador:N0}[/]");
        }

        return tabla;
    }

    private static Panel Diagnostico(ReporteAnalisis r)
    {
        ResultadoNivel mayor = r.Niveles[^1];
        ResultadoNivel menor = r.Niveles[0];
        double factorV = mayor.Pasillos / menor.Pasillos;
        double factorT = mayor.TiempoMicrosegundos / Math.Max(menor.TiempoMicrosegundos, 1e-9);
        double factorP = mayor.ProfundidadMaxima / Math.Max(menor.ProfundidadMaxima, 1e-9);
        double maxLlamadasV = r.Niveles.Max(n => n.LlamadasPorVertice);
        double maxProfV = r.Niveles.Max(n => n.ProfundidadPorVertice);
        double heapMax = r.Niveles.Max(n => n.MemoriaHeapBytes);

        UmbralPila principal = r.Umbrales[2];
        UmbralPila secundario = r.Umbrales[1];

        string Veredicto(double exp, double esperado) =>
            double.IsNaN(exp) ? "[grey]n/d[/]"
            : Math.Abs(exp - esperado) <= 0.25 ? $"[lime]≈ {esperado:0.0} ✔[/]"
            : $"[yellow]desvía de {esperado:0.0}[/]";

        string texto =
            "[bold underline]1. Complejidad temporal — O(V)[/]\n" +
            $"Cada celda transitable se marca [bold]una sola vez[/] (Libre → RutaActiva → Solucion/Descartada) y abre ≤ 4 llamadas hijas, " +
            $"así que el total de invocaciones está acotado por [bold]4V + 1[/]. Medido: Llamadas/V ≤ [cyan]{maxLlamadasV:0.00}[/] (constante en todos los tamaños).\n" +
            $"Exponente empírico (regresión log-log contra V): llamadas [cyan]{r.ExponenteLlamadas:0.00}[/] {Veredicto(r.ExponenteLlamadas, 1)}, " +
            $"tiempo [magenta]{r.ExponenteTiempo:0.00}[/] (R² = {r.R2Tiempo:0.000}) {Veredicto(r.ExponenteTiempo, 1)}.\n" +
            $"De {menor.Etiqueta} a {mayor.Etiqueta}: V creció ×{factorV:0.0} y el tiempo ×{factorT:0.0} → crecimiento lineal en V (cuadrático en el lado N, pues V ≈ N²/2).\n\n" +

            "[bold underline]2. Profundidad de pila — O(V) en el peor caso[/]\n" +
            $"La profundidad es la longitud del camino DFS activo. En un laberinto perfecto (árbol) el peor caso es un pasillo serpenteante que obliga a apilar ~V marcos. " +
            $"Medido: Prof./V ≤ [cyan]{maxProfV:0.00}[/]; la profundidad creció ×{factorP:0.0} (exponente {r.ExponenteProfundidad:0.00} {Veredicto(r.ExponenteProfundidad, 1)}).\n" +
            $"El generador (Recursive Backtracker) recorre los C = ((N-1)/2)² nodos y su pila llegó a {mayor.ProfundidadMaximaGenerador:N0} marcos en {mayor.Etiqueta} " +
            $"([cyan]{mayor.ProfundidadMaximaGenerador / NodosGenerador(mayor):P0}[/] de C): también O(C) = O(V) en profundidad.\n\n" +

            "[bold underline]3. Memoria[/]\n" +
            $"Heap asignado por el solucionador: máx. [cyan]{heapMax:N0} B[/] — la recursión no reserva objetos; [bold]todo el espacio auxiliar vive en la pila[/] " +
            $"({r.BytesMarcoSolucionador} B por marco ⇒ {VistaTelemetria.Bytes(mayor.PilaEstimadaBytes)} en el pico de {mayor.Etiqueta}).\n\n" +

            "[bold underline]4. Riesgo de StackOverflowException[/]\n" +
            $"Profundidad límite = tamaño de pila / bytes por marco. Con {Markup.Escape(principal.Descripcion)} el solucionador tolera ~[red]{principal.ProfundidadLimiteSolucionador:N0}[/] marcos " +
            $"⇒ un laberinto ≥ [red]{principal.LadoCriticoSolucionador}x{principal.LadoCriticoSolucionador}[/] podría desbordar en su peor caso " +
            $"(generador: ≥ [red]{principal.LadoCriticoGenerador}x{principal.LadoCriticoGenerador}[/]).\n" +
            $"En un hilo secundario de 1.5 MiB el límite baja a ~{secundario.ProfundidadLimiteSolucionador:N0} marcos ({secundario.LadoCriticoSolucionador}x{secundario.LadoCriticoSolucionador}). " +
            "En .NET esta excepción [bold]no se puede capturar[/]: termina el proceso.\n" +
            "[bold]Mitigaciones:[/] hilo dedicado con pila amplia (usado aquí), versión iterativa con [italic]Stack<T>[/] explícita, o limitar el tamaño de entrada.";

        return new Panel(new Markup(texto))
            .Header("[bold yellow] Diagnóstico automático [/]")
            .Border(BoxBorder.Double)
            .BorderColor(Color.Yellow)
            .Padding(1, 0, 1, 0);
    }

    private static double NodosGenerador(ResultadoNivel n) =>
        Math.Max(1.0, (double)((n.Filas - 1) / 2) * ((n.Columnas - 1) / 2));

    /// <summary>IProgress que invoca el callback en el mismo hilo que reporta (sin SynchronizationContext).</summary>
    private sealed class SincronoProgress(Action<string> accion) : IProgress<string>
    {
        public void Report(string value) => accion(value);
    }
}
