using Spectre.Console;
using Tarea2_2_CatalogoRecursivo.Core;
using Tarea2_2_CatalogoRecursivo.Ejercicios;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Punto de entrada de la interfaz: menú principal, suite de benchmarking y modo demostración.
/// </summary>
public sealed class AplicacionTui
{
    private enum Opcion
    {
        Factorial,
        Fibonacci,
        TorresHanoi,
        SumaArreglo,
        BusquedaLineal,
        Suite,
        Salir
    }

    private readonly Factorial _factorial = new();
    private readonly Fibonacci _fibonacci = new();
    private readonly TorresHanoi _hanoi = new();
    private readonly SumaArreglo _suma = new();
    private readonly BusquedaLineal _busqueda = new();
    private readonly PantallasEjercicios _pantallas;

    /// <summary>Crea la aplicación con sus ejercicios.</summary>
    public AplicacionTui() =>
        _pantallas = new PantallasEjercicios(_factorial, _fibonacci, _hanoi, _suma, _busqueda);

    /// <summary>Ciclo principal con menú navegable por flechas.</summary>
    public void Ejecutar()
    {
        while (true)
        {
            AnsiConsole.Clear();
            Encabezado();

            Opcion opcion = AnsiConsole.Prompt(
                new SelectionPrompt<Opcion>()
                    .Title($"[bold]Selecciona una opción[/] [{Tenue}](↑/↓ y ENTER)[/]")
                    .PageSize(10)
                    .HighlightStyle(new Style(Color.DeepSkyBlue1, decoration: Decoration.Bold))
                    .AddChoices(Enum.GetValues<Opcion>())
                    .UseConverter(Etiqueta));

            if (opcion == Opcion.Salir)
            {
                AnsiConsole.MarkupLine($"[{Tenue}]¡Hasta luego![/]");
                return;
            }

            AnsiConsole.Clear();
            try
            {
                Ejecutar(opcion);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                AnsiConsole.MarkupLine($"[bold {Error}]Error:[/] {Esc(ex.Message)}");
            }

            AnsiConsole.Prompt(new TextPrompt<string>($"[{Tenue}]Presiona ENTER para volver al menú…[/]").AllowEmpty());
        }
    }

    /// <summary>Ejecuta todos los algoritmos con entradas representativas y muestra la tabla global.</summary>
    public void EjecutarSuite()
    {
        AnsiConsole.Write(new Rule($"[bold {Acento}]Suite completa de benchmarking[/]").LeftJustified());

        int[] arreglo = Enumerable.Range(1, 1_000).ToArray();
        int peorCaso = arreglo[^1];

        var casos = new (IEjercicioRecursivo Ejercicio, string Entrada, Func<CallStackTracer?, long> Recursivo, Func<long> Iterativo)[]
        {
            (_factorial, "n = 20", t => _factorial.Recursivo(20, t), () => _factorial.Iterativo(20)),
            (_fibonacci, "n = 25", t => _fibonacci.Recursivo(25, t), () => _fibonacci.Iterativo(25)),
            (_hanoi, "16 discos", t => _hanoi.Recursivo(16, t), () => _hanoi.Iterativo(16)),
            (_suma, "1..1000", t => _suma.Recursivo(arreglo, t), () => _suma.Iterativo(arreglo)),
            (_busqueda, $"1..1000, x = {peorCaso}", t => _busqueda.Recursivo(arreglo, peorCaso, t), () => _busqueda.Iterativo(arreglo, peorCaso))
        };

        var resultados = new List<BenchmarkResult>();
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .Start("Preparando…", ctx =>
            {
                foreach (var caso in casos)
                {
                    ctx.Status($"Midiendo [bold]{Esc(caso.Ejercicio.Nombre)}[/] ({Esc(caso.Entrada)})…");
                    resultados.Add(Benchmarker.Comparar(caso.Ejercicio, caso.Entrada, caso.Recursivo, caso.Iterativo));
                }
            });

        BenchmarkRenderer.MostrarSuite(resultados);
    }

