using System;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;
using Tarea3_3_CasoRealEstructurasLineales.Servicios;

namespace Tarea3_3_CasoRealEstructurasLineales.UI;

/// <summary>
/// Simulación automática y determinista de una franja de operaciones del aeropuerto:
/// llegadas mixtas de las 4 prioridades, una emergencia que irrumpe con la cola ocupada,
/// una aproximación frustrada (reversión del último despacho) y el vaciado total.
/// </summary>
public static class Simulacion
{
    /// <summary>Ejecuta la simulación sobre una torre nueva.</summary>
    public static void Ejecutar()
    {
        var torre = new TorreDeControl();
        Consola.Titulo("SIMULACIÓN AUTOMÁTICA · Aeropuerto Internacional · Torre de Control");
        Consola.Nota($"Reloj simulado desde {torre.Reloj:HH\\:mm}; cada operación ocupa la pista {TorreDeControl.MinutosPorOperacion} min. " +
                     $"Aterrizajes → {TorreDeControl.PistaAterrizajes}, despegues → {TorreDeControl.PistaDespegues}.");

        Consola.Subtitulo("Fase 1 · 08:00 · Llegan 6 solicitudes con prioridades mezcladas");
        Mostrar(torre.RegistrarVuelo("AM401", "Aeroméxico", TipoOperacion.Aterrizaje, 3, "MTY→MEX", "Horario regular"));
        Mostrar(torre.RegistrarVuelo("FX220", "FedEx Cargo", TipoOperacion.Despegue, 4, "MEX→MEM", "Carga programada"));
        Mostrar(torre.RegistrarVuelo("VB1120", "Viva Aerobus", TipoOperacion.Despegue, 3, "MEX→CUN", "Horario regular"));
        Mostrar(torre.RegistrarVuelo("Y4512", "Volaris", TipoOperacion.Aterrizaje, 2, "TIJ→MEX", "Retraso 95 min, conexiones"));
        Mostrar(torre.RegistrarVuelo("XA-JRM", "Privado", TipoOperacion.Aterrizaje, 4, "TLC→MEX", "Aviación general"));
        Mostrar(torre.RegistrarVuelo("AM077", "Aeroméxico", TipoOperacion.Despegue, 3, "MEX→MAD", "Horario regular"));
        Vistas.MostrarCola(torre);

        Consola.Subtitulo("Fase 2 · Se despachan 2 vuelos (Y4512 por retraso crítico, luego AM401 por llegada)");
        Mostrar(torre.DespacharSiguiente());
        Mostrar(torre.DespacharSiguiente());

        Consola.Subtitulo("Fase 3 · 08:04 · ¡MAYDAY! Emergencia por combustible + otro retraso crítico + un duplicado");
        Mostrar(torre.RegistrarVuelo("UA990", "United", TipoOperacion.Aterrizaje, 1, "IAH→MEX", "MAYDAY combustible mínimo"));
        Mostrar(torre.RegistrarVuelo("VB3301", "Viva Aerobus", TipoOperacion.Despegue, 2, "MEX→GDL", "Límite de jornada tripulación"));
        Mostrar(torre.RegistrarVuelo("VB1120", "Viva Aerobus", TipoOperacion.Despegue, 1, "", "Intento de duplicado"));
        Vistas.MostrarCola(torre);

        Consola.Subtitulo("Fase 4 · La emergencia se atiende de inmediato, sin importar que llegó al último");
        Mostrar(torre.DespacharSiguiente());
        Vistas.MostrarUltimaOperacion(torre);

        Consola.Subtitulo("Fase 5 · UA990 ejecuta aproximación frustrada (go-around) → revertir último despacho");
        Mostrar(torre.RevertirUltimoDespacho());
        Vistas.MostrarCola(torre);
        Vistas.MostrarBitacora(torre);
        torre.AvanzarReloj(3);
        Consola.Nota($"El vuelo da un circuito de 3 min; reloj = {torre.Reloj:HH\\:mm}. Se vuelve a autorizar:");
        Mostrar(torre.DespacharSiguiente());

        Consola.Subtitulo("Fase 6 · Se despachan todos los vuelos restantes");
        while (!torre.Cola.EstaVacia)
        {
            Mostrar(torre.DespacharSiguiente());
        }

        Consola.Subtitulo("Fase 7 · Casos límite con estructuras vacías");
        Mostrar(torre.DespacharSiguiente());
        Vistas.MostrarCola(torre);
        Vistas.MostrarBitacora(torre);
        Vistas.MostrarEstadisticas(torre);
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
