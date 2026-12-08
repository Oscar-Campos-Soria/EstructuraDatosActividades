namespace Tarea3_3_CasoRealEstructurasLineales.Modelo;

/// <summary>
/// Nivel de prioridad operacional. <b>Menor número = mayor prioridad</b>; la cola de
/// prioridad ordena sus nodos de forma ascendente por este valor.
/// </summary>
public enum NivelPrioridad
{
    /// <summary>1 · Emergencia declarada (MAYDAY/PAN-PAN): combustible mínimo, emergencia médica, falla técnica.</summary>
    Emergencia = 1,

    /// <summary>2 · Vuelo comercial con retraso crítico (pérdida de conexiones, límite de jornada de la tripulación).</summary>
    RetrasoCritico = 2,

    /// <summary>3 · Vuelo comercial regular en horario.</summary>
    Regular = 3,

    /// <summary>4 · Vuelo de carga o aviación general/privada.</summary>
    CargaPrivada = 4,
}

/// <summary>Tipo de operación que solicita el vuelo a la torre de control.</summary>
public enum TipoOperacion
{
    /// <summary>Aproximación y aterrizaje.</summary>
    Aterrizaje,

    /// <summary>Rodaje y despegue.</summary>
    Despegue,
}

/// <summary>Textos de presentación para las enumeraciones.</summary>
public static class TextosModelo
{
    /// <summary>Etiqueta corta de la prioridad (ancho fijo para tablas).</summary>
    public static string Etiqueta(this NivelPrioridad p) => p switch
    {
        NivelPrioridad.Emergencia => "1-EMERGENCIA",
        NivelPrioridad.RetrasoCritico => "2-RETRASO CRÍT.",
        NivelPrioridad.Regular => "3-REGULAR",
        NivelPrioridad.CargaPrivada => "4-CARGA/PRIV.",
        _ => p.ToString(),
    };

    /// <summary>Etiqueta del tipo de operación con flecha indicativa.</summary>
    public static string Etiqueta(this TipoOperacion t) => t == TipoOperacion.Aterrizaje ? "↓ ATERRIZAJE" : "↑ DESPEGUE";
}
