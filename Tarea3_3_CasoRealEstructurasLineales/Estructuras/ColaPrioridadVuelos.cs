using System;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;

namespace Tarea3_3_CasoRealEstructurasLineales.Estructuras;

/// <summary>Nodo simplemente enlazado de la cola de prioridad.</summary>
public sealed class NodoVuelo
{
    /// <summary>Crea un nodo para <paramref name="vuelo"/>.</summary>
    public NodoVuelo(Vuelo vuelo) => Vuelo = vuelo;

    /// <summary>Dato del nodo.</summary>
    public Vuelo Vuelo { get; }

    /// <summary>Siguiente nodo (menor o igual prioridad); <c>null</c> al final.</summary>
    public NodoVuelo? Siguiente { get; set; }
}

/// <summary>
/// Cola de prioridad <b>dinámica</b> implementada con una lista simplemente enlazada
/// <b>ordenada</b> por <see cref="NivelPrioridad"/> (1 → 4). El nodo de mayor prioridad está
/// siempre en <c>_frente</c>.
/// <list type="bullet">
/// <item><see cref="Encolar"/>: O(n) — recorre hasta el último nodo con prioridad ≤ la nueva (inserción estable).</item>
/// <item><see cref="Desencolar"/> y <see cref="VerSiguiente"/>: O(1) — siempre es el frente.</item>
/// <item>Espacio: O(n), un nodo por vuelo en espera; sin capacidad máxima.</item>
/// </list>
/// <b>Estabilidad (FIFO dentro de la misma prioridad):</b> un vuelo nuevo se inserta <i>después</i> de
/// todos los de su mismo nivel, así que dos vuelos regulares salen en orden de llegada.
/// </summary>
/// <remarks>No usa <c>System.Collections.Generic.PriorityQueue</c> ni ninguna otra colección.</remarks>
public sealed class ColaPrioridadVuelos
{
    private NodoVuelo? _frente;
    private long _siguienteSecuencia = 1;

    /// <summary>Vuelos en espera.</summary>
    public int Cantidad { get; private set; }

    /// <summary>Indica si no hay vuelos en espera.</summary>
    public bool EstaVacia => _frente is null;

    /// <summary>Inserta el vuelo en su posición según prioridad (estable). O(n).</summary>
    /// <exception cref="ArgumentNullException">Si <paramref name="vuelo"/> es <c>null</c>.</exception>
    public void Encolar(Vuelo vuelo)
    {
        ArgumentNullException.ThrowIfNull(vuelo);
        vuelo.Secuencia = _siguienteSecuencia++;
        var nuevo = new NodoVuelo(vuelo);

        // Caso 1: cola vacía o el nuevo tiene ESTRICTAMENTE más prioridad que el frente.
        if (_frente is null || vuelo.Prioridad < _frente.Vuelo.Prioridad)
        {
            nuevo.Siguiente = _frente;
            _frente = nuevo;
        }
        else
        {
            // Caso 2: avanzar mientras el siguiente tenga prioridad <= la del nuevo
            // (los de igual prioridad que llegaron antes se quedan adelante → FIFO).
            NodoVuelo actual = _frente;
            while (actual.Siguiente is not null && actual.Siguiente.Vuelo.Prioridad <= vuelo.Prioridad)
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        Cantidad++;
    }

    /// <summary>
    /// Inserta el vuelo al <b>frente de su grupo de prioridad</b> (antes que los de su mismo nivel).
    /// Se usa al revertir un despacho: el vuelo recupera el turno que ya tenía. O(n).
    /// </summary>
    public void ReinsertarAlFrenteDeSuPrioridad(Vuelo vuelo)
    {
        ArgumentNullException.ThrowIfNull(vuelo);
        var nuevo = new NodoVuelo(vuelo);

        if (_frente is null || vuelo.Prioridad <= _frente.Vuelo.Prioridad)
        {
            nuevo.Siguiente = _frente;
            _frente = nuevo;
        }
        else
        {
            NodoVuelo actual = _frente;
            while (actual.Siguiente is not null && actual.Siguiente.Vuelo.Prioridad < vuelo.Prioridad)
            {
                actual = actual.Siguiente;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        Cantidad++;
    }

    /// <summary>Extrae el vuelo de mayor prioridad. O(1).</summary>
    /// <exception cref="InvalidOperationException">Underflow: no hay vuelos en espera.</exception>
    public Vuelo Desencolar()
    {
        if (_frente is null)
        {
            throw new InvalidOperationException("Underflow: la cola de prioridad está vacía.");
        }

        Vuelo vuelo = _frente.Vuelo;
        _frente = _frente.Siguiente;  // el nodo anterior queda inalcanzable → lo recolecta el GC
        Cantidad--;
        return vuelo;
    }

    /// <summary>Versión segura de <see cref="Desencolar"/>: no lanza excepción si está vacía.</summary>
    public bool TryDesencolar(out Vuelo? vuelo)
    {
        if (_frente is null)
        {
            vuelo = null;
            return false;
        }

        vuelo = Desencolar();
        return true;
    }

    /// <summary>Consulta el próximo vuelo a despachar sin extraerlo. O(1).</summary>
    /// <returns>El vuelo del frente o <c>null</c> si la cola está vacía.</returns>
    public Vuelo? VerSiguiente() => _frente?.Vuelo;

    /// <summary>Busca un vuelo en espera por código (sin distinguir mayúsculas). O(n).</summary>
    public Vuelo? BuscarPorCodigo(string codigo)
    {
        for (NodoVuelo? n = _frente; n is not null; n = n.Siguiente)
        {
            if (string.Equals(n.Vuelo.Codigo, codigo?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return n.Vuelo;
            }
        }

        return null;
    }

    /// <summary>Cuántos vuelos esperan con la prioridad indicada. O(n).</summary>
    public int ContarPorPrioridad(NivelPrioridad prioridad)
    {
        int total = 0;
        for (NodoVuelo? n = _frente; n is not null; n = n.Siguiente)
        {
            if (n.Vuelo.Prioridad == prioridad)
            {
                total++;
            }
        }

        return total;
    }

    /// <summary>
    /// Copia el contenido, en orden de despacho, a un arreglo nuevo (para mostrarlo sin
    /// exponer los nodos). O(n).
    /// </summary>
    public Vuelo[] ObtenerInstantanea()
    {
        var copia = new Vuelo[Cantidad];
        int i = 0;
        for (NodoVuelo? n = _frente; n is not null; n = n.Siguiente)
        {
            copia[i++] = n.Vuelo;
        }

        return copia;
    }
}
