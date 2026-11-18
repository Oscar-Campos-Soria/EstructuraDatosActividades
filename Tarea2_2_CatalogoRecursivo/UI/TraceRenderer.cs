using Spectre.Console;
using Spectre.Console.Rendering;
using Tarea2_2_CatalogoRecursivo.Core;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>Formas de presentar la prueba de escritorio.</summary>
internal enum VistaTraza
{
    Ambas,
    Arbol,
    Tabla
}

/// <summary>
/// Dibuja la traza del <see cref="CallStackTracer"/> como árbol jerárquico
/// o como tabla paso a paso (prueba de escritorio).
/// </summary>
internal static class TraceRenderer
{
    /// <summary>Pregunta al usuario la vista deseada y la muestra.</summary>
    public static void MostrarInteractivo(CallStackTracer traza, string titulo, long resultado)
    {
        VistaTraza vista = AnsiConsole.Prompt(
            new SelectionPrompt<VistaTraza>()
                .Title("¿Cómo deseas ver la prueba de escritorio?")
                .AddChoices(Enum.GetValues<VistaTraza>())
                .UseConverter(v => v switch
                {
                    VistaTraza.Arbol => "Árbol jerárquico de llamadas",
                    VistaTraza.Tabla => "Tabla paso a paso",
                    _ => "Ambas vistas"
                }));

        Mostrar(traza, titulo, resultado, vista);
    }

    /// <summary>Muestra la traza en la vista indicada y un resumen final.</summary>
    public static void Mostrar(CallStackTracer traza, string titulo, long resultado, VistaTraza vista)
    {
        if (vista is VistaTraza.Arbol or VistaTraza.Ambas)
        {
            AnsiConsole.Write(new Panel(Arbol(traza, titulo))
                .Header($"[bold {Info}] Árbol del Call Stack [/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.DeepSkyBlue1));
        }

        if (vista is VistaTraza.Tabla or VistaTraza.Ambas)
            AnsiConsole.Write(Tabla(traza, titulo));

        AnsiConsole.Write(Resumen(traza, resultado));
    }

    /// <summary>Construye el árbol: cada PUSH abre un nodo hijo y cada POP lo cierra.</summary>
    public static IRenderable Arbol(CallStackTracer traza, string titulo)
    {
        var arbol = new Tree(new Markup($"[bold]{Esc(titulo)}[/]")).Guide(TreeGuide.Line);
        var abiertos = new Stack<TreeNode>();

        foreach (EventoTraza e in traza.Eventos)
        {
            switch (e.Fase)
            {
                case FaseTraza.Push:
                    var nodo = new Markup(
                        $"[{Info}]PUSH ▶[/] [bold]{Esc(e.Llamada)}[/] [{Tenue}](nivel {e.Profundidad})[/]");
                    abiertos.Push(abiertos.Count == 0 ? arbol.AddNode(nodo) : abiertos.Peek().AddNode(nodo));
                    break;

                case FaseTraza.CasoBase when abiertos.Count > 0:
                    abiertos.Peek().AddNode(new Markup($"[bold {Exito}]● BASE CASE[/] [{Exito}]{Esc(e.Detalle)}[/]"));
                    break;

                case FaseTraza.Accion when abiertos.Count > 0:
                    abiertos.Peek().AddNode(new Markup($"[{Aviso}]⇄ {Esc(e.Detalle)}[/]"));
                    break;

                case FaseTraza.Pop when abiertos.Count > 0:
                    abiertos.Pop().AddNode(new Markup($"[{Retorno}]POP ◀ {Esc(e.Detalle)}[/]"));
                    break;
            }
        }

        return arbol;
    }

    /// <summary>Construye la tabla paso a paso con la pila visualizada por sangría.</summary>
    public static Table Tabla(CallStackTracer traza, string titulo)
    {
        var tabla = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Grey)
            .Title($"[bold]Prueba de escritorio · {Esc(titulo)}[/]")
            .AddColumn(new TableColumn("[bold]Paso[/]").RightAligned())
            .AddColumn(new TableColumn("[bold]Fase[/]"))
            .AddColumn(new TableColumn("[bold]Nivel[/]").Centered())
            .AddColumn(new TableColumn("[bold]Call Stack[/]").NoWrap())
            .AddColumn(new TableColumn("[bold]Detalle[/]"));

        foreach (EventoTraza e in traza.Eventos)
        {
            (string fase, string color) = e.Fase switch
            {
                FaseTraza.Push => ("PUSH ▶", Info),
                FaseTraza.CasoBase => ("BASE CASE ●", Exito),
                FaseTraza.Accion => ("ACCIÓN ⇄", Aviso),
                _ => ("POP ◀", Retorno)
            };

            string guias = string.Concat(Enumerable.Repeat("│ ", Math.Max(0, e.Profundidad - 1)));
            string negrita = e.Fase == FaseTraza.CasoBase ? "bold " : string.Empty;

            tabla.AddRow(
                $"[{Tenue}]{e.Paso}[/]",
                $"[{negrita}{color}]{fase}[/]",
                e.Profundidad.ToString(),
                $"[{Tenue}]{guias}[/][{color}]{Esc(e.Llamada)}[/]",
                $"[{negrita}{color}]{Esc(e.Detalle)}[/]");
        }

        return tabla;
    }

    private static Panel Resumen(CallStackTracer traza, long resultado)
    {
        var grid = new Grid().AddColumn(new GridColumn().NoWrap()).AddColumn();
        grid.AddRow("[bold]Resultado[/]", $"[bold {Exito}]{Numero(resultado)}[/]");
        grid.AddRow("[bold]Llamadas recursivas[/]", Numero(traza.TotalLlamadas));
        grid.AddRow("[bold]Profundidad máxima[/]", traza.ProfundidadMaxima.ToString());
        grid.AddRow("[bold]Eventos registrados[/]", traza.Eventos.Count.ToString());
        if (traza.Truncado)
            grid.AddRow($"[{Aviso}]Aviso[/]", $"[{Aviso}]La traza se truncó por exceder el límite de eventos.[/]");

        return new Panel(grid)
            .Header($"[bold {Acento}] Resumen de la traza [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.MediumPurple1);
    }
}
