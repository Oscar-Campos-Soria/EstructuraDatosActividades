using System;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;

namespace Tarea3_3_CasoRealEstructurasLineales.Estructuras;

/// <summary>Nodo de la pila de bitácora.</summary>
public sealed class NodoOperacion
{
    /// <summary>Crea un nodo para <paramref name="registro"/>.</summary>
    public NodoOperacion(RegistroOperacion registro) => Registro = registro;

    /// <summary>Operación registrada.</summary>
    public RegistroOperacion Registro { get; }

    /// <summary>Nodo inmediatamente debajo en la pila (operación anterior).</summary>
    public NodoOperacion? Abajo { get; set; }
}

/// <summary>
/// Pila <b>dinámica</b> (LIFO) con nodos enlazados que guarda la bitácora de despachos.
/// La cima es siempre la última operación autorizada, lo que permite:
/// <list type="bullet">
/// <item>Consultar la última operación (<see cref="VerCima"/>) en O(1).</item>
/// <item>Revertir/auditar el último despacho (<see cref="Desapilar"/>) en O(1).</item>
/// </list>
/// No tiene capacidad fija: no existe Overflow, solo Underflow al desapilar vacía.
/// </summary>
public sealed class PilaBitacoraOperaciones
{
    private NodoOperacion? _cima;

    /// <summary>Operaciones registradas.</summary>
    public int Cantidad { get; private set; }

    /// <summary>Indica si la bitácora está vacía.</summary>
    public bool EstaVacia => _cima is null;

    /// <summary>Registra una operación en la cima. O(1).</summary>
    public void Apilar(RegistroOperacion registro)
    {
        ArgumentNullException.ThrowIfNull(registro);
        _cima = new NodoOperacion(registro) { Abajo = _cima };
        Cantidad++;
    }

    /// <summary>Extrae la última operación. O(1).</summary>
    /// <exception cref="InvalidOperationException">Underflow: bitácora vacía.</exception>
    public RegistroOperacion Desapilar()
    {
        if (_cima is null)
        {
            throw new InvalidOperationException("Underflow: la bitácora está vacía.");
        }

        RegistroOperacion registro = _cima.Registro;
        _cima = _cima.Abajo;
        Cantidad--;
        return registro;
    }

    /// <summary>Última operación registrada, o <c>null</c> si no hay. O(1).</summary>
    public RegistroOperacion? VerCima() => _cima?.Registro;

    /// <summary>Copia el historial de la cima (más reciente) al fondo (más antigua). O(n).</summary>
    public RegistroOperacion[] ObtenerInstantanea()
    {
        var copia = new RegistroOperacion[Cantidad];
        int i = 0;
        for (NodoOperacion? n = _cima; n is not null; n = n.Abajo)
        {
            copia[i++] = n.Registro;
        }

        return copia;
    }
}
