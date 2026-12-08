using Tarea3_2_EstructurasDinamicas.Estructuras;

namespace Tarea3_2_EstructurasDinamicas.UI;

/// <summary>Menú principal y submenú interactivo de la lista doblemente enlazada.</summary>
public static class MenuPrincipal
{
    /// <summary>Bucle principal. Termina con 0 o en EOF.</summary>
    public static void Ejecutar()
    {
        while (true)
        {
            Consola.Titulo("TAREA 3.2 · ESTRUCTURAS DINÁMICAS (nodos en el Heap)");
            Console.WriteLine("  1. Lista doblemente enlazada propia · modo interactivo");
            Console.WriteLine("  2. Lista doblemente enlazada propia · demostración automática con verificaciones");
            Console.WriteLine("  3. Colecciones nativas de .NET: Stack<T>, Queue<T>, LinkedList<T>");
            Console.WriteLine("  4. Medición empírica: memoria, localidad de caché y presión del GC");
            Console.WriteLine("  0. Salir");

            int? opcion = Consola.LeerEntero("Opción: ", 0, 4);
            switch (opcion)
            {
                case null:
                case 0:
                    Console.WriteLine("Fin del programa.");
                    return;
                case 1:
                    if (!ListaInteractiva())
                    {
                        return;
                    }

                    break;
                case 2:
                    DemoListaDoble.Ejecutar();
                    break;
                case 3:
                    DemoColeccionesNativas.Ejecutar();
                    break;
                case 4:
                    MedicionMemoria.Ejecutar();
                    break;
            }
        }
    }

    /// <summary>Submenú de la lista propia. Devuelve <c>false</c> en EOF.</summary>
    private static bool ListaInteractiva()
    {
        var lista = new ListaDoblementeEnlazada<string>();
        while (true)
        {
            Consola.Subtitulo("ListaDoblementeEnlazada<string>");
            DemoListaDoble.Mostrar(lista);
            Console.WriteLine("  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición");
            Console.WriteLine("  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver");
            int? op = Consola.LeerEntero("Operación: ", 0, 6);
            if (op is null)
            {
                return false;
            }

            if (op == 0)
            {
                return true;
            }

            try
            {
                switch (op)
                {
                    case 1:
                    {
                        string? v = Consola.Leer("Valor: ");
                        if (v is null)
                        {
                            return false;
                        }

                        lista.InsertarAlInicio(v);
                        Consola.Exito($"InsertarAlInicio(\"{v}\")");
                        break;
                    }

                    case 2:
                    {
                        string? v = Consola.Leer("Valor: ");
                        if (v is null)
                        {
                            return false;
                        }

                        lista.InsertarAlFinal(v);
                        Consola.Exito($"InsertarAlFinal(\"{v}\")");
                        break;
                    }

                    case 3:
                    {
                        int? p = Consola.LeerEntero($"Posición (0-{lista.Count}): ", 0, lista.Count);
                        string? v = p is null ? null : Consola.Leer("Valor: ");
                        if (p is null || v is null)
                        {
                            return false;
                        }

                        lista.InsertarEnPosicion(p.Value, v);
                        Consola.Exito($"InsertarEnPosicion({p}, \"{v}\")");
                        break;
                    }

                    case 4:
                    {
                        string? v = Consola.Leer("Valor a eliminar: ");
                        if (v is null)
                        {
                            return false;
                        }

                        if (lista.EliminarPorValor(v))
                        {
                            Consola.Exito($"Se eliminó \"{v}\".");
                        }
                        else
                        {
                            Consola.Error($"\"{v}\" no está en la lista.");
                        }

                        break;
                    }

                    case 5:
                    {
                        if (lista.EstaVacia)
                        {
                            Consola.Error("La lista está vacía: no hay posiciones que eliminar.");
                            break;
                        }

                        int? p = Consola.LeerEntero($"Posición (0-{lista.Count - 1}): ", 0, lista.Count - 1);
                        if (p is null)
                        {
                            return false;
                        }

                        Consola.Exito($"EliminarEnPosicion({p}) → \"{lista.EliminarEnPosicion(p.Value)}\"");
                        break;
                    }

                    case 6:
                    {
                        string? v = Consola.Leer("Valor a buscar: ");
                        if (v is null)
                        {
                            return false;
                        }

                        int i = lista.Buscar(v);
                        if (i >= 0)
                        {
                            Consola.Exito($"Buscar(\"{v}\") → índice {i}");
                        }
                        else
                        {
                            Consola.Error($"Buscar(\"{v}\") → -1 (no encontrado)");
                        }

                        break;
                    }
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Consola.Error(ex.Message);
            }
        }
    }
}
