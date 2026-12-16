using System.Diagnostics;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>
/// Resultado instrumentado de una búsqueda. Registra exactamente qué hizo el algoritmo:
/// <list type="bullet">
/// <item><see cref="Comparaciones"/>: comparaciones de <b>claves</b> (igualdad u orden contra la clave buscada).</item>
/// <item><see cref="Iteraciones"/>: vueltas del ciclo (secuencial/binaria) o <b>sondas</b>, es decir, posiciones
/// de memoria examinadas (tablas hash: cubeta + nodos o celdas visitadas).</item>
/// <item><see cref="ComparacionesLimite"/>: comparaciones de <b>control</b> del índice (<c>i &lt; n</c>), las que
/// elimina la búsqueda con centinela.</item>
/// </list>
/// </summary>
/// <param name="Encontrado">Indica si la clave existe.</param>
/// <param name="IndiceOCuba">Índice en el arreglo, cubeta (encadenamiento) o celda (direccionamiento abierto). -1 si no se encontró.</param>
/// <param name="Comparaciones">Comparaciones de claves.</param>
/// <param name="Iteraciones">Iteraciones del ciclo o sondas.</param>
/// <param name="ComparacionesLimite">Comparaciones de control del índice.</param>
/// <param name="Ticks">Tiempo transcurrido (ticks de <see cref="Stopwatch"/>; en Linux 1 tick = 1 ns).</param>
public readonly record struct ResultadoBusqueda(bool Encontrado, int IndiceOCuba, long Comparaciones, long Iteraciones,
                                                long ComparacionesLimite, long Ticks)
{
    /// <summary>Tiempo transcurrido en nanosegundos.</summary>
    public double Nanosegundos => Ticks * (1_000_000_000.0 / Stopwatch.Frequency);
}

/// <summary>Un paso de una búsqueda, para la vista paso a paso (TUI y dashboard).</summary>
/// <param name="Posicion">Índice, cubeta o celda examinada.</param>
/// <param name="Valor">Clave encontrada ahí (texto; vacío si la celda está vacía).</param>
/// <param name="Decision">Qué se concluyó (p. ej. "menor → derecha", "colisión → siguiente sonda").</param>
public sealed record PasoBusqueda(int Posicion, string Valor, string Decision);
