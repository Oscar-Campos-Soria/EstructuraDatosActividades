using System;
using Tarea3_1_PilasColasEstaticas.Estructuras;

namespace Tarea3_1_PilasColasEstaticas.UI;

/// <summary>
/// Expone con la misma "forma" (insertar, extraer, consultar, estado) a la pila y a las dos
/// colas, para que el menú interactivo reutilice un único submenú. Se construye con delegados
/// en lugar de una interfaz para no alterar la API pública de las estructuras.
/// </summary>
public sealed class AdaptadorEstructura
{
    private AdaptadorEstructura(
        string nombre, string verboInsertar, string verboExtraer,
        Action<int> insertar, Func<int> extraer, Func<int> consultar,
        Func<bool> estaVacia, Func<bool> estaLlena, Func<string> estado)
    {
        Nombre = nombre;
        VerboInsertar = verboInsertar;
        VerboExtraer = verboExtraer;
        Insertar = insertar;
        Extraer = extraer;
        Consultar = consultar;
        EstaVacia = estaVacia;
        EstaLlena = estaLlena;
        Estado = estado;
    }

    /// <summary>Nombre visible de la estructura.</summary>
    public string Nombre { get; }

    /// <summary>"Push" o "Enqueue".</summary>
    public string VerboInsertar { get; }

    /// <summary>"Pop" o "Dequeue".</summary>
    public string VerboExtraer { get; }

    /// <summary>Operación de inserción.</summary>
    public Action<int> Insertar { get; }

    /// <summary>Operación de extracción.</summary>
    public Func<int> Extraer { get; }

    /// <summary>Operación Peek.</summary>
    public Func<int> Consultar { get; }

    /// <summary>IsEmpty.</summary>
    public Func<bool> EstaVacia { get; }

    /// <summary>IsFull.</summary>
    public Func<bool> EstaLlena { get; }

    /// <summary>Representación textual del arreglo interno.</summary>
    public Func<string> Estado { get; }

    /// <summary>Adapta una <see cref="PilaEstatica{T}"/>.</summary>
    public static AdaptadorEstructura DePila(PilaEstatica<int> p) =>
        new("Pila estática (LIFO)", "Push", "Pop", p.Push, p.Pop, p.Peek, p.IsEmpty, p.IsFull, p.ObtenerEstado);

    /// <summary>Adapta una <see cref="ColaSimpleEstatica{T}"/>.</summary>
    public static AdaptadorEstructura DeColaSimple(ColaSimpleEstatica<int> c) =>
        new("Cola simple estática (FIFO lineal)", "Enqueue", "Dequeue", c.Enqueue, c.Dequeue, c.Peek, c.IsEmpty, c.IsFull, c.ObtenerEstado);

    /// <summary>Adapta una <see cref="ColaCircularEstatica{T}"/>.</summary>
    public static AdaptadorEstructura DeColaCircular(ColaCircularEstatica<int> c) =>
        new("Cola circular estática (FIFO modular)", "Enqueue", "Dequeue", c.Enqueue, c.Dequeue, c.Peek, c.IsEmpty, c.IsFull, c.ObtenerEstado);
}
