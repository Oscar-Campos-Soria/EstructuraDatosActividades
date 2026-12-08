using System;
using System.Text;

namespace Tarea3_1_PilasColasEstaticas.Estructuras;

/// <summary>
/// Cola circular (FIFO) sobre un arreglo estático. Los punteros avanzan con aritmética
/// modular <c>(indice + 1) % capacidad</c>: al llegar al final del arreglo "dan la vuelta"
/// a la casilla 0 y reutilizan los espacios liberados por <c>Dequeue</c>.
/// </summary>
/// <remarks>
/// Se lleva un contador explícito <c>count</c> para distinguir "vacía" de "llena", ya que en
/// ambos casos <c>front == (rear + 1) % capacidad</c>. Todas las operaciones son O(1).
/// </remarks>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class ColaCircularEstatica<T>
{
    private readonly T[] _elementos;
    private int _front;
    private int _rear;
    private int _count;

    /// <summary>Crea la cola con <paramref name="capacidad"/> casillas.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la capacidad es menor que 1.</exception>
    public ColaCircularEstatica(int capacidad)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacidad, 1);
        _elementos = new T[capacidad];
        _rear = capacidad - 1;  // así el primer Enqueue escribe en (capacidad - 1 + 1) % capacidad = 0
    }

    /// <summary>Longitud del arreglo interno.</summary>
    public int Capacidad => _elementos.Length;

    /// <summary>Índice del frente.</summary>
    public int Front => _front;

    /// <summary>Índice del último elemento insertado.</summary>
    public int Rear => _rear;

    /// <summary>Cantidad de elementos.</summary>
    public int Count => _count;

    /// <summary>Vacía cuando <c>count == 0</c>.</summary>
    public bool IsEmpty() => _count == 0;

    /// <summary>Llena cuando <c>count == capacidad</c>: no existe la falsa saturación.</summary>
    public bool IsFull() => _count == _elementos.Length;

    /// <summary>Inserta al final: <c>rear = (rear + 1) % capacidad</c>. O(1).</summary>
    /// <exception cref="DesbordamientoException">Overflow: las <c>capacidad</c> casillas están ocupadas.</exception>
    public void Enqueue(T elemento)
    {
        if (IsFull())
        {
            throw new DesbordamientoException(
                $"Queue Overflow: no se puede encolar '{elemento}', count = capacidad = {Capacidad} (todas las casillas ocupadas).");
        }

        _rear = (_rear + 1) % _elementos.Length;
        _elementos[_rear] = elemento;
        _count++;
    }

    /// <summary>Extrae el frente: <c>front = (front + 1) % capacidad</c>. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la cola está vacía.</exception>
    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException("Queue Underflow: no hay elementos que desencolar (count = 0).");
        }

        T elemento = _elementos[_front];
        _elementos[_front] = default!;  // la casilla queda libre y SÍ se reutilizará
        _front = (_front + 1) % _elementos.Length;
        _count--;
        return elemento;
    }

    /// <summary>Consulta el frente sin extraerlo. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la cola está vacía.</exception>
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException("Queue Underflow: no hay frente que consultar (count = 0).");
        }

        return _elementos[_front];
    }

    /// <summary>
    /// Devuelve el estado del arreglo interno con <c>front</c>/<c>rear</c> y el orden lógico
    /// de salida (que puede "dar la vuelta" por el final del arreglo).
    /// </summary>
    public string ObtenerEstado()
    {
        var celdas = new string?[Capacidad];
        var ordenLogico = new StringBuilder();
        for (int k = 0; k < _count; k++)
        {
            int i = (_front + k) % Capacidad;  // recorrido modular desde front
            celdas[i] = _elementos[i]?.ToString() ?? "null";
            ordenLogico.Append(k == 0 ? "" : " → ").Append(celdas[i]).Append($"[{i}]");
        }

        string[] etiquetas = RenderizadorArreglo.EtiquetasVacias(Capacidad);
        RenderizadorArreglo.Marcar(etiquetas, _front, "F");
        RenderizadorArreglo.Marcar(etiquetas, _rear, "R");

        return new StringBuilder()
            .AppendLine($"  ColaCircularEstatica<{typeof(T).Name}>  capacidad = {Capacidad}  count = {_count}" +
                        $"  front = {_front}  rear = {_rear}  IsEmpty = {IsEmpty()}  IsFull = {IsFull()}")
            .AppendLine(RenderizadorArreglo.Dibujar(celdas, etiquetas))
            .Append($"   Orden de salida: {(_count == 0 ? "(vacía)" : ordenLogico.ToString())}")
            .ToString();
    }

    /// <summary>Imprime en consola el estado actual.</summary>
    public void ImprimirEstado() => Console.WriteLine(ObtenerEstado());
}
