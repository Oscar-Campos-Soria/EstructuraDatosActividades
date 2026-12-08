namespace Tarea4_2_ArbolBinarioBusqueda.Estructuras;

/// <summary>Caso clásico aplicado por <see cref="ArbolBinarioBusqueda{T}.Eliminar"/>.</summary>
public enum CasoEliminacion
{
    /// <summary>El valor no existe en el árbol; no se modificó nada.</summary>
    NoEncontrado,

    /// <summary>Caso 1: nodo hoja (sin hijos). Se desconecta del padre.</summary>
    Hoja,

    /// <summary>Caso 2a: nodo con un solo hijo, el izquierdo. El hijo ocupa su lugar.</summary>
    UnHijoIzquierdo,

    /// <summary>Caso 2b: nodo con un solo hijo, el derecho. El hijo ocupa su lugar.</summary>
    UnHijoDerecho,

    /// <summary>Caso 3: nodo con dos hijos. Se reemplaza por su sucesor (o predecesor) inorden.</summary>
    DosHijos,
}

/// <summary>Estrategia para el caso 3 (nodo con dos hijos).</summary>
public enum EstrategiaReemplazo
{
    /// <summary>Usar el <b>sucesor inorden</b>: el mínimo del subárbol derecho.</summary>
    SucesorInorden,

    /// <summary>Usar el <b>predecesor inorden</b>: el máximo del subárbol izquierdo.</summary>
    PredecesorInorden,
}

/// <summary>Resultado de una inserción.</summary>
/// <param name="Insertado"><c>true</c> si se creó un nodo; <c>false</c> si el valor era duplicado.</param>
/// <param name="Comparaciones">Comparaciones realizadas durante el descenso.</param>
/// <param name="Nivel">Nivel donde quedó (o donde ya estaba) el valor; la raíz es el nivel 0.</param>
/// <param name="Padre">Dato del padre del nodo nuevo (vacío si es la raíz o si fue duplicado).</param>
/// <param name="Lado">"izquierdo", "derecho" o "raíz".</param>
public readonly record struct ResultadoInsercion(bool Insertado, int Comparaciones, int Nivel, string Padre, string Lado);

/// <summary>Resultado de una búsqueda.</summary>
/// <typeparam name="T">Tipo del dato.</typeparam>
/// <param name="Nodo">Nodo encontrado o <c>null</c>.</param>
/// <param name="Ruta">Datos visitados desde la raíz, en orden.</param>
/// <param name="Comparaciones">Número de comparaciones (llamadas a <c>CompareTo</c>).</param>
public sealed record ResultadoBusqueda<T>(NodoABB<T>? Nodo, IReadOnlyList<T> Ruta, int Comparaciones)
    where T : IComparable<T>
{
    /// <summary>Indica si se encontró el valor.</summary>
    public bool Encontrado => Nodo is not null;

    /// <summary>Nivel (profundidad) del nodo encontrado; -1 si no existe.</summary>
    public int Nivel => Encontrado ? Ruta.Count - 1 : -1;
}

/// <summary>Resultado de una eliminación.</summary>
/// <typeparam name="T">Tipo del dato.</typeparam>
/// <param name="Caso">Caso clásico aplicado.</param>
/// <param name="Reemplazo">Valor del sucesor/predecesor (caso 3) o del hijo que sube (caso 2).</param>
/// <param name="Comparaciones">Comparaciones para localizar el nodo.</param>
public sealed record ResultadoEliminacion<T>(CasoEliminacion Caso, T? Reemplazo, int Comparaciones)
    where T : IComparable<T>
{
    /// <summary>Indica si se eliminó un nodo.</summary>
    public bool Eliminado => Caso != CasoEliminacion.NoEncontrado;
}
