using System;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;
using Tarea3_3_CasoRealEstructurasLineales.Servicios;

namespace Tarea3_3_CasoRealEstructurasLineales.UI;

/// <summary>Tablas de texto para la cola de espera, la bitácora y las estadísticas.</summary>
public static class Vistas
{
    /// <summary>Muestra la cola de prioridad en orden de despacho.</summary>
    public static void MostrarCola(TorreDeControl torre)
    {
        ArgumentNullException.ThrowIfNull(torre);
        Vuelo[] vuelos = torre.Cola.ObtenerInstantanea();
        Consola.Subtitulo($"COLA DE PRIORIDAD · {vuelos.Length} vuelo(s) en espera · reloj {torre.Reloj:HH\\:mm}");
        if (vuelos.Length == 0)
        {
            Console.WriteLine("  (vacía)  FRENTE → null");
            return;
        }

        const string sep = "  ├────┼──────────┼───────────────┼──────────────┼─────────────────┼─────────────┼───────┼─────┼────────────────────────────┤";
        Console.WriteLine("  ┌────┬──────────┬───────────────┬──────────────┬─────────────────┬─────────────┬───────┬─────┬────────────────────────────┐");
        Console.WriteLine("  │ #  │ Código   │ Aerolínea     │ Operación    │ Prioridad       │ Ruta        │ Solic.│ Seq │ Motivo                     │");
        Console.WriteLine(sep);
        for (int i = 0; i < vuelos.Length; i++)
        {
            Vuelo v = vuelos[i];
            Console.WriteLine($"  │ {i + 1,2} │ {Cortar(v.Codigo, 8),-8} │ {Cortar(v.Aerolinea, 13),-13} │ {v.Tipo.Etiqueta(),-12} │ " +
                              $"{v.Prioridad.Etiqueta(),-15} │ {Cortar(v.Ruta, 11),-11} │ {v.HoraSolicitud:HH\\:mm} │ {v.Secuencia,3} │ {Cortar(v.Motivo, 26),-26} │");
        }

        Console.WriteLine("  └────┴──────────┴───────────────┴──────────────┴─────────────────┴─────────────┴───────┴─────┴────────────────────────────┘");
        Console.WriteLine($"  FRENTE → {string.Join(" → ", Codigos(vuelos))} → null");
        Console.WriteLine($"  Por prioridad: P1 = {torre.Cola.ContarPorPrioridad(NivelPrioridad.Emergencia)}  " +
                          $"P2 = {torre.Cola.ContarPorPrioridad(NivelPrioridad.RetrasoCritico)}  " +
                          $"P3 = {torre.Cola.ContarPorPrioridad(NivelPrioridad.Regular)}  " +
                          $"P4 = {torre.Cola.ContarPorPrioridad(NivelPrioridad.CargaPrivada)}");
    }

    /// <summary>Muestra la bitácora de la cima (más reciente) al fondo.</summary>
    public static void MostrarBitacora(TorreDeControl torre)
    {
        ArgumentNullException.ThrowIfNull(torre);
        RegistroOperacion[] ops = torre.Bitacora.ObtenerInstantanea();
        Consola.Subtitulo($"PILA BITÁCORA · {ops.Length} operación(es) · cima = más reciente");
        if (ops.Length == 0)
        {
            Console.WriteLine("  (vacía)  CIMA → null");
            return;
        }

        Console.WriteLine("  ┌────────┬────────┬───────┬──────────┬──────────────┬─────────────────┬───────┬─────────┐");
        Console.WriteLine("  │        │ Folio  │ Hora  │ Código   │ Operación    │ Prioridad       │ Pista │ Espera  │");
        Console.WriteLine("  ├────────┼────────┼───────┼──────────┼──────────────┼─────────────────┼───────┼─────────┤");
        for (int i = 0; i < ops.Length; i++)
        {
            RegistroOperacion r = ops[i];
            string marca = i == 0 ? "CIMA → " : (i == ops.Length - 1 ? "FONDO  " : "       ");
            Console.WriteLine($"  │{marca} │ OP-{r.NumeroOperacion:000} │ {r.HoraDespacho:HH\\:mm} │ {Cortar(r.Vuelo.Codigo, 8),-8} │ " +
                              $"{r.Vuelo.Tipo.Etiqueta(),-12} │ {r.Vuelo.Prioridad.Etiqueta(),-15} │ {r.Pista,-5} │ {r.EsperaMinutos,3} min │");
        }

        Console.WriteLine("  └────────┴────────┴───────┴──────────┴──────────────┴─────────────────┴───────┴─────────┘");
    }

