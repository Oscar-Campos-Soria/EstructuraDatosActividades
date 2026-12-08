using System;

namespace Tarea3_3_CasoRealEstructurasLineales.Modelo;

/// <summary>Entrada de la bitácora: un vuelo que ya fue despachado a pista.</summary>
public sealed class RegistroOperacion
{
    /// <summary>Crea el registro de un despacho.</summary>
    public RegistroOperacion(int numeroOperacion, Vuelo vuelo, string pista, TimeOnly horaDespacho)
    {
        ArgumentNullException.ThrowIfNull(vuelo);
        NumeroOperacion = numeroOperacion;
        Vuelo = vuelo;
        Pista = pista;
        HoraDespacho = horaDespacho;
    }

    /// <summary>Folio consecutivo de la operación.</summary>
    public int NumeroOperacion { get; }

    /// <summary>Vuelo despachado.</summary>
    public Vuelo Vuelo { get; }

    /// <summary>Pista asignada.</summary>
    public string Pista { get; }

    /// <summary>Hora (simulada) de autorización.</summary>
    public TimeOnly HoraDespacho { get; }

    /// <summary>Minutos transcurridos entre la solicitud y la autorización.</summary>
    public int EsperaMinutos => (int)(HoraDespacho - Vuelo.HoraSolicitud).TotalMinutes;

    /// <inheritdoc />
    public override string ToString() =>
        $"OP-{NumeroOperacion:000} {HoraDespacho:HH\\:mm} {Vuelo.Codigo} {Vuelo.Tipo.Etiqueta()} {Pista}";
}
