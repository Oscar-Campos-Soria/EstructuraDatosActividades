namespace Tarea4_2_ArbolBinarioBusqueda.Estructuras;

/// <summary>
/// Nodo de un Árbol Binario de Búsqueda. Es un objeto del Heap administrado que guarda
/// un dato y dos referencias a sus subárboles.
/// <code>
///            ┌────────────────┐
///            │      Dato      │
///            ├───────┬────────┤
///            │ Izq ● │ ● Der  │
///            └───┼───┴────┼───┘
///                ▼        ▼
///      (todo &lt; Dato)  (todo &gt; Dato)
/// </code>
/// </summary>
/// <typeparam name="T">Tipo del dato; debe ser comparable para poder ordenarse.</typeparam>
public sealed class NodoABB<T> where T : IComparable<T>
{
    /// <summary>Crea un nodo hoja con <paramref name="dato"/>.</summary>
    public NodoABB(T dato) => Dato = dato;

    /// <summary>Valor almacenado (clave de ordenamiento).</summary>
    public T Dato { get; internal set; }

    /// <summary>Raíz del subárbol izquierdo: todos sus datos son menores que <see cref="Dato"/>.</summary>
    public NodoABB<T>? Izquierdo { get; internal set; }

    /// <summary>Raíz del subárbol derecho: todos sus datos son mayores que <see cref="Dato"/>.</summary>
    public NodoABB<T>? Derecho { get; internal set; }

    /// <summary>Indica si el nodo no tiene hijos (nodo hoja o externo).</summary>
    public bool EsHoja => Izquierdo is null && Derecho is null;

    /// <summary>Número de hijos (0, 1 o 2): el grado del nodo.</summary>
    public int Grado => (Izquierdo is null ? 0 : 1) + (Derecho is null ? 0 : 1);

    /// <inheritdoc />
    public override string ToString() => Dato?.ToString() ?? "null";
}
