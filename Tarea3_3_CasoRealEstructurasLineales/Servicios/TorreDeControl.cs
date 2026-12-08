using System;
using Tarea3_3_CasoRealEstructurasLineales.Estructuras;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;

namespace Tarea3_3_CasoRealEstructurasLineales.Servicios;

/// <summary>Resultado de una operación de la torre: éxito/fracaso y mensaje para el operador.</summary>
/// <param name="Exito">Indica si la operación se realizó.</param>
/// <param name="Mensaje">Descripción para mostrar en consola.</param>
public readonly record struct Resultado(bool Exito, string Mensaje);

/// <summary>
/// Lógica de despacho de la torre de control. Combina:
/// <list type="bullet">
/// <item><see cref="ColaPrioridadVuelos"/>: vuelos <b>pendientes</b>, siempre ordenados por urgencia.</item>
/// <item><see cref="PilaBitacoraOperaciones"/>: vuelos <b>ya despachados</b>, la última operación en la cima.</item>
/// </list>
/// Usa un reloj simulado (inicia 08:00) para que las corridas sean deterministas.
/// </summary>
public sealed class TorreDeControl
{
    /// <summary>Minutos de ocupación de pista por operación (separación mínima simulada).</summary>
    public const int MinutosPorOperacion = 2;

    /// <summary>Pista asignada a los aterrizajes.</summary>
    public const string PistaAterrizajes = "27L";

    /// <summary>Pista asignada a los despegues.</summary>
    public const string PistaDespegues = "27R";

    private int _folio;

    /// <summary>Crea la torre con el reloj simulado en <paramref name="horaInicial"/> (08:00 por defecto).</summary>
    public TorreDeControl(TimeOnly? horaInicial = null) => Reloj = horaInicial ?? new TimeOnly(8, 0);

    /// <summary>Vuelos en espera.</summary>
    public ColaPrioridadVuelos Cola { get; } = new();

    /// <summary>Historial de despachos.</summary>
    public PilaBitacoraOperaciones Bitacora { get; } = new();

    /// <summary>Hora simulada actual.</summary>
    public TimeOnly Reloj { get; private set; }

    /// <summary>Adelanta el reloj simulado.</summary>
    public void AvanzarReloj(int minutos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minutos);
        Reloj = Reloj.AddMinutes(minutos);
    }

    /// <summary>
    /// Registra una solicitud de operación. Rechaza códigos vacíos, duplicados en la cola o
    /// prioridades fuera de 1-4.
    /// </summary>
    public Resultado RegistrarVuelo(string codigo, string aerolinea, TipoOperacion tipo, int prioridad,
                                    string ruta = "", string motivo = "")
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return new(false, "Rechazado: el código de vuelo no puede estar vacío.");
        }

        if (prioridad is < 1 or > 4)
        {
            return new(false, $"Rechazado: prioridad {prioridad} inválida (use 1-Emergencia, 2-Retraso crítico, 3-Regular, 4-Carga/Privada).");
        }

        if (Cola.BuscarPorCodigo(codigo) is not null)
        {
            return new(false, $"Rechazado: el vuelo {codigo.Trim().ToUpperInvariant()} ya está en la cola de espera.");
        }

        try
        {
            var vuelo = new Vuelo(codigo, aerolinea, tipo, (NivelPrioridad)prioridad, ruta, motivo, Reloj);
            Cola.Encolar(vuelo);
            int posicion = Array.IndexOf(Cola.ObtenerInstantanea(), vuelo) + 1;
            return new(true, $"{Reloj:HH\\:mm} Registrado {vuelo} → posición {posicion} de {Cola.Cantidad} en la cola.");
        }
        catch (ArgumentException ex)
        {
            return new(false, "Rechazado: " + ex.Message);
        }
    }

    /// <summary>
    /// Autoriza el vuelo de mayor prioridad: lo extrae de la cola (O(1)), asigna pista, lo
    /// apila en la bitácora (O(1)) y avanza el reloj.
    /// </summary>
    public Resultado DespacharSiguiente()
    {
        if (!Cola.TryDesencolar(out Vuelo? vuelo) || vuelo is null)
        {
            return new(false, "No hay vuelos en espera: nada que despachar (cola vacía).");
        }

        string pista = vuelo.Tipo == TipoOperacion.Aterrizaje ? PistaAterrizajes : PistaDespegues;
        var registro = new RegistroOperacion(++_folio, vuelo, pista, Reloj);
        Bitacora.Apilar(registro);
        AvanzarReloj(MinutosPorOperacion);

        string verbo = vuelo.Tipo == TipoOperacion.Aterrizaje ? "autorizado a ATERRIZAR" : "autorizado a DESPEGAR";
        return new(true, $"OP-{registro.NumeroOperacion:000} {registro.HoraDespacho:HH\\:mm} {vuelo.Codigo} [{vuelo.Prioridad.Etiqueta()}] " +
                         $"{verbo} en pista {pista} (esperó {registro.EsperaMinutos} min).");
    }

    /// <summary>Consulta la última operación sin modificar la bitácora (auditoría). O(1).</summary>
    public RegistroOperacion? UltimaOperacion() => Bitacora.VerCima();

    /// <summary>
    /// Revierte el último despacho (p. ej. aproximación frustrada / <i>go-around</i> o despegue
    /// abortado): lo saca de la bitácora (Pop) y devuelve el vuelo al frente de su grupo de prioridad.
    /// </summary>
    public Resultado RevertirUltimoDespacho()
    {
        RegistroOperacion? ultimo = Bitacora.VerCima();
        if (ultimo is null)
        {
            return new(false, "No hay operaciones en la bitácora: nada que revertir (pila vacía).");
        }

        if (Cola.BuscarPorCodigo(ultimo.Vuelo.Codigo) is not null)
        {
            return new(false, $"No se puede revertir: ya existe otro vuelo {ultimo.Vuelo.Codigo} en la cola.");
        }

        Bitacora.Desapilar();
        Cola.ReinsertarAlFrenteDeSuPrioridad(ultimo.Vuelo);
        return new(true, $"Revertida OP-{ultimo.NumeroOperacion:000}: {ultimo.Vuelo.Codigo} regresa a la cola " +
                         $"al frente del grupo {ultimo.Vuelo.Prioridad.Etiqueta()} (posición " +
                         $"{Array.IndexOf(Cola.ObtenerInstantanea(), ultimo.Vuelo) + 1}).");
    }
}
