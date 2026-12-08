using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>Entrada del catálogo: identificador estable + ficha técnica.</summary>
/// <param name="Id">Identificador usado en CLI, API web y archivos de resultados.</param>
/// <param name="Ficha">Ficha técnica.</param>
public sealed record EntradaCatalogo(string Id, FichaAlgoritmo Ficha);

/// <summary>Registro central de los 7 algoritmos del banco.</summary>
public static class Catalogo
{
    /// <summary>Algoritmos internos por identificador.</summary>
    public static readonly IReadOnlyDictionary<string, IOrdenamientoInterno> Internos = new Dictionary<string, IOrdenamientoInterno>
    {
        ["burbuja"] = new BurbujaSort(),
        ["quicksort"] = new QuickSort(),
        ["shellsort"] = new ShellSort(SecuenciaShell.Ciura),
        ["radix"] = new RadixSort(),
    };

    /// <summary>Intercalación (requiere dos archivos ya ordenados: se prepara aparte).</summary>
    public static readonly IntercalacionExterna Intercalacion = new();

    /// <summary>Ordenamientos externos completos.</summary>
    public static readonly IReadOnlyDictionary<string, IOrdenamientoExterno> Externos = new Dictionary<string, IOrdenamientoExterno>
    {
        ["mezcla-directa"] = new MezclaDirectaExterna(),
        ["mezcla-natural"] = new MezclaNaturalExterna(),
    };

    /// <summary>Los 7 algoritmos en orden de presentación.</summary>
    public static IReadOnlyList<EntradaCatalogo> Todos { get; } =
    [
        .. Internos.Select(kv => new EntradaCatalogo(kv.Key, kv.Value.Ficha)),
        new EntradaCatalogo("intercalacion", Intercalacion.Ficha),
        .. Externos.Select(kv => new EntradaCatalogo(kv.Key, kv.Value.Ficha)),
    ];

    /// <summary>Ficha por identificador.</summary>
    public static FichaAlgoritmo Ficha(string id) => Todos.First(e => e.Id == id).Ficha;
}
