namespace Tarea3_2_EstructurasDinamicas.Estructuras;

/// <summary>
/// Nodo de una lista doblemente enlazada. Es una <c>class</c> (tipo referencia): cada
/// instancia vive en el <b>Heap administrado</b> de .NET y ocupa, en x64:
/// <code>
///   cabecera de objeto (8 B) + puntero a MethodTable (8 B)   = 16 B de sobrecarga
///   Siguiente (8 B) + Anterior (8 B)                          = 16 B de enlaces
///   Dato (sizeof(T), alineado a 8 B)                          = 8 B para int/double/referencias
///   ----------------------------------------------------------------------------
///   NodoDoble&lt;int&gt;                                         ≈ 40 B  (vs. 4 B en un int[])
/// </code>
/// </summary>
/// <typeparam name="T">Tipo del dato almacenado.</typeparam>
public sealed class NodoDoble<T>
{
    /// <summary>Crea un nodo aislado (sin vecinos).</summary>
    public NodoDoble(T dato) => Dato = dato;

    /// <summary>Valor almacenado en el nodo.</summary>
    public T Dato { get; set; }

    /// <summary>Referencia al nodo siguiente; <c>null</c> si es el último.</summary>
    public NodoDoble<T>? Siguiente { get; set; }

    /// <summary>Referencia al nodo anterior; <c>null</c> si es el primero.</summary>
    public NodoDoble<T>? Anterior { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"[{Dato}]";
}
