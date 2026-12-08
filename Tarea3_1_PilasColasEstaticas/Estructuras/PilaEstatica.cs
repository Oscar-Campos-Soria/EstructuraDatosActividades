using System;
using System.Text;

namespace Tarea3_1_PilasColasEstaticas.Estructuras;

/// <summary>
/// Pila (LIFO: <i>Last In, First Out</i>) implementada sobre un arreglo estático
/// <c>T[]</c> de capacidad fija. El índice <see cref="Top"/> apunta al último elemento
/// insertado; vale <c>-1</c> cuando la pila está vacía.
/// </summary>
/// <remarks>
/// Todas las operaciones son <b>O(1)</b> en tiempo. El espacio es <b>Θ(capacidad)</b>
/// desde la construcción, sin importar cuántos elementos se usen realmente.
/// </remarks>
/// <typeparam name="T">Tipo de los elementos almacenados.</typeparam>
public sealed class PilaEstatica<T>
{
    private readonly T[] _elementos;
    private int _top = -1;

    /// <summary>Crea una pila con un arreglo interno de <paramref name="capacidad"/> casillas.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Si la capacidad es menor que 1.</exception>
    public PilaEstatica(int capacidad)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacidad, 1);
        _elementos = new T[capacidad];
    }

    /// <summary>Número máximo de elementos (longitud del arreglo interno).</summary>
    public int Capacidad => _elementos.Length;

    /// <summary>Índice del elemento en la cima; <c>-1</c> si la pila está vacía.</summary>
    public int Top => _top;

    /// <summary>Cantidad de elementos almacenados (<c>top + 1</c>).</summary>
    public int Count => _top + 1;

    /// <summary>Indica si la pila no contiene elementos (<c>top == -1</c>).</summary>
    public bool IsEmpty() => _top == -1;

    /// <summary>Indica si el arreglo está lleno (<c>top == capacidad - 1</c>).</summary>
    public bool IsFull() => _top == _elementos.Length - 1;

    /// <summary>Inserta <paramref name="elemento"/> en la cima. O(1).</summary>
    /// <exception cref="DesbordamientoException">Overflow: la pila está llena.</exception>
    public void Push(T elemento)
    {
        if (IsFull())
        {
            throw new DesbordamientoException(
                $"Stack Overflow: no se puede apilar '{elemento}', top = {_top} = capacidad - 1 ({Capacidad - 1}).");
        }

        _top++;                       // 1) avanzar el puntero
        _elementos[_top] = elemento;  // 2) escribir en la nueva cima
    }

    /// <summary>Extrae y devuelve el elemento de la cima. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la pila está vacía.</exception>
    public T Pop()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException("Stack Underflow: no se puede desapilar, top = -1 (pila vacía).");
        }

        T elemento = _elementos[_top];
        _elementos[_top] = default!;  // liberar la referencia para que el GC pueda recolectarla
        _top--;
        return elemento;
    }

    /// <summary>Devuelve el elemento de la cima sin extraerlo. O(1).</summary>
    /// <exception cref="SubdesbordamientoException">Underflow: la pila está vacía.</exception>
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new SubdesbordamientoException("Stack Underflow: no hay cima que consultar, top = -1 (pila vacía).");
        }

        return _elementos[_top];
    }

    /// <summary>
    /// Devuelve el estado actual: arreglo interno completo, posición de <c>top</c>,
    /// cantidad de elementos e indicadores <c>IsEmpty</c>/<c>IsFull</c>.
    /// </summary>
    public string ObtenerEstado()
    {
        var celdas = new string?[Capacidad];
        for (int i = 0; i <= _top; i++)
        {
            celdas[i] = _elementos[i]?.ToString() ?? "null";
        }

        string[] etiquetas = RenderizadorArreglo.EtiquetasVacias(Capacidad);
        RenderizadorArreglo.Marcar(etiquetas, _top, "top");

        return new StringBuilder()
            .AppendLine($"  PilaEstatica<{typeof(T).Name}>  capacidad = {Capacidad}  count = {Count}  top = {_top}" +
                        $"  IsEmpty = {IsEmpty()}  IsFull = {IsFull()}")
            .AppendLine(RenderizadorArreglo.Dibujar(celdas, etiquetas))
            .Append(IsEmpty() ? "   (top = -1: puntero antes de la casilla [0])" : $"   Cima (Peek) = {_elementos[_top]}")
            .ToString();
    }

    /// <summary>Imprime en consola el estado actual del arreglo interno y de <c>top</c>.</summary>
    public void ImprimirEstado() => Console.WriteLine(ObtenerEstado());
}
