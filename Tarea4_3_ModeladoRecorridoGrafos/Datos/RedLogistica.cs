using Tarea4_3_ModeladoRecorridoGrafos.Grafos;

namespace Tarea4_3_ModeladoRecorridoGrafos.Datos;

/// <summary>
/// Red de distribución logística del noreste y centro-norte de México: 10 centros y 16 tramos
/// carreteros bidireccionales.
/// <para>Las distancias son <b>aproximadas</b> por carretera, redondeadas a múltiplos de 5 km y con
/// fines académicos. El tiempo estimado se calcula con una velocidad promedio de tractocamión de
/// <see cref="VelocidadPromedioKmH"/> km/h.</para>
/// </summary>
public static class RedLogistica
{
    /// <summary>Velocidad promedio supuesta para estimar tiempos de traslado.</summary>
    public const double VelocidadPromedioKmH = 80;

    /// <summary>(Nombre, Clave) de cada centro, en orden de índice.</summary>
    public static readonly (string Nombre, string Clave)[] Ciudades =
    [
        ("Monclova", "MCV"),
        ("Sabinas", "SAB"),
        ("Piedras Negras", "PNG"),
        ("Nuevo Laredo", "NLD"),
        ("Monterrey", "MTY"),
        ("Saltillo", "SAL"),
        ("Torreón", "TRC"),
        ("Zacatecas", "ZAC"),
        ("San Luis Potosí", "SLP"),
        ("Matehuala", "MAT"),
    ];

    /// <summary>Tramos carreteros (clave, clave, km).</summary>
    public static readonly (string A, string B, double Km, string Via)[] Tramos =
    [
        ("MCV", "SAB", 115, "Fed. 57"),
        ("SAB", "PNG", 130, "Fed. 57"),
        ("SAB", "NLD", 225, "Carr. Sabinas–Colombia"),
        ("PNG", "NLD", 205, "Fed. 2"),
        ("MCV", "MTY", 195, "Fed. 53"),
        ("MCV", "SAL", 190, "Fed. 57"),
        ("MCV", "TRC", 340, "Fed. 30 / 40"),
        ("NLD", "MTY", 225, "Fed. 85D"),
        ("MTY", "SAL", 85, "Fed. 40D"),
        ("SAL", "TRC", 275, "Fed. 40D"),
        ("SAL", "MAT", 260, "Fed. 57"),
        ("SAL", "ZAC", 370, "Fed. 54"),
        ("TRC", "ZAC", 390, "Fed. 49"),
        ("MAT", "SLP", 190, "Fed. 57"),
        ("ZAC", "SLP", 190, "Fed. 49"),
        ("MTY", "MAT", 330, "Fed. 85 / 58 / 61 vía Linares (alterna)"),
    ];

    /// <summary>Construye el grafo no dirigido de la red.</summary>
    public static GrafoPonderado Construir()
    {
        var g = new GrafoPonderado(dirigido: false);
        foreach ((string nombre, string clave) in Ciudades)
        {
            g.AgregarVertice(nombre, clave);
        }

        foreach ((string a, string b, double km, _) in Tramos)
        {
            g.AgregarArista(a, b, km);
        }

        return g;
    }

    /// <summary>Tiempo estimado (h:mm) para recorrer <paramref name="km"/>.</summary>
    public static string Tiempo(double km)
    {
        var t = TimeSpan.FromHours(km / VelocidadPromedioKmH);
        return $"{(int)t.TotalHours}:{t.Minutes:00} h";
    }

    /// <summary>
    /// Mapa topológico en ASCII con una disposición aproximadamente geográfica (norte arriba).
    /// </summary>
    public const string MapaAscii = """
                                     ┌────────────────────┐
                                     │ PIEDRAS NEGRAS PNG │
                                     └──┬──────────────┬──┘
                                    130 │              │ 205
                            ┌───────────┴─┐        ┌───┴──────────────┐
                            │ SABINAS SAB ├──225───┤ NUEVO LAREDO NLD │
                            └──────┬──────┘        └────────┬─────────┘
                               115 │                        │ 225
        ┌─────────────┐     ┌──────┴───────┐       ┌────────┴──────┐
        │ TORREÓN TRC ├─340─┤ MONCLOVA MCV ├──195──┤ MONTERREY MTY │
        └──┬───────┬──┘     └──────┬───────┘       └──┬─────────┬──┘
           │       │           190 │                  │ 85      │
           │       │        ┌──────┴───────┐          │         │
           │       └──275───┤ SALTILLO SAL ├──────────┘         │ 330
           │ 390            └──┬────────┬──┘                    │
           │               370 │        │ 260                   │
        ┌──┴────────────┐      │    ┌───┴───────────┐           │
        │ ZACATECAS ZAC ├──────┘    │ MATEHUALA MAT ├───────────┘
        └──────┬────────┘           └───────┬───────┘
           190 │                            │ 190
               │    ┌─────────────────────┐ │
               └────┤ SAN LUIS POTOSÍ SLP ├─┘
                    └─────────────────────┘
        """;
}
