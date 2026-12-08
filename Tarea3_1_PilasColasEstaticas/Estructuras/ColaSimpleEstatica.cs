using System;
using System.Text;

namespace Tarea3_1_PilasColasEstaticas.Estructuras;

/// <summary>
/// Cola simple (FIFO: <i>First In, First Out</i>) <b>lineal</b> sobre un arreglo estático.
/// <list type="bullet">
/// <item><c>front</c>: índice del primer elemento (el próximo en salir). Inicia en 0.</item>
/// <item><c>rear</c>: índice del último elemento insertado. Inicia en -1.</item>
/// </list>
/// Ambos punteros <b>solo avanzan</b>. Cuando <c>rear</c> llega a <c>capacidad - 1</c> la cola
/// se considera llena aunque existan casillas libres al inicio (las ya desencoladas):
/// es la <b>falsa saturación</b> que motiva la cola circular.
/// </summary>
/// <remarks>Enqueue, Dequeue y Peek son O(1). Las casillas antes de <c>front</c> se desperdician.</remarks>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class ColaSimpleEstatica<T>
{
    private readonly T[] _elementos;
    private int _front;
    private int _rear = -1;

    /// <summary>Crea la cola con un arreglo de <paramref name="capacidad"/> casillas.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la capacidad es menor que 1.</exception>
    public ColaSimpleEstatica(int capacidad)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacidad, 1);
        _elementos = new T[capacidad];
    }

    /// <summary>Longitud del arreglo interno.</summary>
    public int Capacidad => _elementos.Length;

    /// <summary>Índice del frente (próximo elemento a salir).</summary>
    public int Front => _front;

    /// <summary>Índice del último elemento insertado (<c>-1</c> si nunca se insertó).</summary>
    public int Rear => _rear;

    /// <summary>Elementos actualmente en la cola: <c>rear - front + 1</c>.</summary>
    public int Count => _rear - _front + 1;

    /// <summary>
    /// Casillas inutilizables: ya fueron liberadas por <c>Dequeue</c> pero quedan detrás
    /// de <c>front</c> y la cola lineal nunca vuelve a escribir en ellas.
    /// </summary>
    public int CasillasDesperdiciadas => _front;

    /// <summary>La cola está vacía cuando <c>front &gt; rear</c>.</summary>
    public bool IsEmpty() => _front > _rear;

    /// <summary>
    /// La cola lineal está "llena" cuando <c>rear == capacidad - 1</c>, aunque
    /// <see cref="CasillasDesperdiciadas"/> sea mayor que cero.
    /// </summary>
    public bool IsFull() => _rear == _elementos.Length - 1;

    /// <summary>Inserta al final (rear). O(1).</summary>
    /// <exception cref="DesbordamientoException">Overflow: <c>rear</c> llegó al final del arreglo.</exception>
    public void Enqueue(T elemento)
    {
        if (IsFull())
        {
            string detalle = CasillasDesperdiciadas > 0
                ? $" Hay {CasillasDesperdiciadas} casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación)."
                : string.Empty;
            throw new DesbordamientoException(
                $"Queue Overflow: no se puede encolar '{elemento}', rear = {_rear} = capacidad - 1.{detalle}");
        }

        _rear++;
        _elementos[_rear] = elemento;
    }

    /// <summary>Extrae el elemento del frente. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la cola está vacía.</exception>
    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException(
                $"Queue Underflow: no hay elementos que desencolar (front = {_front} > rear = {_rear}).");
        }

        T elemento = _elementos[_front];
        _elementos[_front] = default!;  // la casilla queda libre... pero inutilizable
        _front++;
        return elemento;
    }

    /// <summary>Consulta el frente sin extraerlo. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la cola está vacía.</exception>
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException(
                $"Queue Underflow: no hay frente que consultar (front = {_front} > rear = {_rear}).");
        }

        return _elementos[_front];
    }

    /// <summary>Devuelve el estado del arreglo interno con las posiciones de <c>front</c> y <c>rear</c>.</summary>
    public string ObtenerEstado()
    {
        var celdas = new string?[Capacidad];
        for (int i = _front; i <= _rear; i++)
        {
            celdas[i] = _elementos[i]?.ToString() ?? "null";
        }

        for (int i = 0; i < _front && i < Capacidad; i++)
        {
            celdas[i] = "✗";  // liberada pero inutilizable
        }

        string[] etiquetas = RenderizadorArreglo.EtiquetasVacias(Capacidad);
        RenderizadorArreglo.Marcar(etiquetas, _front, "F");
        RenderizadorArreglo.Marcar(etiquetas, _rear, "R");

        string fueraDeRango = _front >= Capacidad ? $"   (front = {_front} ya salió del arreglo)" : string.Empty;

        return new StringBuilder()
            .AppendLine($"  ColaSimpleEstatica<{typeof(T).Name}>  capacidad = {Capacidad}  count = {Count}" +
                        $"  front = {_front}  rear = {_rear}  IsEmpty = {IsEmpty()}  IsFull = {IsFull()}")
            .AppendLine(RenderizadorArreglo.Dibujar(celdas, etiquetas))
            .Append($"   F = front, R = rear, ✗ = casilla desperdiciada ({CasillasDesperdiciadas}){fueraDeRango}")
            .ToString();
    }

    /// <summary>Imprime en consola el estado actual.</summary>
    public void ImprimirEstado() => Console.WriteLine(ObtenerEstado());
}
