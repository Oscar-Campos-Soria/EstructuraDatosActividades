using Tarea3_2_EstructurasDinamicas.UI;

namespace Tarea3_2_EstructurasDinamicas;

/// <summary>
/// Problemas prácticos resueltos con las colecciones genéricas de .NET
/// (<see cref="Stack{T}"/>, <see cref="Queue{T}"/> y <see cref="LinkedList{T}"/>).
/// <para>
/// Nota de implementación: <c>Stack&lt;T&gt;</c> y <c>Queue&lt;T&gt;</c> son <b>dinámicas pero
/// respaldadas por un arreglo</b> que se duplica al llenarse (la cola es circular internamente);
/// <c>LinkedList&lt;T&gt;</c> sí es una lista doblemente enlazada de nodos en el Heap.
/// </para>
/// </summary>
public static class DemoColeccionesNativas
{
    /// <summary>Ejecuta las tres demostraciones.</summary>
    public static void Ejecutar()
    {
        DemoStack();
        DemoQueue();
        DemoLinkedList();
    }

    // ───────────────────────── Stack<T> ─────────────────────────

    /// <summary>
    /// Stack&lt;T&gt;: (1) validar símbolos balanceados en expresiones y (2) "Deshacer" de un editor.
    /// </summary>
    public static void DemoStack()
    {
        Consola.Titulo("Stack<T> · LIFO");

        Consola.Subtitulo("Problema 1: validar paréntesis, corchetes y llaves balanceados");
        string[] expresiones = ["{ a * [ (b + c) - (d / e) ] }", "( [ a + b ) ]", "((x + y)", "f(x) = [g(x)]^2 }"];
        foreach (string expr in expresiones)
        {
            (bool ok, string motivo) = ValidarBalanceo(expr);
            if (ok)
            {
                Consola.Exito($"\"{expr}\" → balanceada");
            }
            else
            {
                Consola.Error($"\"{expr}\" → NO balanceada: {motivo}");
            }
        }

        Consola.Subtitulo("Problema 2: historial Deshacer (Ctrl+Z) de un editor de texto");
        var historial = new Stack<string>();
        string documento = string.Empty;
        foreach (string fragmento in new[] { "Hola", " mundo", " cruel", "!" })
        {
            historial.Push(documento);   // guardar el estado ANTES de modificar
            documento += fragmento;
            Console.WriteLine($"  Escribir \"{fragmento}\" → documento = \"{documento}\"   (Push; Count = {historial.Count})");
        }

        Consola.Nota($"Peek() (estado que restauraría el próximo Deshacer) = \"{historial.Peek()}\"");
        for (int i = 0; i < 2; i++)
        {
            documento = historial.Pop();
            Console.WriteLine($"  Deshacer → documento = \"{documento}\"   (Pop; Count = {historial.Count})");
        }

        historial.Clear();
        bool hayMas = historial.TryPop(out string? _);
        Consola.Nota($"Tras Clear(): TryPop() = {hayMas} → no hay nada que deshacer (sin excepción).");
    }

    /// <summary>Recorre la expresión apilando aperturas y emparejando cierres.</summary>
    public static (bool Ok, string Motivo) ValidarBalanceo(string expresion)
    {
        ArgumentNullException.ThrowIfNull(expresion);
        var pila = new Stack<(char Simbolo, int Posicion)>();
        for (int i = 0; i < expresion.Length; i++)
        {
            char c = expresion[i];
            if (c is '(' or '[' or '{')
            {
                pila.Push((c, i));
            }
            else if (c is ')' or ']' or '}')
            {
                if (!pila.TryPop(out var apertura))
                {
                    return (false, $"'{c}' en la posición {i} no tiene apertura");
                }

                char esperado = apertura.Simbolo switch { '(' => ')', '[' => ']', _ => '}' };
                if (c != esperado)
                {
                    return (false, $"se esperaba '{esperado}' (abre en {apertura.Posicion}) pero llegó '{c}' en {i}");
                }
            }
        }

        return pila.TryPeek(out var pendiente)
            ? (false, $"'{pendiente.Simbolo}' en la posición {pendiente.Posicion} nunca se cerró")
            : (true, string.Empty);
    }

    // ───────────────────────── Queue<T> ─────────────────────────

