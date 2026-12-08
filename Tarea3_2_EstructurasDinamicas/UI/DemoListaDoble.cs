using Tarea3_2_EstructurasDinamicas.Estructuras;

namespace Tarea3_2_EstructurasDinamicas.UI;

/// <summary>
/// Demostración automática y verificable de <see cref="ListaDoblementeEnlazada{T}"/>: cada
/// operación imprime la lista resultante, ambos recorridos y el resultado de la verificación
/// de integridad de enlaces.
/// </summary>
public static class DemoListaDoble
{
    private static int _pruebas;
    private static int _aprobadas;

    /// <summary>Ejecuta la demostración completa.</summary>
    public static void Ejecutar()
    {
        _pruebas = 0;
        _aprobadas = 0;
        Consola.Titulo("DEMO · ListaDoblementeEnlazada<string> (implementación propia)");
        var lista = new ListaDoblementeEnlazada<string>();
        Mostrar(lista);

        Consola.Subtitulo("Inserción al final (O(1) gracias a la referencia Ultimo)");
        lista.InsertarAlFinal("B");
        lista.InsertarAlFinal("C");
        lista.InsertarAlFinal("E");
        Comprobar("InsertarAlFinal B, C, E", lista, "B C E");

        Consola.Subtitulo("Inserción al inicio (O(1))");
        lista.InsertarAlInicio("A");
        Comprobar("InsertarAlInicio A", lista, "A B C E");

        Consola.Subtitulo("Inserción por posición (recorre desde el extremo más cercano)");
        lista.InsertarEnPosicion(3, "D");
        Comprobar("InsertarEnPosicion(3, D)", lista, "A B C D E");
        lista.InsertarEnPosicion(0, "Inicio");
        Comprobar("InsertarEnPosicion(0, Inicio)  → equivale a InsertarAlInicio", lista, "Inicio A B C D E");
        lista.InsertarEnPosicion(lista.Count, "Fin");
        Comprobar("InsertarEnPosicion(Count, Fin) → equivale a InsertarAlFinal", lista, "Inicio A B C D E Fin");

        Consola.Subtitulo("Búsqueda y acceso");
        Verificar("Buscar(\"D\") == 4", lista.Buscar("D") == 4, $"→ {lista.Buscar("D")}");
        Verificar("Buscar(\"Z\") == -1 (no existe)", lista.Buscar("Z") == -1, $"→ {lista.Buscar("Z")}");
        Verificar("ObtenerEn(5) == \"E\"", lista.ObtenerEn(5) == "E", $"→ {lista.ObtenerEn(5)}");
        Verificar("Contiene(\"Fin\")", lista.Contiene("Fin"), $"→ {lista.Contiene("Fin")}");

        Consola.Subtitulo("Eliminación por valor");
        Verificar("EliminarPorValor(\"C\") (nodo intermedio)", lista.EliminarPorValor("C"), "→ True");
        Comprobar("tras eliminar C", lista, "Inicio A B D E Fin");
        Verificar("EliminarPorValor(\"Inicio\") (primer nodo)", lista.EliminarPorValor("Inicio"), "→ True");
        Verificar("EliminarPorValor(\"Fin\") (último nodo)", lista.EliminarPorValor("Fin"), "→ True");
        Verificar("EliminarPorValor(\"Z\") devuelve False", !lista.EliminarPorValor("Z"), "→ False");
        Comprobar("tras eliminar extremos", lista, "A B D E");

        Consola.Subtitulo("Eliminación por posición");
        string eliminado = lista.EliminarEnPosicion(1);
        Verificar("EliminarEnPosicion(1) == \"B\"", eliminado == "B", $"→ {eliminado}");
        Comprobar("tras EliminarEnPosicion(1)", lista, "A D E");

        Consola.Subtitulo("Casos límite");
        try
        {
            lista.EliminarEnPosicion(10);
            Verificar("EliminarEnPosicion(10) lanza excepción", false, "no lanzó");
        }
        catch (ArgumentOutOfRangeException)
        {
            Verificar("EliminarEnPosicion(10) lanza ArgumentOutOfRangeException", true, "→ capturada");
        }

        try
        {
            lista.InsertarEnPosicion(-1, "X");
            Verificar("InsertarEnPosicion(-1) lanza excepción", false, "no lanzó");
        }
        catch (ArgumentOutOfRangeException)
        {
            Verificar("InsertarEnPosicion(-1) lanza ArgumentOutOfRangeException", true, "→ capturada");
        }

        while (!lista.EstaVacia)
        {
            lista.EliminarEnPosicion(0);
        }

        Comprobar("vaciar con EliminarEnPosicion(0) repetido", lista, "");
        Verificar("Primero == null && Ultimo == null", lista.Primero is null && lista.Ultimo is null, "→ True");
        lista.InsertarAlFinal("Único");
        Comprobar("insertar en lista vacía (Primero == Ultimo)", lista, "Único");
        Verificar("ReferenceEquals(Primero, Ultimo)", ReferenceEquals(lista.Primero, lista.Ultimo), "→ True");

        Console.WriteLine();
        if (_aprobadas == _pruebas)
        {
            Consola.Exito($"Resultado: {_aprobadas}/{_pruebas} verificaciones aprobadas.");
        }
        else
        {
            Consola.Error($"Resultado: {_aprobadas}/{_pruebas} verificaciones aprobadas.");
        }
    }

    /// <summary>Imprime la lista, sus dos recorridos y la verificación de integridad.</summary>
    public static void Mostrar<T>(ListaDoblementeEnlazada<T> lista)
    {
        Console.WriteLine($"  Lista      : {lista}");
        Console.WriteLine($"  Adelante → : {string.Join(" ", lista.RecorrerHaciaAdelante())}");
        Console.WriteLine($"  ← Atrás    : {string.Join(" ", lista.RecorrerHaciaAtras())}");
        Console.WriteLine($"  Count = {lista.Count}   Primero = {lista.Primero?.ToString() ?? "null"}   " +
                          $"Ultimo = {lista.Ultimo?.ToString() ?? "null"}   Integridad = {(lista.VerificarIntegridad() ? "OK" : "ROTA")}");
    }

    private static void Comprobar(string descripcion, ListaDoblementeEnlazada<string> lista, string esperado)
    {
        Consola.Operacion(descripcion);
        Mostrar(lista);
        string adelante = string.Join(" ", lista.RecorrerHaciaAdelante());
        string atras = string.Join(" ", lista.RecorrerHaciaAtras().Reverse());
        Verificar($"esperado [{esperado}] en ambos sentidos", adelante == esperado && atras == esperado && lista.VerificarIntegridad(), "");
    }

    private static void Verificar(string descripcion, bool condicion, string detalle)
    {
        _pruebas++;
        if (condicion)
        {
            _aprobadas++;
            Consola.Exito($"{descripcion} {detalle}".TrimEnd());
        }
        else
        {
            Consola.Error($"FALLÓ: {descripcion} {detalle}".TrimEnd());
        }
    }
}
