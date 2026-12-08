namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;

/// <summary>
/// Contadores instrumentados que cada algoritmo incrementa mientras trabaja. Son campos
/// públicos (no propiedades) para que el incremento sea una sola instrucción y la
/// instrumentación perturbe lo menos posible la medición de tiempo.
/// </summary>
public sealed class Contadores
{
    /// <summary>Comparaciones entre elementos (claves). Radix Sort no compara: queda en 0.</summary>
    public long Comparaciones;

    /// <summary>
    /// Escrituras de elementos: un intercambio cuenta como 2 escrituras, un desplazamiento
    /// (inserción/Shell) o una colocación en cubeta (Radix) cuenta como 1. En los externos,
    /// cada elemento escrito en un archivo.
    /// </summary>
    public long Escrituras;

    /// <summary>Intercambios (swaps) explícitos; subconjunto de <see cref="Escrituras"/>.</summary>
    public long Intercambios;

    /// <summary>Elementos leídos de disco (solo algoritmos externos).</summary>
    public long LecturasDisco;

    /// <summary>Pasadas completas sobre los datos (Burbuja, Radix, mezclas externas).</summary>
    public int Pasadas;

    /// <summary>Profundidad máxima de la pila explícita (Quicksort iterativo).</summary>
    public int ProfundidadMaximaPila;

    /// <summary>Pone todos los contadores en cero.</summary>
    public void Reiniciar()
    {
        Comparaciones = 0;
        Escrituras = 0;
        Intercambios = 0;
        LecturasDisco = 0;
        Pasadas = 0;
        ProfundidadMaximaPila = 0;
    }
}

/// <summary>Clasificación del algoritmo según dónde residen los datos.</summary>
public enum TipoOrdenamiento
{
    /// <summary>Los datos caben y se ordenan en memoria principal (arreglo).</summary>
    Interno,

    /// <summary>Los datos residen en almacenamiento secundario (archivos) y se procesan por bloques.</summary>
    Externo,
}

/// <summary>Ficha técnica de un algoritmo (se muestra en la TUI y en el dashboard).</summary>
/// <param name="Nombre">Nombre corto.</param>
/// <param name="Tipo">Interno o externo.</param>
/// <param name="Estrategia">Paradigma (intercambio, divide y vencerás, distribución, mezcla).</param>
/// <param name="Mejor">Complejidad temporal en el mejor caso.</param>
/// <param name="Promedio">Complejidad temporal promedio.</param>
/// <param name="Peor">Complejidad temporal en el peor caso.</param>
/// <param name="Espacio">Memoria auxiliar.</param>
/// <param name="Estable">Indica si conserva el orden relativo de claves iguales.</param>
public sealed record FichaAlgoritmo(string Nombre, TipoOrdenamiento Tipo, string Estrategia, string Mejor, string Promedio,
                                    string Peor, string Espacio, bool Estable);

/// <summary>Algoritmo de ordenamiento interno sobre un arreglo de enteros.</summary>
public interface IOrdenamientoInterno
{
    /// <summary>Ficha técnica.</summary>
    FichaAlgoritmo Ficha { get; }

    /// <summary>Ordena <paramref name="datos"/> ascendentemente, en el mismo arreglo.</summary>
    void Ordenar(int[] datos, Contadores contadores);
}

/// <summary>Algoritmo de ordenamiento externo: lee un archivo binario de enteros y produce otro ordenado.</summary>
public interface IOrdenamientoExterno
{
    /// <summary>Ficha técnica.</summary>
    FichaAlgoritmo Ficha { get; }

    /// <summary>
    /// Ordena el archivo <paramref name="entrada"/> (enteros de 32 bits, little-endian) y deja el
    /// resultado en <paramref name="salida"/>, usando <paramref name="directorioTrabajo"/> para los
    /// archivos auxiliares (F1, F2, F3).
    /// </summary>
    void Ordenar(string entrada, string salida, string directorioTrabajo, Contadores contadores);
}