    /// <summary>
    /// Modo demostración no interactivo (<c>--demo</c>): muestra pruebas de escritorio,
    /// la visualización de Hanói y la suite completa. Útil para grabar el video.
    /// </summary>
    public void EjecutarDemo()
    {
        Encabezado();

        PantallasEjercicios.Introduccion(_factorial);
        var traza = new CallStackTracer();
        TraceRenderer.Mostrar(traza, "Factorial(4)", _factorial.Recursivo(4, traza), VistaTraza.Ambas);
        BenchmarkRenderer.MostrarComparativa(
            Benchmarker.Comparar(_factorial, "n = 4", t => _factorial.Recursivo(4, t), () => _factorial.Iterativo(4)));

        PantallasEjercicios.Introduccion(_fibonacci);
        traza = new CallStackTracer();
        TraceRenderer.Mostrar(traza, "Fibonacci(4)", _fibonacci.Recursivo(4, traza), VistaTraza.Arbol);

        PantallasEjercicios.Introduccion(_hanoi);
        HanoiRenderer.Animar(3, 150, "Iterativo", alMover => _hanoi.Iterativo(3, alMover));
        HanoiRenderer.Resumen(3, "Recursivo", _hanoi.ListarMovimientos(3, recursivo: true));
        traza = new CallStackTracer();
        TraceRenderer.Mostrar(traza, "Hanoi(3, A→C)", _hanoi.Recursivo(3, traza), VistaTraza.Tabla);

        int[] arreglo = [3, 1, 4, 1, 5];
        PantallasEjercicios.Introduccion(_suma);
        traza = new CallStackTracer();
        TraceRenderer.Mostrar(traza, "Suma([3, 1, 4, 1, 5])", _suma.Recursivo(arreglo, traza), VistaTraza.Tabla);

        PantallasEjercicios.Introduccion(_busqueda);
        traza = new CallStackTracer();
        TraceRenderer.Mostrar(traza, "Buscar([3, 1, 4, 1, 5], x=4)", _busqueda.Recursivo(arreglo, 4, traza), VistaTraza.Arbol);

        EjecutarSuite();
    }

    private void Ejecutar(Opcion opcion)
    {
        switch (opcion)
        {
            case Opcion.Factorial: _pantallas.MostrarFactorial(); break;
            case Opcion.Fibonacci: _pantallas.MostrarFibonacci(); break;
            case Opcion.TorresHanoi: _pantallas.MostrarTorresHanoi(); break;
            case Opcion.SumaArreglo: _pantallas.MostrarSumaArreglo(); break;
            case Opcion.BusquedaLineal: _pantallas.MostrarBusquedaLineal(); break;
            case Opcion.Suite: EjecutarSuite(); break;
        }
    }

    private static void Encabezado()
    {
        AnsiConsole.Write(new FigletText("Recursividad").Centered().Color(Color.DeepSkyBlue1));
        AnsiConsole.Write(new Rule($"[bold {Acento}]Tarea 2.2 · Catálogo Recursivo[/] [{Tenue}]· Iterativo vs. Recursivo · .NET {Environment.Version}[/]"));
        AnsiConsole.WriteLine();
    }

    private static string Etiqueta(Opcion opcion) => opcion switch
    {
        Opcion.Factorial => "🔢  Factorial",
        Opcion.Fibonacci => "🌀  Fibonacci",
        Opcion.TorresHanoi => "🗼  Torres de Hanói",
        Opcion.SumaArreglo => "➕  Suma de arreglo",
        Opcion.BusquedaLineal => "🔍  Búsqueda lineal",
        Opcion.Suite => $"[{Acento}]📊  Suite completa de benchmarking[/]",
        _ => $"[{Tenue}]🚪  Salir[/]"
    };
}