    /// <summary>Muestra la última operación (Peek de la pila).</summary>
    public static void MostrarUltimaOperacion(TorreDeControl torre)
    {
        ArgumentNullException.ThrowIfNull(torre);
        RegistroOperacion? r = torre.UltimaOperacion();
        if (r is null)
        {
            Consola.Error("La bitácora está vacía: aún no se ha despachado ningún vuelo.");
            return;
        }

        Consola.Exito($"Última operación (cima): OP-{r.NumeroOperacion:000} · {r.HoraDespacho:HH\\:mm} · {r.Vuelo.Codigo} · " +
                      $"{r.Vuelo.Aerolinea} · {r.Vuelo.Tipo.Etiqueta()} · pista {r.Pista} · {r.Vuelo.Prioridad.Etiqueta()} · " +
                      $"motivo: {r.Vuelo.Motivo} · espera {r.EsperaMinutos} min");
    }

    /// <summary>Resumen por prioridad de los vuelos despachados (recorriendo la pila).</summary>
    public static void MostrarEstadisticas(TorreDeControl torre)
    {
        ArgumentNullException.ThrowIfNull(torre);
        RegistroOperacion[] ops = torre.Bitacora.ObtenerInstantanea();
        Consola.Subtitulo("ESTADÍSTICAS DE DESPACHO");
        var cantidad = new int[5];
        var espera = new int[5];
        var maxima = new int[5];
        foreach (RegistroOperacion r in ops)
        {
            int p = (int)r.Vuelo.Prioridad;
            cantidad[p]++;
            espera[p] += r.EsperaMinutos;
            maxima[p] = Math.Max(maxima[p], r.EsperaMinutos);
        }

        Console.WriteLine("  ┌─────────────────┬────────────┬────────────────────┬────────────────┐");
        Console.WriteLine("  │ Prioridad       │ Despachos  │ Espera promedio    │ Espera máxima  │");
        Console.WriteLine("  ├─────────────────┼────────────┼────────────────────┼────────────────┤");
        for (int p = 1; p <= 4; p++)
        {
            string promedio = cantidad[p] == 0 ? "—" : $"{espera[p] / (double)cantidad[p]:0.0} min";
            string max = cantidad[p] == 0 ? "—" : $"{maxima[p]} min";
            Console.WriteLine($"  │ {((NivelPrioridad)p).Etiqueta(),-15} │ {cantidad[p],10} │ {promedio,18} │ {max,14} │");
        }

        Console.WriteLine("  └─────────────────┴────────────┴────────────────────┴────────────────┘");
        Console.WriteLine($"  Total despachados: {ops.Length}   Pendientes en cola: {torre.Cola.Cantidad}   Reloj: {torre.Reloj:HH\\:mm}");
    }

    private static string[] Codigos(Vuelo[] vuelos)
    {
        var codigos = new string[vuelos.Length];
        for (int i = 0; i < vuelos.Length; i++)
        {
            codigos[i] = $"{vuelos[i].Codigo}(P{(int)vuelos[i].Prioridad})";
        }

        return codigos;
    }

    private static string Cortar(string texto, int max) => texto.Length <= max ? texto : texto[..(max - 1)] + "…";
}
