using Spectre.Console;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>Menú interactivo y modos no interactivos (--analisis, --demo).</summary>
public static class MenuPrincipal
{
    private const string OpcionAnimar = "1. Resolver y animar laberinto paso a paso";
    private const string OpcionAnalisis = "2. Estudio de comportamiento por profundidades de llamada";
    private const string OpcionEstres = "3. Prueba de estrés personalizada";
    private const string OpcionSalir = "4. Salir";

    /// <summary>
    /// Semilla del modo --demo: en 15x15 produce 20 retrocesos y una ruta de 73 celdas,
    /// ideal para que el backtracking sea visible en el video.
    /// </summary>
    private const int SemillaDemo = 544;

    /// <summary>Encabezado de la aplicación.</summary>
    public static void Banner()
    {
        AnsiConsole.Write(new FigletText("Laberinto").Color(Color.DeepSkyBlue1));
        AnsiConsole.MarkupLine("[bold]Tarea 2.3[/] · Casos recursivos y análisis de profundidad de llamada");
        AnsiConsole.MarkupLine("[grey]Recursive Backtracker (generación) + Backtracking recursivo (resolución) · .NET + Spectre.Console[/]");
        AnsiConsole.WriteLine();
    }

    /// <summary>Bucle del menú interactivo.</summary>
    public static void Ejecutar()
    {
        while (true)
        {
            AnsiConsole.Clear();
            Banner();

            string opcion = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]¿Qué deseas hacer?[/]")
                    .HighlightStyle(Style.Parse("bold deepskyblue1"))
                    .AddChoices(OpcionAnimar, OpcionAnalisis, OpcionEstres, OpcionSalir));

            AnsiConsole.WriteLine();
            switch (opcion)
            {
                case OpcionAnimar:
                    MenuAnimacion();
                    break;
                case OpcionAnalisis:
                    VistaAnalisis.EjecutarYMostrar();
                    break;
                case OpcionEstres:
                    MenuEstres();
                    break;
                default:
                    AnsiConsole.MarkupLine("[grey]Hasta luego.[/]");
                    return;
            }

            AnsiConsole.WriteLine();
            AnsiConsole.Prompt(new TextPrompt<string>("[grey]Presiona Enter para volver al menú…[/]").AllowEmpty());
        }
    }

    /// <summary>Modo --demo: animación 15x15 seguida del estudio completo, sin interacción.</summary>
    public static void Demo()
    {
        Banner();
        AnimadorLaberinto.Ejecutar(lado: 15, retardoMs: 40, semilla: SemillaDemo);
        AnsiConsole.WriteLine();
        Thread.Sleep(1500);
        VistaAnalisis.EjecutarYMostrar();
    }

    private static void MenuAnimacion()
    {
        string tamaño = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Tamaño del laberinto:")
                .AddChoices("15x15", "21x21", "31x31", "Personalizado"));

        int lado = tamaño switch
        {
            "15x15" => 15,
            "21x21" => 21,
            "31x31" => 31,
            _ => AnsiConsole.Prompt(new TextPrompt<int>("Lado N (impar, 5–41):")
                    .DefaultValue(25)
                    .Validate(n => n is >= 5 and <= 41 ? ValidationResult.Success() : ValidationResult.Error("[red]Debe estar entre 5 y 41[/]"))),
        };

        string velocidad = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Velocidad de animación:")
                .AddChoices("Rápida (5 ms)", "Normal (25 ms)", "Lenta (80 ms)", "Personalizada"));

        int retardo = velocidad switch
        {
            "Rápida (5 ms)" => 5,
            "Normal (25 ms)" => 25,
            "Lenta (80 ms)" => 80,
            _ => AnsiConsole.Prompt(new TextPrompt<int>("Retardo por paso (ms, 0–1000):")
                    .DefaultValue(40)
                    .Validate(n => n is >= 0 and <= 1000 ? ValidationResult.Success() : ValidationResult.Error("[red]Fuera de rango[/]"))),
        };

        int? semilla = PedirSemilla();
        AnsiConsole.WriteLine();
        AnimadorLaberinto.Ejecutar(lado, retardo, semilla);
    }

    private static void MenuEstres()
    {
        static ValidationResult ValidarLado(int n) =>
            n is >= 5 and <= PruebaEstres.LadoMaximo
                ? ValidationResult.Success()
                : ValidationResult.Error($"[red]Debe estar entre 5 y {PruebaEstres.LadoMaximo}[/]");

        int filas = AnsiConsole.Prompt(new TextPrompt<int>("Filas N (se ajusta a impar):").DefaultValue(301).Validate(ValidarLado));
        int columnas = AnsiConsole.Prompt(new TextPrompt<int>("Columnas M (se ajusta a impar):").DefaultValue(filas).Validate(ValidarLado));
        int? semilla = PedirSemilla();
        AnsiConsole.WriteLine();
        PruebaEstres.Ejecutar(filas, columnas, semilla);
    }

    private static int? PedirSemilla()
    {
        int s = AnsiConsole.Prompt(new TextPrompt<int>("Semilla ([grey]0 = aleatoria[/]):")
            .DefaultValue(0)
            .Validate(n => n >= 0 ? ValidationResult.Success() : ValidationResult.Error("[red]Debe ser ≥ 0[/]")));
        return s == 0 ? null : s;
    }
}
