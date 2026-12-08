using Tarea4_2_ArbolBinarioBusqueda.Estructuras;

namespace Tarea4_2_ArbolBinarioBusqueda.UI;

/// <summary>Presentación en consola del árbol y de sus métricas.</summary>
public static class Vistas
{
    /// <summary>Datos de ejemplo: generan un ABB de altura 3 con los tres casos de eliminación disponibles.</summary>
    public static readonly int[] Ejemplo = [50, 30, 70, 20, 40, 60, 80, 35, 45, 65];

    /// <summary>Imprime el árbol en formato vertical (si cabe) y jerárquico.</summary>
    public static void MostrarArbol<T>(ArbolBinarioBusqueda<T> arbol, bool incluirJerarquico = true) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(arbol);
        string? vertical = arbol.DibujarVertical();
        if (vertical is not null)
        {
            Console.WriteLine(Sangrar(vertical));
        }

        if (incluirJerarquico || vertical is null)
        {
            if (vertical is not null)
            {
                Console.WriteLine();
            }

            Console.WriteLine(Sangrar(arbol.DibujarJerarquico()));
        }
    }

    /// <summary>Imprime los cuatro recorridos.</summary>
    public static void MostrarRecorridos<T>(ArbolBinarioBusqueda<T> arbol) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(arbol);
        Console.WriteLine($"  Preorden  (R-I-D): {Unir(arbol.Preorden())}");
        Console.WriteLine($"  Inorden   (I-R-D): {Unir(arbol.Inorden())}   ← ascendente");
        Console.WriteLine($"  Postorden (I-D-R): {Unir(arbol.Postorden())}");
        Console.WriteLine($"  Por niveles (BFS): {Unir(arbol.PorNiveles())}");
    }

    /// <summary>Imprime las métricas del árbol.</summary>
    public static void MostrarEstadisticas<T>(ArbolBinarioBusqueda<T> arbol) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(arbol);
        int hojas = arbol.ContarHojas();
        Console.WriteLine($"  Nodos (Count) = {arbol.Count}   Nodos contados = {arbol.ContarNodos()}   Hojas = {hojas}   " +
                          $"Internos = {arbol.Count - hojas}");
        Console.WriteLine($"  Altura = {arbol.Altura()} (en aristas; niveles = {arbol.Altura() + 1})" +
                          (arbol.EstaVacio ? string.Empty : $"   Mínimo = {arbol.Minimo()}   Máximo = {arbol.Maximo()}"));
        int n = arbol.Count;
        if (n > 0)
        {
            int optima = (int)Math.Floor(Math.Log2(n));
            Console.WriteLine($"  Altura mínima posible para n = {n}: ⌊log2 n⌋ = {optima}   ·   máxima (degenerado): n − 1 = {n - 1}");
        }

        Console.WriteLine($"  Propiedad ABB verificada: {(arbol.VerificarPropiedadABB() ? "OK" : "ROTA")}");
    }

    /// <summary>Une una secuencia con espacios.</summary>
    public static string Unir<T>(IEnumerable<T> datos) => string.Join(" ", datos);

    /// <summary>Descripción legible de un caso de eliminación.</summary>
    public static string Describir(CasoEliminacion caso) => caso switch
    {
        CasoEliminacion.Hoja => "Caso 1 · nodo hoja",
        CasoEliminacion.UnHijoIzquierdo => "Caso 2 · un solo hijo (izquierdo)",
        CasoEliminacion.UnHijoDerecho => "Caso 2 · un solo hijo (derecho)",
        CasoEliminacion.DosHijos => "Caso 3 · dos hijos",
        _ => "no encontrado",
    };

    private static string Sangrar(string texto) => "    " + texto.Replace("\n", "\n    ", StringComparison.Ordinal);
}
