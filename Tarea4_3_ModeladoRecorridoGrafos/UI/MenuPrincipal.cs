using Tarea4_3_ModeladoRecorridoGrafos.Datos;
using Tarea4_3_ModeladoRecorridoGrafos.Grafos;

namespace Tarea4_3_ModeladoRecorridoGrafos.UI;

/// <summary>Menú interactivo y demostración del sistema de optimización de rutas.</summary>
public static class MenuPrincipal
{
    /// <summary>Bucle principal. Termina con 0 o en EOF.</summary>
    public static void Ejecutar()
    {
        GrafoPonderado g = RedLogistica.Construir();
        while (true)
        {
            Consola.Titulo($"TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = {g.CantidadVertices}, |E| = {g.CantidadAristas}");
            Console.WriteLine("  1. Mapa / topología de la red");
            Console.WriteLine("  2. Lista de adyacencia");
            Console.WriteLine("  3. Matriz de adyacencia");
            Console.WriteLine("  4. Ruta óptima entre dos ciudades (con traza)");
            Console.WriteLine("  5. Traza completa de Dijkstra desde un origen (todos los destinos)");
            Console.WriteLine("  6. Tabla de rutas óptimas desde un origen");
            Console.WriteLine("  7. Matriz de distancias mínimas (todos los pares)");
            Console.WriteLine("  8. Pruebas de validación");
            Console.WriteLine("  0. Salir");

            int? opcion = Consola.LeerEntero("Opción: ", 0, 8);
            switch (opcion)
            {
                case null:
                case 0:
                    Console.WriteLine("Fin del programa.");
                    return;
                case 1:
                    VistasGrafo.MostrarTopologia(g);
                    break;
                case 2:
                    VistasGrafo.MostrarListaAdyacencia(g);
                    break;
                case 3:
                    VistasGrafo.MostrarMatrizAdyacencia(g);
                    break;
                case 4:
                {
                    int? o = ElegirCiudad(g, "Origen");
                    int? d = o is null ? null : ElegirCiudad(g, "Destino");
                    if (o is null || d is null)
                    {
                        return;
                    }

                    ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, o.Value, d.Value);
                    VistasGrafo.MostrarTraza(g, r);
                    VistasGrafo.MostrarRuta(g, r, d.Value);
                    break;
                }

                case 5:
                case 6:
                {
                    int? o = ElegirCiudad(g, "Origen");
                    if (o is null)
                    {
                        return;
                    }

                    ResultadoDijkstra r = AlgoritmoDijkstra.Ejecutar(g, o.Value);
                    if (opcion == 5)
                    {
                        VistasGrafo.MostrarTraza(g, r);
                    }

                    VistasGrafo.MostrarTodasLasRutas(g, r);
                    break;
                }

                case 7:
                    VistasGrafo.MostrarTodosLosPares(g);
                    break;
                case 8:
                    PruebasGrafo.Ejecutar();
                    break;
            }
        }
    }

    /// <summary>
    /// Demostración no interactiva: topología, ambas representaciones, traza completa desde Monclova,
    /// ruta Monclova → San Luis Potosí, tabla de rutas y matriz de todos los pares.
    /// </summary>
    public static void Demo()
    {
        GrafoPonderado g = RedLogistica.Construir();
        Consola.Titulo("SISTEMA DE OPTIMIZACIÓN DE RUTAS DE DISTRIBUCIÓN LOGÍSTICA · Demostración");
        VistasGrafo.MostrarTopologia(g);
        VistasGrafo.MostrarListaAdyacencia(g);
        VistasGrafo.MostrarMatrizAdyacencia(g);

        int mcv = g.IndiceDe("MCV");
        ResultadoDijkstra completo = AlgoritmoDijkstra.Ejecutar(g, mcv);
        VistasGrafo.MostrarTraza(g, completo);
        VistasGrafo.MostrarTodasLasRutas(g, completo);
        VistasGrafo.MostrarRuta(g, completo, g.IndiceDe("SLP"));

        Consola.Titulo("CONSULTA PUNTUAL CON PARADA TEMPRANA · Piedras Negras → Zacatecas");
        int png = g.IndiceDe("PNG"), zac = g.IndiceDe("ZAC");
        ResultadoDijkstra puntual = AlgoritmoDijkstra.Ejecutar(g, png, zac);
        VistasGrafo.MostrarTablaIteraciones(g, puntual);
        VistasGrafo.MostrarRuta(g, puntual, zac);

        VistasGrafo.MostrarTodosLosPares(g);
    }

    private static int? ElegirCiudad(GrafoPonderado g, string rol)
    {
        Console.WriteLine("  " + string.Join("  ", g.Vertices.Select(v => $"{v.Indice}={v.Clave}")));
        while (true)
        {
            string? texto = Consola.Leer($"{rol} (número, clave o nombre): ");
            if (texto is null)
            {
                return null;
            }

            if (int.TryParse(texto, out int i) && i >= 0 && i < g.CantidadVertices)
            {
                return i;
            }

            try
            {
                return g.IndiceDe(texto);
            }
            catch (KeyNotFoundException ex)
            {
                Consola.Error(ex.Message);
            }
        }
    }
}
