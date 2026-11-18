using System.Text;
using Spectre.Console;
using Spectre.Console.Rendering;
using Tarea2_3_LaberintoBacktracking.Core;

namespace Tarea2_3_LaberintoBacktracking.UI;

/// <summary>
/// Convierte un <see cref="Laberinto"/> en markup de Spectre.Console. Cada celda ocupa
/// DOS columnas de terminal (las fuentes monoespaciadas son ~2:1 alto/ancho), por lo que
/// el laberinto se ve cuadrado. Las corridas de celdas con el mismo estilo se agrupan
/// en una sola etiqueta de markup para minimizar el costo de render por cuadro.
/// </summary>
public static class RenderizadorLaberinto
{
    /// <summary>Estilo de muros (gris oscuro azulado).</summary>
    public const string EstiloMuro = "#3b4f7a";

    /// <summary>Estilo de la ruta activa (marcos vivos en la pila).</summary>
    public const string EstiloRutaActiva = "darkorange";

    /// <summary>Estilo de celdas descartadas por backtracking.</summary>
    public const string EstiloDescartada = "dim yellow";

    /// <summary>Estilo de la ruta solución.</summary>
    public const string EstiloSolucion = "bold lime";

    private const string EstiloEntrada = "bold black on aqua";
    private const string EstiloSalida = "bold black on fuchsia";
    private const string EstiloCabezaAvance = "bold deepskyblue1";
    private const string EstiloCabezaRetroceso = "bold red";

    /// <summary>Construye el renderizable del laberinto, resaltando opcionalmente la celda del evento actual.</summary>
    public static IRenderable Construir(Laberinto laberinto, EventoPaso? cabeza = null) =>
        new Markup(ConstruirMarkup(laberinto, cabeza));

    /// <summary>Genera la cadena de markup del laberinto.</summary>
    public static string ConstruirMarkup(Laberinto laberinto, EventoPaso? cabeza = null)
    {
        var sb = new StringBuilder(laberinto.Filas * ((laberinto.Columnas * 2) + 16));

        for (int f = 0; f < laberinto.Filas; f++)
        {
            string? estiloCorrida = null;
            var corrida = new StringBuilder();

            for (int c = 0; c < laberinto.Columnas; c++)
            {
                (string estilo, string texto) = Token(laberinto, f, c, cabeza);
                if (estilo != estiloCorrida)
                {
                    Volcar(sb, estiloCorrida, corrida);
                    estiloCorrida = estilo;
                }

                corrida.Append(texto);
            }

            Volcar(sb, estiloCorrida, corrida);
            if (f < laberinto.Filas - 1)
            {
                sb.Append('\n');
            }
        }

        return sb.ToString();
    }

    /// <summary>Leyenda de colores.</summary>
    public static IRenderable Leyenda() => new Markup(
        $"[{EstiloMuro}]██[/] Muro   " +
        "[[  ]] Pasillo   " +
        $"[{EstiloRutaActiva}]▒▒[/] Ruta activa (pila)   " +
        $"[{EstiloDescartada}]··[/] Backtrack   " +
        $"[{EstiloSolucion}]██[/] Solución\n" +
        $"[{EstiloCabezaAvance}]██[/] Cabeza (push)   " +
        $"[{EstiloCabezaRetroceso}]██[/] Retroceso (pop)   " +
        $"[{EstiloEntrada}]EE[/] Entrada   [{EstiloSalida}]SS[/] Salida");

    private static (string Estilo, string Texto) Token(Laberinto lab, int f, int c, EventoPaso? cabeza)
    {
        if (f == lab.EntradaFila && c == lab.EntradaColumna)
        {
            return (EstiloEntrada, "EE");
        }

        if (f == lab.SalidaFila && c == lab.SalidaColumna)
        {
            return (EstiloSalida, "SS");
        }

        if (cabeza is { } ev && ev.Fila == f && ev.Columna == c)
        {
            return ev.Tipo switch
            {
                TipoPaso.Retroceso => (EstiloCabezaRetroceso, "██"),
                TipoPaso.Solucion => (EstiloSolucion, "██"),
                _ => (EstiloCabezaAvance, "██"),
            };
        }

        return lab[f, c] switch
        {
            Celda.Muro => (EstiloMuro, "██"),
            Celda.RutaActiva => (EstiloRutaActiva, "▒▒"),
            Celda.Descartada => (EstiloDescartada, "··"),
            Celda.Solucion => (EstiloSolucion, "██"),
            _ => (string.Empty, "  "),
        };
    }

    private static void Volcar(StringBuilder destino, string? estilo, StringBuilder corrida)
    {
        if (corrida.Length == 0)
        {
            return;
        }

        if (string.IsNullOrEmpty(estilo))
        {
            destino.Append(corrida);
        }
        else
        {
            destino.Append('[').Append(estilo).Append(']').Append(corrida).Append("[/]");
        }

        corrida.Clear();
    }
}
