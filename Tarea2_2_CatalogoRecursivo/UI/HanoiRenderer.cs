using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;
using Tarea2_2_CatalogoRecursivo.Ejercicios;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Dibuja las Torres de Hanói con bloques Unicode, con discos de ancho proporcional a su tamaño.
/// </summary>
internal static class HanoiRenderer
{
    private static readonly string[] Paleta =
    [
        "red", "orange1", "yellow", "green", "springgreen2",
        "deepskyblue1", "dodgerblue1", "mediumpurple1", "magenta1", "hotpink"
    ];

    /// <summary>Renderiza el estado actual de las tres torres.</summary>
    /// <param name="estado">Estado a dibujar.</param>
    /// <param name="enfoque">Enfoque que generó los movimientos (encabezado del panel).</param>
    /// <param name="descripcion">Texto bajo las torres (movimiento actual).</param>
    public static IRenderable Renderizar(EstadoTorres estado, string enfoque, string descripcion)
    {
        int ancho = 2 * estado.Discos + 3;
        var sb = new StringBuilder();

        // Se dibuja de arriba hacia abajo; el nivel superior siempre muestra la varilla.
        for (int nivel = estado.Discos; nivel >= 0; nivel--)
        {
            foreach (char torre in EstadoTorres.Torres)
            {
                IReadOnlyList<int> discos = estado.DiscosEn(torre);
                sb.Append(nivel < discos.Count
                    ? Centrar(new string('█', 2 * discos[nivel] + 1), ancho, ColorDisco(discos[nivel]))
                    : Centrar("┃", ancho, Tenue));
                sb.Append("  ");
            }
            sb.AppendLine();
        }

        foreach (char _ in EstadoTorres.Torres)
            sb.Append($"[{Tenue}]{new string('▀', ancho)}[/]  ");
        sb.AppendLine();

        foreach (char torre in EstadoTorres.Torres)
            sb.Append(Centrar(torre.ToString(), ancho, "bold")).Append("  ");
        sb.AppendLine().AppendLine();
        sb.Append($"[{Aviso}]{Esc(descripcion)}[/]");

        return new Panel(new Markup(sb.ToString()))
            .Header($"[bold {Acento}] {Esc(enfoque)} [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.MediumPurple1);
    }

    /// <summary>
    /// Anima la solución en tiempo real: el propio algoritmo (recursivo o iterativo)
    /// invoca el callback en cada movimiento y la vista se actualiza.
    /// </summary>
    /// <param name="discos">Número de discos.</param>
    /// <param name="retardoMs">Pausa entre movimientos en milisegundos.</param>
    /// <param name="enfoque">Texto del enfoque usado (para el encabezado).</param>
    /// <param name="resolver">Algoritmo que recibe el callback de movimiento.</param>
    public static void Animar(int discos, int retardoMs, string enfoque, Func<Action<Movimiento>, long> resolver)
    {
        var estado = new EstadoTorres(discos);
        long total = (1L << discos) - 1;
        long paso = 0;

        AnsiConsole.Live(Renderizar(estado, enfoque, "Estado inicial"))
            .Start(ctx =>
            {
                ctx.Refresh();
                Thread.Sleep(retardoMs);

                resolver(m =>
                {
                    estado.Aplicar(m);
                    paso++;
                    ctx.UpdateTarget(Renderizar(estado, enfoque,
                        $"Movimiento {paso}/{total}: disco {m.Disco} {m.Origen} → {m.Destino}"));
                    Thread.Sleep(retardoMs);
                });
            });

        MostrarConclusion(estado, paso);
    }

    /// <summary>Muestra estado inicial, lista de movimientos y estado final sin animación.</summary>
    public static void Resumen(int discos, string enfoque, IReadOnlyList<Movimiento> movimientos)
    {
        var estado = new EstadoTorres(discos);
        AnsiConsole.Write(Renderizar(estado, enfoque, "Estado inicial"));

        var celdas = movimientos.Select((m, i) =>
            new Markup($"[{Tenue}]{i + 1,3}.[/] [{ColorDisco(m.Disco)}]disco {m.Disco}[/] {m.Origen}→{m.Destino}"));
        AnsiConsole.Write(new Panel(new Columns(celdas))
            .Header($"[bold] {movimientos.Count} movimientos [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey));

        foreach (Movimiento m in movimientos)
            estado.Aplicar(m);

        AnsiConsole.Write(Renderizar(estado, enfoque, "Estado final"));
        MostrarConclusion(estado, movimientos.Count);
    }

    private static void MostrarConclusion(EstadoTorres estado, long movimientos) =>
        AnsiConsole.MarkupLine(estado.Resuelto
            ? $"[bold {Exito}]✔ Torre trasladada a C en {Numero(movimientos)} movimientos (2^{estado.Discos} − 1).[/]"
            : $"[bold {Error}]✘ La torre no quedó resuelta.[/]");

    private static string ColorDisco(int disco) => Paleta[(disco - 1) % Paleta.Length];

    private static string Centrar(string texto, int ancho, string estilo)
    {
        int izquierda = (ancho - texto.Length) / 2;
        int derecha = ancho - texto.Length - izquierda;
        return $"{new string(' ', izquierda)}[{estilo}]{Esc(texto)}[/]{new string(' ', derecha)}";
    }
}
