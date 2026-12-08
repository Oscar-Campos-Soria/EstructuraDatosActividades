using System;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;
using Tarea3_3_CasoRealEstructurasLineales.Servicios;

namespace Tarea3_3_CasoRealEstructurasLineales.UI;

/// <summary>Menú interactivo de la torre de control.</summary>
public static class MenuPrincipal
{
    /// <summary>Bucle principal. Termina con 0 o en EOF.</summary>
    public static void Ejecutar()
    {
        var torre = new TorreDeControl();
        while (true)
        {
            Consola.Titulo($"TORRE DE CONTROL · Despacho de aterrizajes y despegues · {torre.Reloj:HH\\:mm} · " +
                           $"en espera: {torre.Cola.Cantidad} · bitácora: {torre.Bitacora.Cantidad}");
            Console.WriteLine("  1. Registrar vuelo");
            Console.WriteLine("  2. Despachar siguiente vuelo (según prioridad)");
            Console.WriteLine("  3. Ver cola de prioridad en tiempo real");
            Console.WriteLine("  4. Consultar historial (pila bitácora)");
            Console.WriteLine("  5. Consultar última operación (cima de la pila)");
            Console.WriteLine("  6. Revertir / auditar último despacho");
            Console.WriteLine("  7. Estadísticas de despacho");
            Console.WriteLine("  8. Simulación automática (múltiples vuelos y prioridades)");
            Console.WriteLine("  9. Ejecutar casos de prueba automatizados");
            Console.WriteLine("  0. Salir");

            int? opcion = Consola.LeerEntero("Opción: ", 0, 9);
            switch (opcion)
            {
                case null:
                case 0:
                    Console.WriteLine("Torre fuera de servicio. Fin del programa.");
                    return;
                case 1:
                    if (!Registrar(torre))
                    {
                        return;
                    }

                    break;
                case 2:
                    Mostrar(torre.DespacharSiguiente());
                    break;
                case 3:
                    Vistas.MostrarCola(torre);
                    break;
                case 4:
                    Vistas.MostrarBitacora(torre);
                    break;
                case 5:
                    Vistas.MostrarUltimaOperacion(torre);
                    break;
                case 6:
                    Vistas.MostrarUltimaOperacion(torre);
                    Mostrar(torre.RevertirUltimoDespacho());
                    break;
                case 7:
                    Vistas.MostrarEstadisticas(torre);
                    break;
                case 8:
                    Simulacion.Ejecutar();
                    break;
                case 9:
                    PruebasAutomatizadas.Ejecutar();
                    break;
            }
        }
    }

    /// <summary>Captura los datos de un vuelo. Devuelve <c>false</c> en EOF.</summary>
    private static bool Registrar(TorreDeControl torre)
    {
        Consola.Subtitulo("Registrar solicitud de vuelo");
        string? codigo = Consola.Leer("Código de vuelo / matrícula: ");
        string? aerolinea = codigo is null ? null : Consola.Leer("Aerolínea / operador: ");
        if (codigo is null || aerolinea is null)
        {
            return false;
        }

        int? tipo = Consola.LeerEntero("Operación (1 = Aterrizaje, 2 = Despegue): ", 1, 2);
        if (tipo is null)
        {
            return false;
        }

        Console.WriteLine("  Prioridad: 1 = Emergencia · 2 = Retraso crítico · 3 = Regular · 4 = Carga/Privada");
        int? prioridad = Consola.LeerEntero("Prioridad (1-4): ", 1, 4);
        string? ruta = prioridad is null ? null : Consola.Leer("Ruta (ej. MTY→MEX, opcional): ");
        string? motivo = ruta is null ? null : Consola.Leer("Motivo / observaciones (opcional): ");
        if (prioridad is null || ruta is null || motivo is null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(aerolinea))
        {
            aerolinea = "Sin especificar";
        }

        Mostrar(torre.RegistrarVuelo(codigo, aerolinea, tipo == 1 ? TipoOperacion.Aterrizaje : TipoOperacion.Despegue,
                                     prioridad.Value, ruta, motivo));
        return true;
    }

    private static void Mostrar(Resultado r)
    {
        if (r.Exito)
        {
            Consola.Exito(r.Mensaje);
        }
        else
        {
            Consola.Error(r.Mensaje);
        }
    }
}
