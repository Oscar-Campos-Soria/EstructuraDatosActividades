using System;

namespace Tarea3_1_PilasColasEstaticas.Estructuras;

/// <summary>
/// Se lanza al intentar insertar (<c>Push</c>/<c>Enqueue</c>) en una estructura estática
/// cuyo arreglo interno ya no tiene posiciones disponibles (<b>Overflow</b>).
/// </summary>
public sealed class DesbordamientoException : InvalidOperationException
{
    /// <summary>Crea la excepción con un mensaje por defecto.</summary>
    public DesbordamientoException() : base("Overflow: la estructura está llena.") { }

    /// <summary>Crea la excepción con un mensaje personalizado.</summary>
    public DesbordamientoException(string mensaje) : base(mensaje) { }

    /// <summary>Crea la excepción con un mensaje y una excepción interna.</summary>
    public DesbordamientoException(string mensaje, Exception interna) : base(mensaje, interna) { }
}

/// <summary>
/// Se lanza al intentar extraer o consultar (<c>Pop</c>/<c>Dequeue</c>/<c>Peek</c>)
/// en una estructura vacía (<b>Underflow</b>).
/// </summary>
public sealed class SubdesbordamientoException : InvalidOperationException
{
    /// <summary>Crea la excepción con un mensaje por defecto.</summary>
    public SubdesbordamientoException() : base("Underflow: la estructura está vacía.") { }

    /// <summary>Crea la excepción con un mensaje personalizado.</summary>
    public SubdesbordamientoException(string mensaje) : base(mensaje) { }

    /// <summary>Crea la excepción con un mensaje y una excepción interna.</summary>
    public SubdesbordamientoException(string mensaje, Exception interna) : base(mensaje, interna) { }
}
