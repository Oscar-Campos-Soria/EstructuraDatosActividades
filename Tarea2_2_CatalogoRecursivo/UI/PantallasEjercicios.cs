using Spectre.Console;
using Tarea2_2_CatalogoRecursivo.Core;
using Tarea2_2_CatalogoRecursivo.Ejercicios;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Flujo interactivo de cada ejercicio: introducción → entrada validada →
/// prueba de escritorio opcional → comparativa de rendimiento.
/// </summary>
internal sealed class PantallasEjercicios(
    Factorial factorial,
    Fibonacci fibonacci,
    TorresHanoi hanoi,
    SumaArreglo suma,
    BusquedaLineal busqueda)
{
    private const string Animacion = "Animación paso a paso";
    private const string ResumenInstantaneo = "Resumen instantáneo";
    private const string SinVisualizacion = "Omitir visualización";
    private const string EnfoqueRecursivo = "Recursivo";
    private const string EnfoqueIterativo = "Iterativo";

    public void MostrarFactorial()
    {
        Introduccion(factorial);
        int n = Entradas.Entero("Valor de [bold]n[/]", 0, Factorial.MaximoN, 5);

        EjecutarPrueba(factorial, $"n = {n}", $"Factorial({n})",
            n <= Factorial.MaximoTraza, $"n ≤ {Factorial.MaximoTraza}",
            t => factorial.Recursivo(n, t), () => factorial.Iterativo(n));
    }

    public void MostrarFibonacci()
    {
        Introduccion(fibonacci);
        int n = Entradas.Entero("Valor de [bold]n[/]", 0, Fibonacci.MaximoN, 6);

        EjecutarPrueba(fibonacci, $"n = {n}", $"Fibonacci({n})",
            n <= Fibonacci.MaximoTraza, $"n ≤ {Fibonacci.MaximoTraza}",
            t => fibonacci.Recursivo(n, t), () => fibonacci.Iterativo(n));
    }

    public void MostrarTorresHanoi()
    {
        Introduccion(hanoi);
        int discos = Entradas.Entero("Número de [bold]discos[/]", 1, TorresHanoi.MaximoDiscos, 3);

        if (discos <= TorresHanoi.MaximoVisualizacion)
            VisualizarHanoi(discos);
        else
            AnsiConsole.MarkupLine($"[{Tenue}]La visualización gráfica está disponible hasta {TorresHanoi.MaximoVisualizacion} discos.[/]");

        EjecutarPrueba(hanoi, $"{discos} discos", $"Hanoi({discos}, A→C)",
            discos <= TorresHanoi.MaximoTraza, $"discos ≤ {TorresHanoi.MaximoTraza}",
            t => hanoi.Recursivo(discos, t), () => hanoi.Iterativo(discos));
    }

    public void MostrarSumaArreglo()
    {
        Introduccion(suma);
        int[] arreglo = Entradas.Arreglo(SumaArreglo.MaximoLongitud);
        AnsiConsole.MarkupLine($"[bold]Arreglo:[/] {Esc(Entradas.Vista(arreglo))}");

        EjecutarPrueba(suma, $"longitud = {arreglo.Length}", "Suma(a, i=0)",
            arreglo.Length <= SumaArreglo.MaximoTraza, $"longitud ≤ {SumaArreglo.MaximoTraza}",
            t => suma.Recursivo(arreglo, t), () => suma.Iterativo(arreglo));
    }

    public void MostrarBusquedaLineal()
    {
        Introduccion(busqueda);
        int[] arreglo = Entradas.Arreglo(BusquedaLineal.MaximoLongitud);
        AnsiConsole.MarkupLine($"[bold]Arreglo:[/] {Esc(Entradas.Vista(arreglo))}");

        int valor = Entradas.Entero("Valor a buscar [grey](por defecto el último = peor caso)[/]",
            -1_000_000, 1_000_000, arreglo[^1]);

        long indice = busqueda.Iterativo(arreglo, valor);
        AnsiConsole.MarkupLine(indice >= 0
            ? $"[{Exito}]El valor {valor} está en el índice {indice}.[/]"
            : $"[{Aviso}]El valor {valor} no está en el arreglo (−1).[/]");

        EjecutarPrueba(busqueda, $"longitud = {arreglo.Length}, x = {valor}", $"Buscar(a, x={valor}, i=0)",
            arreglo.Length <= BusquedaLineal.MaximoTraza, $"longitud ≤ {BusquedaLineal.MaximoTraza}",
            t => busqueda.Recursivo(arreglo, valor, t), () => busqueda.Iterativo(arreglo, valor));
    }

    /// <summary>Panel con la definición, casos y complejidades del ejercicio.</summary>
    public static void Introduccion(IEjercicioRecursivo ejercicio)
    {
        var grid = new Grid().AddColumn(new GridColumn().NoWrap().PadRight(3)).AddColumn();
        grid.AddRow("[bold]Definición[/]", Esc(ejercicio.Descripcion));
        grid.AddRow($"[bold {Exito}]CASO BASE[/]", $"[{Exito}]{Esc(ejercicio.CasoBase)}[/]");
        grid.AddRow($"[bold {Aviso}]CASO RECURSIVO[/]", $"[{Aviso}]{Esc(ejercicio.CasoRecursivo)}[/]");
        grid.AddRow("[bold]Big-O recursivo[/]", Esc(ejercicio.ComplejidadRecursiva));
        grid.AddRow("[bold]Big-O iterativo[/]", Esc(ejercicio.ComplejidadIterativa));

        AnsiConsole.Write(new Panel(grid)
            .Header($"[bold {Info}] {Esc(ejercicio.Nombre)} [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.DeepSkyBlue1)
            .Expand());
    }

    private void VisualizarHanoi(int discos)
    {
        string modo = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("¿Cómo deseas visualizar las torres?")
                .AddChoices(Animacion, ResumenInstantaneo, SinVisualizacion));

        if (modo == SinVisualizacion)
            return;

        string enfoque = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("¿Qué enfoque genera los movimientos?")
                .AddChoices(EnfoqueRecursivo, EnfoqueIterativo));
        bool recursivo = enfoque == EnfoqueRecursivo;

        if (modo == Animacion)
        {
            int retardo = Entradas.Entero("Retardo entre movimientos en ms", 0, 3_000, 350);
            HanoiRenderer.Animar(discos, retardo, enfoque, alMover => recursivo
                ? hanoi.Recursivo(discos, alMover: alMover)
                : hanoi.Iterativo(discos, alMover));
        }
        else
        {
            HanoiRenderer.Resumen(discos, enfoque, hanoi.ListarMovimientos(discos, recursivo));
        }

        bool mismaSecuencia = hanoi.ListarMovimientos(discos, recursivo: true)
            .SequenceEqual(hanoi.ListarMovimientos(discos, recursivo: false));
        AnsiConsole.MarkupLine(mismaSecuencia
            ? $"[{Exito}]✔ Las secuencias de movimientos recursiva e iterativa son idénticas.[/]"
            : $"[{Error}]✘ Las secuencias de movimientos difieren.[/]");
    }

    private static void EjecutarPrueba(
        IEjercicioRecursivo ejercicio,
        string entrada,
        string tituloTraza,
        bool trazaPermitida,
        string limiteTraza,
        Func<CallStackTracer?, long> recursivo,
        Func<long> iterativo)
    {
        if (trazaPermitida)
        {
            if (AnsiConsole.Confirm("¿Generar la [bold]prueba de escritorio[/] (traza del Call Stack)?"))
            {
                var traza = new CallStackTracer();
                long resultado = recursivo(traza);
                TraceRenderer.MostrarInteractivo(traza, tituloTraza, resultado);
            }
        }
        else
        {
            AnsiConsole.MarkupLine($"[{Tenue}]La prueba de escritorio se ofrece para entradas pequeñas ({Esc(limiteTraza)}).[/]");
        }

        BenchmarkResult resultadoBenchmark = AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .Start("Midiendo rendimiento iterativo vs. recursivo…",
                _ => Benchmarker.Comparar(ejercicio, entrada, recursivo, iterativo));

        BenchmarkRenderer.MostrarComparativa(resultadoBenchmark);
    }
}
