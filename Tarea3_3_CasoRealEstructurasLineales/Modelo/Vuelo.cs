using System;

namespace Tarea3_3_CasoRealEstructurasLineales.Modelo;

/// <summary>Solicitud de operación (aterrizaje o despegue) de un vuelo ante la torre de control.</summary>
public sealed class Vuelo
{
    /// <summary>Crea un vuelo validando sus datos mínimos.</summary>
    /// <exception cref="ArgumentException">Si el código o la aerolínea están vacíos.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si la prioridad no está entre 1 y 4.</exception>
    public Vuelo(string codigo, string aerolinea, TipoOperacion tipo, NivelPrioridad prioridad,
                 string ruta, string motivo, TimeOnly horaSolicitud)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        ArgumentException.ThrowIfNullOrWhiteSpace(aerolinea);
        if (!Enum.IsDefined(prioridad))
        {
            throw new ArgumentOutOfRangeException(nameof(prioridad), prioridad, "La prioridad debe estar entre 1 (Emergencia) y 4 (Carga/Privada).");
        }

        if (!Enum.IsDefined(tipo))
        {
            throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de operación inválido.");
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Aerolinea = aerolinea.Trim();
        Tipo = tipo;
        Prioridad = prioridad;
        Ruta = string.IsNullOrWhiteSpace(ruta) ? "—" : ruta.Trim();
        Motivo = string.IsNullOrWhiteSpace(motivo) ? "—" : motivo.Trim();
        HoraSolicitud = horaSolicitud;
    }

    /// <summary>Código OACI/IATA del vuelo o matrícula (ej. <c>AM401</c>, <c>XA-ABC</c>). Único en la cola.</summary>
    public string Codigo { get; }

    /// <summary>Aerolínea u operador.</summary>
    public string Aerolinea { get; }

    /// <summary>Aterrizaje o despegue.</summary>
    public TipoOperacion Tipo { get; }

    /// <summary>Nivel de prioridad (1 = máxima).</summary>
    public NivelPrioridad Prioridad { get; }

    /// <summary>Origen → destino.</summary>
    public string Ruta { get; }

    /// <summary>Justificación de la prioridad (obligatoria de facto en emergencias).</summary>
    public string Motivo { get; }

    /// <summary>Hora (simulada) en que el vuelo pidió turno a la torre.</summary>
    public TimeOnly HoraSolicitud { get; }

    /// <summary>
    /// Número de llegada a la cola, asignado por <c>ColaPrioridadVuelos</c>. Documenta el
    /// desempate FIFO entre vuelos de la misma prioridad.
    /// </summary>
    public long Secuencia { get; internal set; }

    /// <inheritdoc />
    public override string ToString() => $"{Codigo} ({Prioridad.Etiqueta()}, {Tipo.Etiqueta()})";
}
