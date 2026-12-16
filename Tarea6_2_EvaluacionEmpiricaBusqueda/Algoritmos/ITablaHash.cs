namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>Resultado de una inserción en una tabla hash.</summary>
/// <param name="Nueva"><c>true</c> si la clave no existía (se agregó); <c>false</c> si se actualizó su valor.</param>
/// <param name="Colisiones">
/// Encadenamiento: 1 si la cubeta ya tenía nodos. Direccionamiento abierto: celdas ocupadas encontradas
/// antes de colocar la clave.
/// </param>
/// <param name="Sondas">Posiciones examinadas (cubeta + nodos, o celdas).</param>
/// <param name="Redimensiono">Indica si la inserción provocó un rehashing.</param>
public readonly record struct ResultadoInsercion(bool Nueva, int Colisiones, int Sondas, bool Redimensiono);

/// <summary>Estado visible de una posición de la tabla (para la demostración y el dashboard).</summary>
/// <param name="Indice">Cubeta o celda.</param>
/// <param name="Estado">"Vacia", "Ocupada", "Borrada" o "Cadena".</param>
/// <param name="Claves">Claves en esa posición (una cadena completa en encadenamiento).</param>
public sealed record CeldaVisible(int Indice, string Estado, IReadOnlyList<string> Claves);

/// <summary>Tabla hash instrumentada (encadenamiento o direccionamiento abierto).</summary>
/// <typeparam name="TClave">Tipo de la clave.</typeparam>
/// <typeparam name="TValor">Tipo del valor.</typeparam>
public interface ITablaHash<TClave, TValor> where TClave : notnull
{
    /// <summary>Nombre descriptivo (estrategia de colisiones).</summary>
    string Nombre { get; }

    /// <summary>Elementos almacenados.</summary>
    int Count { get; }

    /// <summary>Número de cubetas o celdas (m).</summary>
    int Capacidad { get; }

    /// <summary>Factor de carga α = n / m.</summary>
    double FactorCarga { get; }

    /// <summary>Colisiones acumuladas en todas las inserciones (se reinicia al reconstruir por rehashing).</summary>
    long ColisionesTotales { get; }

    /// <summary>Número de redimensionamientos (rehashing) realizados.</summary>
    int Redimensionamientos { get; }

    /// <summary>Inserta o actualiza.</summary>
    ResultadoInsercion Insertar(TClave clave, TValor valor);

    /// <summary>Busca la clave y devuelve el valor asociado.</summary>
    ResultadoBusqueda Buscar(TClave clave, out TValor? valor);

    /// <summary>Elimina la clave. Devuelve <c>false</c> si no existía.</summary>
    bool Eliminar(TClave clave);

    /// <summary>Pasos de la búsqueda (cubeta/celdas visitadas).</summary>
    List<PasoBusqueda> Pasos(TClave clave);

    /// <summary>Estado de todas las posiciones (solo para tablas pequeñas de demostración).</summary>
    List<CeldaVisible> Instantanea();
}
