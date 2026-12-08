using System;

namespace Tarea3_3_CasoRealEstructurasLineales.UI;

/// <summary>
/// Utilidades de presentación y lectura de datos para la consola. Funciona tanto en
/// terminal interactiva como con entrada redirigida (<c>printf "..." | dotnet run</c>).
/// </summary>
public static class Consola
{
    /// <summary>Imprime un encabezado de sección enmarcado.</summary>
    public static void Titulo(string texto)
    {
        string linea = new('═', Math.Max(60, texto.Length + 4));
        Console.WriteLine();
        Color(ConsoleColor.Cyan, () =>
        {
            Console.WriteLine(linea);
            Console.WriteLine("  " + texto);
            Console.WriteLine(linea);
        });
    }

    /// <summary>Imprime un subtítulo.</summary>
    public static void Subtitulo(string texto) =>
        Color(ConsoleColor.Yellow, () => Console.WriteLine($"\n── {texto} " + new string('─', Math.Max(3, 56 - texto.Length))));

    /// <summary>Imprime la operación ejecutada.</summary>
    public static void Operacion(string texto) => Color(ConsoleColor.White, () => Console.WriteLine($"> {texto}"));

    /// <summary>Imprime un mensaje de éxito.</summary>
    public static void Exito(string texto) => Color(ConsoleColor.Green, () => Console.WriteLine($"  ✔ {texto}"));

    /// <summary>Imprime un mensaje de error controlado (Overflow/Underflow).</summary>
    public static void Error(string texto) => Color(ConsoleColor.Red, () => Console.WriteLine($"  ✘ {texto}"));

    /// <summary>Imprime una nota explicativa.</summary>
    public static void Nota(string texto) => Color(ConsoleColor.DarkGray, () => Console.WriteLine($"  ℹ {texto}"));

    /// <summary>
    /// Lee una línea. Devuelve <c>null</c> si se alcanzó el fin de la entrada (EOF),
    /// lo que permite terminar limpiamente cuando la entrada viene de un pipe.
    /// </summary>
    public static string? Leer(string mensaje)
    {
        Console.Write(mensaje);
        string? linea = Console.ReadLine();
        if (Console.IsInputRedirected && linea is not null)
        {
            Console.WriteLine(linea);  // eco para que la salida capturada muestre lo tecleado
        }

        return linea?.Trim();
    }

    /// <summary>
    /// Lee un entero en [<paramref name="min"/>, <paramref name="max"/>], repitiendo hasta que sea válido.
    /// Devuelve <c>null</c> en EOF.
    /// </summary>
    public static int? LeerEntero(string mensaje, int min, int max)
    {
        while (true)
        {
            string? texto = Leer(mensaje);
            if (texto is null)
            {
                return null;
            }

            if (int.TryParse(texto, out int valor) && valor >= min && valor <= max)
            {
                return valor;
            }

            Error($"Valor inválido. Escriba un entero entre {min} y {max}.");
        }
    }

    private static void Color(ConsoleColor color, Action accion)
    {
        Console.ForegroundColor = color;
        try
        {
            accion();
        }
        finally
        {
            Console.ResetColor();
        }
    }
}
