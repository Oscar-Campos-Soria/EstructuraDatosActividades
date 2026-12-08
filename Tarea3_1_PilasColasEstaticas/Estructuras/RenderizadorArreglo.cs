using System;
using System.Text;

namespace Tarea3_1_PilasColasEstaticas.Estructuras;

/// <summary>
/// Dibuja en texto el arreglo interno de una estructura estática: índices, contenido
/// de cada casilla (<c>·</c> = libre) y la posición de los punteros (top, front, rear).
/// Solo usa arreglos y <see cref="StringBuilder"/>; ninguna colección genérica.
/// </summary>
public static class RenderizadorArreglo
{
    /// <summary>Símbolo que representa una casilla libre / no ocupada.</summary>
    public const string Libre = "·";

    /// <summary>
    /// Construye la representación del arreglo.
    /// </summary>
    /// <param name="celdas">Texto de cada casilla (ya formateado). <c>null</c> = libre.</param>
    /// <param name="etiquetasPunteros">
    /// Para cada índice, las etiquetas de los punteros que apuntan ahí
    /// (por ejemplo <c>"top"</c> o <c>"F/R"</c>); cadena vacía si ninguno.
    /// </param>
    /// <returns>Bloque de texto multilínea listo para imprimir.</returns>
    public static string Dibujar(string?[] celdas, string[] etiquetasPunteros)
    {
        ArgumentNullException.ThrowIfNull(celdas);
        ArgumentNullException.ThrowIfNull(etiquetasPunteros);

        // Ancho de columna: el valor/etiqueta más largo, con un mínimo de 5 caracteres.
        int ancho = 5;
        for (int i = 0; i < celdas.Length; i++)
        {
            ancho = Math.Max(ancho, (celdas[i]?.Length ?? 1) + 2);
            ancho = Math.Max(ancho, etiquetasPunteros[i].Length + 2);
            ancho = Math.Max(ancho, $"[{i}]".Length + 2);
        }

        var indices = new StringBuilder("   Índice  │");
        var borde = new StringBuilder("           ├");
        var valores = new StringBuilder("   Dato    │");
        var flechas = new StringBuilder("   Puntero  ");
        var punteros = new StringBuilder("            ");

        for (int i = 0; i < celdas.Length; i++)
        {
            indices.Append(Centrar($"[{i}]", ancho)).Append('│');
            borde.Append(new string('─', ancho)).Append(i == celdas.Length - 1 ? '┤' : '┼');
            valores.Append(Centrar(celdas[i] ?? Libre, ancho)).Append('│');
            string etiqueta = etiquetasPunteros[i];
            flechas.Append(Centrar(etiqueta.Length == 0 ? "" : "▲", ancho)).Append(' ');
            punteros.Append(Centrar(etiqueta, ancho)).Append(' ');
        }

        return new StringBuilder()
            .AppendLine(indices.ToString())
            .AppendLine(borde.ToString())
            .AppendLine(valores.ToString())
            .AppendLine(flechas.ToString().TrimEnd())
            .Append(punteros.ToString().TrimEnd())
            .ToString();
    }

    /// <summary>
    /// Agrega <paramref name="etiqueta"/> a la posición <paramref name="indice"/> del arreglo de
    /// etiquetas (separando con '/' si ya había otra), ignorando índices fuera de rango.
    /// </summary>
    public static void Marcar(string[] etiquetas, int indice, string etiqueta)
    {
        ArgumentNullException.ThrowIfNull(etiquetas);
        if (indice < 0 || indice >= etiquetas.Length)
        {
            return;
        }

        etiquetas[indice] = etiquetas[indice].Length == 0 ? etiqueta : etiquetas[indice] + "/" + etiqueta;
    }

    /// <summary>Crea un arreglo de etiquetas vacías del tamaño indicado.</summary>
    public static string[] EtiquetasVacias(int capacidad)
    {
        var etiquetas = new string[capacidad];
        for (int i = 0; i < capacidad; i++)
        {
            etiquetas[i] = string.Empty;
        }

        return etiquetas;
    }

    private static string Centrar(string texto, int ancho)
    {
        int relleno = ancho - texto.Length;
        if (relleno <= 0)
        {
            return texto;
        }

        int izquierda = relleno / 2;
        return new string(' ', izquierda) + texto + new string(' ', relleno - izquierda);
    }
}
