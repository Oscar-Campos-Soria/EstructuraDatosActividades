using Spectre.Console;
using static Tarea2_2_CatalogoRecursivo.UI.Estilos;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Lectura validada de datos del usuario. Todos los límites protegen contra
/// <see cref="StackOverflowException"/> y desbordamientos numéricos.
/// </summary>
internal static class Entradas
{
    private const string Manual = "Escribirlo manualmente";
    private const string Aleatorio = "Generarlo aleatoriamente";

    /// <summary>Pide un entero dentro de [<paramref name="minimo"/>, <paramref name="maximo"/>].</summary>
    public static int Entero(string etiqueta, int minimo, int maximo, int porDefecto) =>
        AnsiConsole.Prompt(
            new TextPrompt<int>($"{etiqueta} [{Tenue}]({minimo}–{maximo})[/]:")
                .DefaultValue(Math.Clamp(porDefecto, minimo, maximo))
                .ValidationErrorMessage($"[{Error}]Ingresa un número entero válido.[/]")
                .Validate(valor => valor >= minimo && valor <= maximo
                    ? ValidationResult.Success()
                    : ValidationResult.Error($"[{Error}]Fuera del límite seguro ({minimo}–{maximo}).[/]")));

    /// <summary>Construye un arreglo de forma manual o aleatoria.</summary>
    public static int[] Arreglo(int longitudMaxima)
    {
        string modo = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("¿Cómo deseas construir el arreglo?")
                .AddChoices(Manual, Aleatorio));

        if (modo == Aleatorio)
        {
            int longitud = Entero("Longitud del arreglo", 1, longitudMaxima, 8);
            return Enumerable.Range(0, longitud).Select(_ => Random.Shared.Next(0, 100)).ToArray();
        }

        string texto = AnsiConsole.Prompt(
            new TextPrompt<string>("Números separados por espacio o coma:")
                .Validate(t => IntentarConvertir(t, longitudMaxima, out _)
                    ? ValidationResult.Success()
                    : ValidationResult.Error($"[{Error}]Escribe entre 1 y {longitudMaxima} enteros válidos.[/]")));

        IntentarConvertir(texto, longitudMaxima, out int[] arreglo);
        return arreglo;
    }

    /// <summary>Representación compacta de un arreglo (sin escapar).</summary>
    public static string Vista(int[] arreglo, int maximoVisible = 20) =>
        arreglo.Length <= maximoVisible
            ? $"[{string.Join(", ", arreglo)}]"
            : $"[{string.Join(", ", arreglo.Take(maximoVisible))}, …] ({arreglo.Length} elementos)";

    private static bool IntentarConvertir(string texto, int longitudMaxima, out int[] arreglo)
    {
        string[] partes = texto.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        arreglo = new int[partes.Length];

        if (partes.Length == 0 || partes.Length > longitudMaxima)
            return false;

        for (int i = 0; i < partes.Length; i++)
        {
            if (!int.TryParse(partes[i], out arreglo[i]))
                return false;
        }

        return true;
    }
}
