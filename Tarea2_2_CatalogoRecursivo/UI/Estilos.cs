using Spectre.Console;

namespace Tarea2_2_CatalogoRecursivo.UI;

/// <summary>
/// Colores semánticos y utilidades de formato compartidas por toda la TUI.
/// </summary>
internal static class Estilos
{
    public const string Exito = "green";
    public const string Error = "red";
    public const string Info = "deepskyblue1";
    public const string Aviso = "yellow";
    public const string Retorno = "orange1";
    public const string Acento = "mediumpurple1";
    public const string Tenue = "grey";

    /// <summary>Escapa texto para que Spectre no lo interprete como markup (p. ej. <c>a[0]</c>).</summary>
    public static string Esc(object? valor) => Markup.Escape(valor?.ToString() ?? string.Empty);

    /// <summary>Formatea un número con separador de miles y decimales fijos.</summary>
    public static string Numero(double valor, int decimales = 3) => valor.ToString($"N{decimales}");

    /// <summary>Formatea un entero con separador de miles.</summary>
    public static string Numero(long valor) => valor.ToString("N0");
}
