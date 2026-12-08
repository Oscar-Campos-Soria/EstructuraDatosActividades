using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>Documento JSON completo: entorno + resultados.</summary>
/// <param name="Entorno">Equipo y configuración.</param>
/// <param name="Resultados">Ejecuciones.</param>
public sealed record InformeBanco(EntornoEjecucion Entorno, IReadOnlyList<ResultadoEjecucion> Resultados);

/// <summary>Exporta los resultados a CSV (cultura invariante) y JSON.</summary>
public static class Exportador
{
    /// <summary>Opciones JSON compartidas (camelCase, sangría, sin escapar acentos).</summary>
    public static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>Carpeta por defecto de resultados (<c>./resultados</c>).</summary>
    public static string CarpetaResultados => Path.Combine(Directory.GetCurrentDirectory(), "resultados");

    /// <summary>Genera el contenido CSV.</summary>
    public static string ACsv(IEnumerable<ResultadoEjecucion> resultados)
    {
        ArgumentNullException.ThrowIfNull(resultados);
        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("algoritmo_id,algoritmo,tipo,condicion,n,tiempo_reloj_ms,tiempo_cpu_ms,comparaciones,escrituras,intercambios,lecturas_disco,pasadas,profundidad_pila,repeticiones,verificado,observacion");
        foreach (ResultadoEjecucion r in resultados)
        {
            sb.Append(ci, $"{r.Id},\"{r.Algoritmo}\",{r.Tipo},{r.Condicion},{r.N},{r.TiempoRelojMs:0.###},{r.TiempoCpuMs:0.###},")
              .Append(ci, $"{r.Comparaciones},{r.Escrituras},{r.Intercambios},{r.LecturasDisco},{r.Pasadas},{r.ProfundidadPila},{r.Repeticiones},")
              .AppendLine(ci, $"{(r.Verificado ? "true" : "false")},\"{r.Observacion.Replace("\"", "'", StringComparison.Ordinal)}\"");
        }

        return sb.ToString();
    }

    /// <summary>Genera el contenido JSON.</summary>
    public static string AJson(InformeBanco informe) => JsonSerializer.Serialize(informe, OpcionesJson);

    /// <summary>Escribe <c>resultados_benchmark.csv</c> y <c>resultados_benchmark.json</c>.</summary>
    /// <returns>Rutas de ambos archivos.</returns>
    public static (string Csv, string Json) Guardar(InformeBanco informe, string? carpeta = null)
    {
        ArgumentNullException.ThrowIfNull(informe);
        carpeta ??= CarpetaResultados;
        Directory.CreateDirectory(carpeta);
        string csv = Path.Combine(carpeta, "resultados_benchmark.csv");
        string json = Path.Combine(carpeta, "resultados_benchmark.json");
        File.WriteAllText(csv, ACsv(informe.Resultados), new UTF8Encoding(false));
        File.WriteAllText(json, AJson(informe), new UTF8Encoding(false));
        return (csv, json);
    }

    /// <summary>Carga un informe JSON previo, si existe.</summary>
    public static InformeBanco? Cargar(string? carpeta = null)
    {
        string ruta = Path.Combine(carpeta ?? CarpetaResultados, "resultados_benchmark.json");
        return File.Exists(ruta) ? JsonSerializer.Deserialize<InformeBanco>(File.ReadAllText(ruta), OpcionesJson) : null;
    }
}
