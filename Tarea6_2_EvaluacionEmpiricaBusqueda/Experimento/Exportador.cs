using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>Exporta los resultados a <c>resultados_busqueda.csv</c> (cultura invariante) y <c>resultados_busqueda.json</c>.</summary>
public static class Exportador
{
    /// <summary>Opciones JSON (camelCase, sangría, acentos sin escapar).</summary>
    public static readonly JsonSerializerOptions OpcionesJson = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals,
    };

    /// <summary>Carpeta por defecto: <c>./resultados</c>.</summary>
    public static string Carpeta => Path.Combine(Directory.GetCurrentDirectory(), "resultados");

    /// <summary>Contenido CSV.</summary>
    public static string ACsv(IEnumerable<ResultadoExperimento> filas)
    {
        ArgumentNullException.ThrowIfNull(filas);
        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("experimento,algoritmo_id,algoritmo,n,escenario,k,alfa_objetivo,alfa_real,capacidad,comparaciones_prom,comparaciones_max,comparaciones_min," +
                      "iteraciones_prom,iteraciones_max,comparaciones_limite_prom,teoria,metrica_teoria,ns_reloj,ns_cpu,reloj_ms,cpu_ms,repeticiones," +
                      "colisiones,redimensionamientos,longitud_max_cadena,verificado,observacion");
        foreach (ResultadoExperimento r in filas)
        {
            sb.Append(ci, $"{r.Experimento},{r.Id},\"{r.Algoritmo}\",{r.N},{r.Escenario},{r.K},{r.AlfaObjetivo:0.##},{r.AlfaReal:0.#####},{r.Capacidad},")
              .Append(ci, $"{r.ComparacionesProm:0.####},{(r.K > 0 ? r.ComparacionesMax : 0)},{(r.K > 0 ? r.ComparacionesMin : 0)},{r.IteracionesProm:0.####},{r.IteracionesMax},")
              .Append(ci, $"{r.ComparacionesLimiteProm:0.####},{(double.IsNaN(r.Teoria) ? 0 : r.Teoria):0.####},{r.MetricaTeoria},{r.NsReloj:0.##},{r.NsCpu:0.##},")
              .Append(ci, $"{r.RelojMs:0.####},{r.CpuMs:0.####},{r.Repeticiones},{r.Colisiones},{r.Redimensionamientos},{r.LongitudMaxCadena},")
              .AppendLine(ci, $"{(r.Verificado ? "true" : "false")},\"{r.Observacion.Replace("\"", "'", StringComparison.Ordinal)}\"");
        }

        return sb.ToString();
    }

    /// <summary>Contenido JSON.</summary>
    public static string AJson(InformeExperimento informe) => JsonSerializer.Serialize(informe, OpcionesJson);

    /// <summary>Escribe ambos archivos; devuelve sus rutas.</summary>
    public static (string Csv, string Json) Guardar(InformeExperimento informe, string? carpeta = null)
    {
        ArgumentNullException.ThrowIfNull(informe);
        carpeta ??= Carpeta;
        Directory.CreateDirectory(carpeta);
        string csv = Path.Combine(carpeta, "resultados_busqueda.csv");
        string json = Path.Combine(carpeta, "resultados_busqueda.json");
        File.WriteAllText(csv, ACsv(informe.Resultados), new UTF8Encoding(false));
        File.WriteAllText(json, AJson(informe), new UTF8Encoding(false));
        return (csv, json);
    }

    /// <summary>Carga el último informe guardado.</summary>
    public static InformeExperimento? Cargar(string? carpeta = null)
    {
        string ruta = Path.Combine(carpeta ?? Carpeta, "resultados_busqueda.json");
        return File.Exists(ruta) ? JsonSerializer.Deserialize<InformeExperimento>(File.ReadAllText(ruta), OpcionesJson) : null;
    }
}
