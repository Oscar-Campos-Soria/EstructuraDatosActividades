using System;
using Tarea3_1_PilasColasEstaticas.Estructuras;

namespace Tarea3_1_PilasColasEstaticas.UI;

/// <summary>
/// Demostración no interactiva y determinista de los casos límite:
/// <list type="number">
/// <item>Underflow y Overflow en la pila estática.</item>
/// <item>Underflow y Overflow en las colas.</item>
/// <item>Cola simple vs. cola circular: llenar, vaciar parcialmente y volver a insertar.</item>
/// </list>
/// </summary>
public static class DemoAutomatica
{
    /// <summary>Ejecuta las tres partes de la demostración.</summary>
    public static void Ejecutar()
    {
        DemoPila();
        DemoSimpleVsCircular();
        Resumen();
    }

    private static void DemoPila()
    {
        Consola.Titulo("DEMO 1 · PilaEstatica<int> con capacidad 4");
        var pila = new PilaEstatica<int>(4);
        pila.ImprimirEstado();

        Consola.Subtitulo("Caso límite: Underflow (Pop y Peek sobre pila vacía)");
        Intentar("Pop()", () => Console.WriteLine($"  → {pila.Pop()}"));
        Intentar("Peek()", () => Console.WriteLine($"  → {pila.Peek()}"));

        Consola.Subtitulo("Llenado: Push(10), Push(20), Push(30), Push(40)");
        foreach (int v in new[] { 10, 20, 30, 40 })
        {
            Intentar($"Push({v})", () => pila.Push(v));
        }

        pila.ImprimirEstado();

        Consola.Subtitulo("Caso límite: Overflow (Push sobre pila llena)");
        Intentar("Push(50)", () => pila.Push(50));
        pila.ImprimirEstado();

        Consola.Subtitulo("LIFO: Pop() x2 devuelve primero el último insertado");
        Intentar("Pop()", () => Consola.Exito($"Pop() → {pila.Pop()}"));
        Intentar("Pop()", () => Consola.Exito($"Pop() → {pila.Pop()}"));
        Intentar("Peek()", () => Consola.Exito($"Peek() → {pila.Peek()}"));
        Intentar("Push(60)", () => pila.Push(60));
        pila.ImprimirEstado();
    }

    private static void DemoSimpleVsCircular()
    {
        const int capacidad = 5;
        Consola.Titulo($"DEMO 2 · Cola simple vs. cola circular (capacidad {capacidad})");
        var simple = new ColaSimpleEstatica<int>(capacidad);
        var circular = new ColaCircularEstatica<int>(capacidad);

        Consola.Subtitulo("Caso límite: Underflow en ambas colas recién creadas");
        Intentar("simple.Dequeue()", () => simple.Dequeue());
        Intentar("circular.Peek()", () => circular.Peek());

        Consola.Subtitulo("Paso 1 · LLENAR: Enqueue(1..5) en ambas colas");
        for (int v = 1; v <= capacidad; v++)
        {
            simple.Enqueue(v);
            circular.Enqueue(v);
        }

        Consola.Exito("Se encolaron 1, 2, 3, 4, 5 en ambas.");
        simple.ImprimirEstado();
        circular.ImprimirEstado();

        Consola.Subtitulo("Caso límite: Overflow real (ambas llenas)");
        Intentar("simple.Enqueue(6)", () => simple.Enqueue(6));
        Intentar("circular.Enqueue(6)", () => circular.Enqueue(6));

        Consola.Subtitulo("Paso 2 · VACIAR PARCIALMENTE: Dequeue() x3 en ambas");
        for (int i = 0; i < 3; i++)
        {
            int a = simple.Dequeue();
            int b = circular.Dequeue();
            Consola.Exito($"simple.Dequeue() → {a}    circular.Dequeue() → {b}");
        }

        simple.ImprimirEstado();
        circular.ImprimirEstado();
        Consola.Nota("Ambas tienen 2 elementos y 3 casillas libres... pero no se comportan igual:");

        Consola.Subtitulo("Paso 3 · VOLVER A INSERTAR: Enqueue(6), Enqueue(7), Enqueue(8)");
        foreach (int v in new[] { 6, 7, 8 })
        {
            Intentar($"simple.Enqueue({v})", () => simple.Enqueue(v));
            Intentar($"circular.Enqueue({v})", () => circular.Enqueue(v));
        }

        simple.ImprimirEstado();
        Consola.Nota($"Cola simple: {simple.CasillasDesperdiciadas} casillas libres desperdiciadas; rear no puede retroceder (falsa saturación).");
        circular.ImprimirEstado();
        Consola.Nota("Cola circular: rear = (4 + 1) % 5 = 0 → reutilizó las casillas [0], [1], [2].");

        Consola.Subtitulo("Caso límite: Overflow real en la circular (count = capacidad)");
        Intentar("circular.Enqueue(9)", () => circular.Enqueue(9));

        Consola.Subtitulo("Paso 4 · VACIAR TOTALMENTE y provocar Underflow");
        Console.Write("  simple   : ");
        while (!simple.IsEmpty())
        {
            Console.Write($"{simple.Dequeue()} ");
        }

        Console.WriteLine();
        Console.Write("  circular : ");
        while (!circular.IsEmpty())
        {
            Console.Write($"{circular.Dequeue()} ");
        }

        Console.WriteLine();
        Intentar("simple.Dequeue()", () => simple.Dequeue());
        Intentar("circular.Dequeue()", () => circular.Dequeue());
        simple.ImprimirEstado();
        Intentar("simple.Enqueue(10)", () => simple.Enqueue(10));
        Consola.Nota("La cola simple quedó vacía Y llena a la vez (front = 5 > rear = 4, rear = capacidad - 1): inutilizable.");
        circular.ImprimirEstado();
        Intentar("circular.Enqueue(10)", () => circular.Enqueue(10));
        circular.ImprimirEstado();
    }

    private static void Resumen()
    {
        Consola.Titulo("RESUMEN");
        Console.WriteLine("  ┌──────────────────────────┬──────────────────────────┬──────────────────────────┐");
        Console.WriteLine("  │ Aspecto                  │ Cola simple (lineal)     │ Cola circular (modular)  │");
        Console.WriteLine("  ├──────────────────────────┼──────────────────────────┼──────────────────────────┤");
        Console.WriteLine("  │ Avance de punteros       │ i + 1 (solo crece)       │ (i + 1) % capacidad      │");
        Console.WriteLine("  │ Condición de lleno       │ rear == capacidad - 1    │ count == capacidad       │");
        Console.WriteLine("  │ Reutiliza casillas       │ No (falsa saturación)    │ Sí                       │");
        Console.WriteLine("  │ Enqueue / Dequeue / Peek │ O(1) / O(1) / O(1)       │ O(1) / O(1) / O(1)       │");
        Console.WriteLine("  │ Inserciones totales (ej.)│ 5 (luego inutilizable)   │ ilimitadas (≤ 5 a la vez)│");
        Console.WriteLine("  └──────────────────────────┴──────────────────────────┴──────────────────────────┘");
    }

    /// <summary>Ejecuta una operación mostrando si tuvo éxito o qué caso límite disparó.</summary>
    private static void Intentar(string descripcion, Action accion)
    {
        Consola.Operacion(descripcion);
        try
        {
            accion();
        }
        catch (DesbordamientoException ex)
        {
            Consola.Error("[OVERFLOW] " + ex.Message);
        }
        catch (SubdesbordamientoException ex)
        {
            Consola.Error("[UNDERFLOW] " + ex.Message);
        }
    }
}
