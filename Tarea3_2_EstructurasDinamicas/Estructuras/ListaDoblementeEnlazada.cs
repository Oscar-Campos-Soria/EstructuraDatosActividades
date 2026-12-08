using System.Collections;
using System.Text;

namespace Tarea3_2_EstructurasDinamicas.Estructuras;

/// <summary>
/// Lista doblemente enlazada implementada desde cero con <see cref="NodoDoble{T}"/>.
/// Mantiene referencias al <see cref="Primero"/> y al <see cref="Ultimo"/> nodo, por lo que
/// insertar/eliminar en cualquiera de los extremos es O(1). El acceso por posición recorre
/// desde el extremo más cercano: O(min(i, n − i)).
/// </summary>
/// <remarks>
/// Invariantes que se mantienen tras cada operación (ver <see cref="VerificarIntegridad"/>):
/// <list type="bullet">
/// <item><c>Primero.Anterior == null</c> y <c>Ultimo.Siguiente == null</c>.</item>
/// <item>Para todo nodo <c>x</c> con sucesor: <c>x.Siguiente.Anterior == x</c>.</item>
/// <item>El número de nodos alcanzables desde <c>Primero</c> y desde <c>Ultimo</c> es <c>Count</c>.</item>
/// </list>
/// </remarks>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class ListaDoblementeEnlazada<T> : IEnumerable<T>
{
    private readonly IEqualityComparer<T> _comparador;

    /// <summary>Crea una lista vacía con el comparador de igualdad por defecto.</summary>
    public ListaDoblementeEnlazada() : this(null) { }

    /// <summary>Crea una lista vacía con un comparador de igualdad personalizado.</summary>
    public ListaDoblementeEnlazada(IEqualityComparer<T>? comparador) =>
        _comparador = comparador ?? EqualityComparer<T>.Default;

    /// <summary>Primer nodo (cabeza); <c>null</c> si la lista está vacía.</summary>
    public NodoDoble<T>? Primero { get; private set; }

    /// <summary>Último nodo (cola); <c>null</c> si la lista está vacía.</summary>
    public NodoDoble<T>? Ultimo { get; private set; }

    /// <summary>Número de nodos.</summary>
    public int Count { get; private set; }

    /// <summary>Indica si la lista no tiene nodos.</summary>
    public bool EstaVacia => Count == 0;

    // ───────────────────────────── Inserción ─────────────────────────────

    /// <summary>Inserta al inicio. O(1).</summary>
    /// <returns>El nodo creado.</returns>
    public NodoDoble<T> InsertarAlInicio(T dato)
    {
        var nuevo = new NodoDoble<T>(dato) { Siguiente = Primero };
        if (Primero is null)
        {
            Ultimo = nuevo;            // lista vacía: el nuevo es primero y último
        }
        else
        {
            Primero.Anterior = nuevo;
        }

        Primero = nuevo;
        Count++;
        return nuevo;
    }

    /// <summary>Inserta al final. O(1) gracias a la referencia <see cref="Ultimo"/>.</summary>
    /// <returns>El nodo creado.</returns>
    public NodoDoble<T> InsertarAlFinal(T dato)
    {
        var nuevo = new NodoDoble<T>(dato) { Anterior = Ultimo };
        if (Ultimo is null)
        {
            Primero = nuevo;
        }
        else
        {
            Ultimo.Siguiente = nuevo;
        }

        Ultimo = nuevo;
        Count++;
        return nuevo;
    }

    /// <summary>
    /// Inserta <paramref name="dato"/> para que quede en el índice <paramref name="posicion"/>
    /// (0 = inicio, <see cref="Count"/> = final). O(min(i, n − i)).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la posición no está en [0, Count].</exception>
    public NodoDoble<T> InsertarEnPosicion(int posicion, T dato)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(posicion);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(posicion, Count);

        if (posicion == 0)
        {
            return InsertarAlInicio(dato);
        }

        if (posicion == Count)
        {
            return InsertarAlFinal(dato);
        }

        // Insertar ANTES del nodo que hoy ocupa 'posicion' (existe y no es el primero).
        NodoDoble<T> actual = NodoEn(posicion);
        NodoDoble<T> previo = actual.Anterior!;
        var nuevo = new NodoDoble<T>(dato) { Anterior = previo, Siguiente = actual };
        previo.Siguiente = nuevo;   // 1) previo → nuevo
        actual.Anterior = nuevo;    // 2) nuevo ← actual
        Count++;
        return nuevo;
    }

    // ───────────────────────────── Eliminación ─────────────────────────────

    /// <summary>Elimina la primera ocurrencia de <paramref name="dato"/>. O(n).</summary>
    /// <returns><c>true</c> si se encontró y eliminó.</returns>
    public bool EliminarPorValor(T dato)
    {
        NodoDoble<T>? nodo = BuscarNodo(dato);
        if (nodo is null)
        {
            return false;
        }

        Desenlazar(nodo);
        return true;
    }

    /// <summary>Elimina el nodo del índice indicado y devuelve su dato. O(min(i, n − i)).</summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la posición no está en [0, Count − 1].</exception>
    public T EliminarEnPosicion(int posicion)
    {
        ValidarIndice(posicion);
        NodoDoble<T> nodo = NodoEn(posicion);
        Desenlazar(nodo);
        return nodo.Dato;
    }

    /// <summary>Elimina todos los nodos. O(1): el GC recolecta la cadena completa al quedar inalcanzable.</summary>
    public void Limpiar()
    {
        Primero = null;
        Ultimo = null;
        Count = 0;
    }

    // ───────────────────────────── Búsqueda / acceso ─────────────────────────────

    /// <summary>Índice de la primera ocurrencia de <paramref name="dato"/>, o -1. O(n).</summary>
    public int Buscar(T dato)
    {
        int indice = 0;
        for (NodoDoble<T>? n = Primero; n is not null; n = n.Siguiente, indice++)
        {
            if (_comparador.Equals(n.Dato, dato))
            {
                return indice;
            }
        }

        return -1;
    }

    /// <summary>Nodo de la primera ocurrencia de <paramref name="dato"/>, o <c>null</c>. O(n).</summary>
    public NodoDoble<T>? BuscarNodo(T dato)
    {
        for (NodoDoble<T>? n = Primero; n is not null; n = n.Siguiente)
        {
            if (_comparador.Equals(n.Dato, dato))
            {
                return n;
            }
        }

        return null;
    }

    /// <summary>Indica si la lista contiene <paramref name="dato"/>. O(n).</summary>
    public bool Contiene(T dato) => BuscarNodo(dato) is not null;

    /// <summary>Dato del índice indicado. O(min(i, n − i)).</summary>
    public T ObtenerEn(int posicion)
    {
        ValidarIndice(posicion);
        return NodoEn(posicion).Dato;
    }

    // ───────────────────────────── Recorridos ─────────────────────────────

    /// <summary>Recorre de <see cref="Primero"/> a <see cref="Ultimo"/> siguiendo <c>Siguiente</c>. O(n).</summary>
    public IEnumerable<T> RecorrerHaciaAdelante()
    {
        for (NodoDoble<T>? n = Primero; n is not null; n = n.Siguiente)
        {
            yield return n.Dato;
        }
    }

    /// <summary>Recorre de <see cref="Ultimo"/> a <see cref="Primero"/> siguiendo <c>Anterior</c>. O(n).</summary>
    public IEnumerable<T> RecorrerHaciaAtras()
    {
        for (NodoDoble<T>? n = Ultimo; n is not null; n = n.Anterior)
        {
            yield return n.Dato;
        }
    }

    /// <inheritdoc />
    public IEnumerator<T> GetEnumerator() => RecorrerHaciaAdelante().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Comprueba los invariantes de enlace en ambos sentidos. Se usa en la demo como
    /// "prueba de integridad" después de cada operación.
    /// </summary>
    public bool VerificarIntegridad()
    {
        if (Primero?.Anterior is not null || Ultimo?.Siguiente is not null)
        {
            return false;
        }

        int haciaAdelante = 0;
        for (NodoDoble<T>? n = Primero; n is not null; n = n.Siguiente)
        {
            if (n.Siguiente is not null && !ReferenceEquals(n.Siguiente.Anterior, n))
            {
                return false;
            }

            haciaAdelante++;
        }

        int haciaAtras = 0;
        for (NodoDoble<T>? n = Ultimo; n is not null; n = n.Anterior)
        {
            haciaAtras++;
        }

        return haciaAdelante == Count && haciaAtras == Count;
    }

    /// <summary>Representación: <c>null ← [A] ⇄ [B] ⇄ [C] → null</c>.</summary>
    public override string ToString()
    {
        if (Primero is null)
        {
            return "null (lista vacía)";
        }

        var sb = new StringBuilder("null ← ");
        for (NodoDoble<T>? n = Primero; n is not null; n = n.Siguiente)
        {
            sb.Append(n).Append(n.Siguiente is null ? " → null" : " ⇄ ");
        }

        return sb.ToString();
    }

    // ───────────────────────────── Privados ─────────────────────────────

    /// <summary>Quita <paramref name="nodo"/> reconectando a sus vecinos. O(1).</summary>
    private void Desenlazar(NodoDoble<T> nodo)
    {
        if (nodo.Anterior is null)
        {
            Primero = nodo.Siguiente;          // era el primero
        }
        else
        {
            nodo.Anterior.Siguiente = nodo.Siguiente;
        }

        if (nodo.Siguiente is null)
        {
            Ultimo = nodo.Anterior;            // era el último
        }
        else
        {
            nodo.Siguiente.Anterior = nodo.Anterior;
        }

        nodo.Anterior = null;                  // aislar el nodo eliminado
        nodo.Siguiente = null;
        Count--;
    }

    /// <summary>Nodo del índice (ya validado), recorriendo desde el extremo más cercano.</summary>
    private NodoDoble<T> NodoEn(int posicion)
    {
        if (posicion < Count / 2)
        {
            NodoDoble<T> n = Primero!;
            for (int i = 0; i < posicion; i++)
            {
                n = n.Siguiente!;
            }

            return n;
        }

        NodoDoble<T> m = Ultimo!;
        for (int i = Count - 1; i > posicion; i--)
        {
            m = m.Anterior!;
        }

        return m;
    }

    private void ValidarIndice(int posicion)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(posicion);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(posicion, Count);
    }
}
