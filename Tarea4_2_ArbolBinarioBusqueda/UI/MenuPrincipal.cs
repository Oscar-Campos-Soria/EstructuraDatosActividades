using System.Globalization;
using Tarea4_2_ArbolBinarioBusqueda.Estructuras;

namespace Tarea4_2_ArbolBinarioBusqueda.UI;

/// <summary>Menú interactivo sobre un <c>ArbolBinarioBusqueda&lt;int&gt;</c>.</summary>
public static class MenuPrincipal
{
    /// <summary>Bucle principal. Termina con 0 o en EOF.</summary>
    public static void Ejecutar()
    {
        var arbol = new ArbolBinarioBusqueda<int>();
        while (true)
        {
            Consola.Titulo($"TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: {arbol.Count} · altura: {arbol.Altura()}");
            Console.WriteLine("  1. Insertar valores (uno o varios, separados por espacio o coma)");
            Console.WriteLine("  2. Buscar un valor (ruta y comparaciones)");
            Console.WriteLine("  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)");
            Console.WriteLine("  4. Recorridos: preorden, inorden, postorden y por niveles");
            Console.WriteLine("  5. Ver árbol (vertical + jerárquico)");
            Console.WriteLine("  6. Estadísticas e integridad");
            Console.WriteLine("  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)");
            Console.WriteLine("  8. Vaciar árbol");
            Console.WriteLine("  9. Ejecutar suite de pruebas automatizadas");
            Console.WriteLine("  0. Salir");

            int? opcion = Consola.LeerEntero("Opción: ", 0, 9);
            switch (opcion)
            {
                case null:
                case 0:
                    Console.WriteLine("Fin del programa.");
                    return;
                case 1:
                    if (!Insertar(arbol))
                    {
                        return;
                    }

                    break;
                case 2:
                    if (!Buscar(arbol))
                    {
                        return;
                    }

                    break;
                case 3:
                    if (!Eliminar(arbol))
                    {
                        return;
                    }

                    break;
                case 4:
                    Vistas.MostrarRecorridos(arbol);
                    break;
                case 5:
                    Vistas.MostrarArbol(arbol);
                    break;
                case 6:
                    Vistas.MostrarEstadisticas(arbol);
                    break;
                case 7:
                    arbol.Limpiar();
                    arbol.InsertarVarios(Vistas.Ejemplo);
                    Consola.Exito($"Árbol de ejemplo cargado ({arbol.Count} nodos).");
                    Vistas.MostrarArbol(arbol);
                    break;
                case 8:
                    arbol.Limpiar();
                    Consola.Exito("Árbol vaciado.");
                    break;
                case 9:
                    PruebasABB.Ejecutar();
                    break;
            }
        }
    }

    private static bool Insertar(ArbolBinarioBusqueda<int> arbol)
    {
        string? texto = Consola.Leer("Valores enteros: ");
        if (texto is null)
        {
            return false;
        }

        foreach (string parte in texto.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(parte, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
            {
                Consola.Error($"'{parte}' no es un entero; se omite.");
                continue;
            }

            ResultadoInsercion r = arbol.Insertar(v);
            if (r.Insertado)
            {
                Consola.Exito($"Insertar({v}) → nivel {r.Nivel}, {(r.Lado == "raíz" ? "raíz" : $"hijo {r.Lado} de {r.Padre}")}, {r.Comparaciones} comparación(es)");
            }
            else
            {
                Consola.Error($"Insertar({v}) → duplicado (ya existe en el nivel {r.Nivel}); no se modifica el árbol.");
            }
        }

        Vistas.MostrarArbol(arbol, incluirJerarquico: false);
        return true;
    }

    private static bool Buscar(ArbolBinarioBusqueda<int> arbol)
    {
        int? v = Consola.LeerEntero("Valor a buscar: ", int.MinValue, int.MaxValue);
        if (v is null)
        {
            return false;
        }

        ResultadoBusqueda<int> r = arbol.Buscar(v.Value);
        string ruta = r.Ruta.Count == 0 ? "(árbol vacío)" : string.Join(" → ", r.Ruta);
        if (r.Encontrado)
        {
            Consola.Exito($"{v} encontrado en el nivel {r.Nivel}. Ruta: {ruta}. Comparaciones: {r.Comparaciones}.");
        }
        else
        {
            Consola.Error($"{v} no existe. Ruta: {ruta} → null. Comparaciones: {r.Comparaciones}.");
        }

        return true;
    }

    private static bool Eliminar(ArbolBinarioBusqueda<int> arbol)
    {
        int? v = Consola.LeerEntero("Valor a eliminar: ", int.MinValue, int.MaxValue);
        int? e = v is null ? null : Consola.LeerEntero("Si tiene dos hijos usar (1 = sucesor inorden, 2 = predecesor inorden): ", 1, 2);
        if (v is null || e is null)
        {
            return false;
        }

        ResultadoEliminacion<int> r = arbol.Eliminar(v.Value, e == 1 ? EstrategiaReemplazo.SucesorInorden : EstrategiaReemplazo.PredecesorInorden);
        if (!r.Eliminado)
        {
            Consola.Error($"{v} no existe en el árbol ({r.Comparaciones} comparaciones).");
            return true;
        }

        string detalle = r.Caso switch
        {
            CasoEliminacion.Hoja => "se desconectó del padre",
            CasoEliminacion.DosHijos => $"se reemplazó por su {(e == 1 ? "sucesor" : "predecesor")} inorden {r.Reemplazo}",
            _ => $"su único hijo {r.Reemplazo} ocupó su lugar",
        };
        Consola.Exito($"Eliminado {v}: {Vistas.Describir(r.Caso)} → {detalle}. Integridad: {(arbol.VerificarPropiedadABB() ? "OK" : "ROTA")}");
        Vistas.MostrarArbol(arbol, incluirJerarquico: false);
        return true;
    }
}