    /// <summary>Queue&lt;T&gt;: atención de turnos en ventanilla y cola de impresión.</summary>
    public static void DemoQueue()
    {
        Consola.Titulo("Queue<T> · FIFO");
        Consola.Subtitulo("Problema: turnos de atención en una ventanilla (orden de llegada)");

        var turnos = new Queue<string>();
        foreach (string cliente in new[] { "T-001 Ana", "T-002 Luis", "T-003 Marta", "T-004 Jorge" })
        {
            turnos.Enqueue(cliente);
            Console.WriteLine($"  Llega {cliente,-12} → Enqueue   (en espera: {turnos.Count})");
        }

        Consola.Nota($"Peek() → próximo en ser atendido: {turnos.Peek()}");
        Consola.Nota($"Contains(\"T-003 Marta\") = {turnos.Contains("T-003 Marta")}  (O(n))");

        int minuto = 0;
        while (turnos.TryDequeue(out string? atendido))
        {
            minuto += 4;
            Console.WriteLine($"  [min {minuto,2}] Ventanilla atiende a {atendido,-12} (Dequeue; restan {turnos.Count})");
            if (minuto == 8)
            {
                turnos.Enqueue("T-005 Rosa");
                Console.WriteLine("  [min  8] Llega T-005 Rosa → se forma al final (Enqueue)");
            }
        }

        Consola.Nota($"Cola vacía: TryDequeue() = {turnos.TryDequeue(out _)}; Dequeue() lanzaría InvalidOperationException.");
        try
        {
            turnos.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Consola.Error($"Dequeue() sobre cola vacía → {ex.GetType().Name}: {ex.Message}");
        }
    }

    // ───────────────────────── LinkedList<T> ─────────────────────────

    /// <summary>
    /// LinkedList&lt;T&gt;: lista de reproducción con inserciones/eliminaciones O(1) a partir de
    /// un nodo conocido y navegación en ambos sentidos.
    /// </summary>
    public static void DemoLinkedList()
    {
        Consola.Titulo("LinkedList<T> · lista doblemente enlazada nativa");
        Consola.Subtitulo("Problema: lista de reproducción (playlist) editable");

        var playlist = new LinkedList<string>();
        playlist.AddLast("Canción B");
        playlist.AddLast("Canción D");
        playlist.AddFirst("Intro");
        playlist.AddLast("Canción E");
        Imprimir("AddLast B, D · AddFirst Intro · AddLast E", playlist);

        LinkedListNode<string> nodoD = playlist.Find("Canción D")!;           // O(n) una sola vez
        playlist.AddBefore(nodoD, "Canción C");                                 // O(1)
        playlist.AddAfter(playlist.First!, "Canción A");                        // O(1)
        Imprimir("AddBefore(D, C) · AddAfter(First, A)", playlist);

        playlist.Remove(nodoD);                                                 // O(1): ya tenemos el nodo
        playlist.RemoveLast();
        Imprimir("Remove(nodo D) · RemoveLast()", playlist);

        Consola.Subtitulo("Reproducción: siguiente / anterior navegando por los enlaces");
        LinkedListNode<string>? actual = playlist.First;
        string[] acciones = ["▶ siguiente", "▶ siguiente", "◀ anterior", "▶ siguiente", "▶ siguiente", "▶ siguiente"];
        Console.WriteLine($"  Reproduciendo: {actual!.Value}");
        foreach (string accion in acciones)
        {
            LinkedListNode<string>? destino = accion.StartsWith('▶') ? actual.Next : actual.Previous;
            if (destino is null)
            {
                Consola.Nota($"{accion}: fin de la lista (Next == null), se mantiene \"{actual.Value}\"");
                continue;
            }

            actual = destino;
            Console.WriteLine($"  {accion,-12} → {actual.Value}");
        }

        Consola.Subtitulo("Recorrido inverso (Last → Previous)");
        var inverso = new List<string>();
        for (LinkedListNode<string>? n = playlist.Last; n is not null; n = n.Previous)
        {
            inverso.Add(n.Value);
        }

        Console.WriteLine($"  {string.Join(" ← ", inverso)}");
        Consola.Nota($"Count = {playlist.Count}; First = {playlist.First!.Value}; Last = {playlist.Last!.Value}");
    }

    private static void Imprimir(string operacion, LinkedList<string> lista)
    {
        Consola.Operacion(operacion);
        Console.WriteLine($"  null ← {string.Join(" ⇄ ", lista)} → null   (Count = {lista.Count})");
    }
}
