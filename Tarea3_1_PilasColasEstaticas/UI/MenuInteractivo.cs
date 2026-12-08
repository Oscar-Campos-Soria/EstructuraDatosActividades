using System;
using Tarea3_1_PilasColasEstaticas.Estructuras;

namespace Tarea3_1_PilasColasEstaticas.UI;

/// <summary>Menú interactivo para operar manualmente cada estructura estática.</summary>
public static class MenuInteractivo
{
    /// <summary>Bucle del menú principal. Termina con la opción 0 o al llegar a EOF.</summary>
    public static void Ejecutar()
    {
        while (true)
        {
            Consola.Titulo("TAREA 3.1 · PILAS Y COLAS ESTÁTICAS (arreglos T[] de capacidad fija)");
            Console.WriteLine("  1. Pila estática           (Push / Pop / Peek)");
            Console.WriteLine("  2. Cola simple estática    (Enqueue / Dequeue lineal)");
            Console.WriteLine("  3. Cola circular estática  (Enqueue / Dequeue modular)");
            Console.WriteLine("  4. Demostración automática de casos límite (Overflow, Underflow, Simple vs Circular)");
            Console.WriteLine("  0. Salir");

            int? opcion = Consola.LeerEntero("Opción: ", 0, 4);
            if (opcion is null or 0)
            {
                Console.WriteLine("Fin del programa.");
                return;
            }

            if (opcion == 4)
            {
                DemoAutomatica.Ejecutar();
                continue;
            }

            int? capacidad = Consola.LeerEntero("Capacidad del arreglo (1-20): ", 1, 20);
            if (capacidad is null)
            {
                return;
            }

            AdaptadorEstructura estructura = opcion switch
            {
                1 => AdaptadorEstructura.DePila(new PilaEstatica<int>(capacidad.Value)),
                2 => AdaptadorEstructura.DeColaSimple(new ColaSimpleEstatica<int>(capacidad.Value)),
                _ => AdaptadorEstructura.DeColaCircular(new ColaCircularEstatica<int>(capacidad.Value)),
            };

            if (!SubMenu(estructura))
            {
                return;  // EOF dentro del submenú
            }
        }
    }

    /// <summary>Submenú de operaciones. Devuelve <c>false</c> si se alcanzó EOF.</summary>
    private static bool SubMenu(AdaptadorEstructura e)
    {
        Console.WriteLine();
        Console.WriteLine(e.Estado());

        while (true)
        {
            Consola.Subtitulo(e.Nombre);
            Console.WriteLine($"  1. {e.VerboInsertar}   2. {e.VerboExtraer}   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver");
            int? op = Consola.LeerEntero("Operación: ", 0, 5);
            if (op is null)
            {
                return false;
            }

            try
            {
                switch (op)
                {
                    case 0:
                        return true;

                    case 1:
                        int? valor = Consola.LeerEntero("Valor entero a insertar: ", int.MinValue, int.MaxValue);
                        if (valor is null)
                        {
                            return false;
                        }

                        e.Insertar(valor.Value);
                        Consola.Exito($"{e.VerboInsertar}({valor}) correcto.");
                        break;

                    case 2:
                        Consola.Exito($"{e.VerboExtraer}() → {e.Extraer()}");
                        break;

                    case 3:
                        Consola.Exito($"Peek() → {e.Consultar()}");
                        break;

                    case 4:
                        Consola.Exito($"IsEmpty() = {e.EstaVacia()}   IsFull() = {e.EstaLlena()}");
                        break;
                }
            }
            catch (DesbordamientoException ex)
            {
                Consola.Error(ex.Message);
            }
            catch (SubdesbordamientoException ex)
            {
                Consola.Error(ex.Message);
            }

            Console.WriteLine(e.Estado());
        }
    }
}
