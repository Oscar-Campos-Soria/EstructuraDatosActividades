using System;
using Tarea3_3_CasoRealEstructurasLineales.Estructuras;
using Tarea3_3_CasoRealEstructurasLineales.Modelo;
using Tarea3_3_CasoRealEstructurasLineales.Servicios;

namespace Tarea3_3_CasoRealEstructurasLineales.UI;

/// <summary>
/// Batería de casos de prueba CP-01…CP-12 documentados en <c>Reporte_Practica_3_3.md</c>.
/// Cada caso imprime la entrada, el resultado obtenido y PASA/FALLA.
/// </summary>
public static class PruebasAutomatizadas
{
    private static int _aprobadas;
    private static int _total;

    /// <summary>Ejecuta todos los casos. Devuelve <c>true</c> si todos pasan.</summary>
    public static bool Ejecutar()
    {
        _aprobadas = 0;
        _total = 0;
        Consola.Titulo("CASOS DE PRUEBA AUTOMATIZADOS · ColaPrioridadVuelos + PilaBitacoraOperaciones");

        Caso("CP-01", "Despachar con la cola vacía (underflow controlado)", () =>
        {
            var t = new TorreDeControl();
            Resultado r = t.DespacharSiguiente();
            return (!r.Exito && t.Bitacora.EstaVacia, r.Mensaje);
        });

        Caso("CP-02", "Registrar un vuelo regular en cola vacía", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("AM401", "Aeroméxico", TipoOperacion.Aterrizaje, 3);
            Vuelo? frente = t.Cola.VerSiguiente();
            return (t.Cola.Cantidad == 1 && frente?.Codigo == "AM401", $"Cantidad = {t.Cola.Cantidad}, frente = {frente?.Codigo}");
        });

        Caso("CP-03", "Orden por prioridad: llegan P4, P3, P2, P1 → salen P1, P2, P3, P4", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("C4", "Carga", TipoOperacion.Despegue, 4);
            t.RegistrarVuelo("R3", "Regular", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("D2", "Retraso", TipoOperacion.Aterrizaje, 2);
            t.RegistrarVuelo("E1", "Emergencia", TipoOperacion.Aterrizaje, 1);
            string orden = Vaciar(t);
            return (orden == "E1 D2 R3 C4", "Orden de salida: " + orden);
        });

        Caso("CP-04", "Estabilidad FIFO: tres vuelos P3 (A, B, C) salen en orden de llegada", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("A", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("B", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("C", "X", TipoOperacion.Despegue, 3);
            string orden = Vaciar(t);
            return (orden == "A B C", "Orden de salida: " + orden);
        });

        Caso("CP-05", "Emergencia irrumpe con 5 vuelos en espera → pasa al frente", () =>
        {
            var t = new TorreDeControl();
            for (int i = 1; i <= 5; i++)
            {
                t.RegistrarVuelo($"R{i}", "X", TipoOperacion.Despegue, i % 2 == 0 ? 2 : 3);
            }

            t.RegistrarVuelo("MAYDAY1", "X", TipoOperacion.Aterrizaje, 1, "", "Emergencia médica");
            Vuelo? frente = t.Cola.VerSiguiente();
            return (frente?.Codigo == "MAYDAY1" && t.Cola.Cantidad == 6, $"Frente = {frente?.Codigo}; cola = {Lista(t)}");
        });

        Caso("CP-06", "Bitácora LIFO: despachar 3 → cima = último despachado", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("V1", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("V2", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("V3", "X", TipoOperacion.Despegue, 3);
            t.DespacharSiguiente();
            t.DespacharSiguiente();
            t.DespacharSiguiente();
            string historial = Historial(t);
            return (t.UltimaOperacion()?.Vuelo.Codigo == "V3" && historial == "V3 V2 V1",
                    $"Cima = {t.UltimaOperacion()?.Vuelo.Codigo}; pila (cima→fondo) = {historial}");
        });

        Caso("CP-07", "Revertir último despacho: Pop de la bitácora y reinserción en la cola", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("E1", "X", TipoOperacion.Aterrizaje, 1);
            t.RegistrarVuelo("R1", "X", TipoOperacion.Despegue, 3);
            t.DespacharSiguiente();                       // sale E1
            Resultado r = t.RevertirUltimoDespacho();
            return (r.Exito && t.Bitacora.EstaVacia && t.Cola.VerSiguiente()?.Codigo == "E1" && t.Cola.Cantidad == 2,
                    $"{r.Mensaje} | bitácora = {t.Bitacora.Cantidad}, cola = {Lista(t)}");
        });

        Caso("CP-08", "Revertir con la bitácora vacía (underflow controlado)", () =>
        {
            var t = new TorreDeControl();
            Resultado r = t.RevertirUltimoDespacho();
            return (!r.Exito, r.Mensaje);
        });

        Caso("CP-09", "Rechazar código duplicado en la cola", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("AM401", "Aeroméxico", TipoOperacion.Aterrizaje, 3);
            Resultado r = t.RegistrarVuelo("am401", "Aeroméxico", TipoOperacion.Aterrizaje, 1);
            return (!r.Exito && t.Cola.Cantidad == 1, r.Mensaje);
        });

        Caso("CP-10", "Rechazar código vacío y prioridad fuera de rango (0 y 5)", () =>
        {
            var t = new TorreDeControl();
            Resultado a = t.RegistrarVuelo("  ", "X", TipoOperacion.Despegue, 3);
            Resultado b = t.RegistrarVuelo("Z1", "X", TipoOperacion.Despegue, 5);
            Resultado c = t.RegistrarVuelo("Z2", "X", TipoOperacion.Despegue, 0);
            return (!a.Exito && !b.Exito && !c.Exito && t.Cola.EstaVacia, $"{a.Mensaje} | {b.Mensaje}");
        });

        Caso("CP-11", "Vuelo revertido recupera su turno ANTES que otro P3 que llegó después", () =>
        {
            var t = new TorreDeControl();
            t.RegistrarVuelo("P3A", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("P3B", "X", TipoOperacion.Despegue, 3);
            t.RegistrarVuelo("P4A", "X", TipoOperacion.Despegue, 4);
            t.DespacharSiguiente();                       // sale P3A
            t.RevertirUltimoDespacho();                   // P3A regresa
            return (Lista(t) == "P3A P3B P4A", "Cola tras revertir: " + Lista(t));
        });

        Caso("CP-12", "Volumen: 10 000 vuelos aleatorios (semilla 2026) → salida ordenada y estable", () =>
        {
            var cola = new ColaPrioridadVuelos();
            var rnd = new Random(2026);
            var hora = new TimeOnly(8, 0);
            for (int i = 0; i < 10_000; i++)
            {
                cola.Encolar(new Vuelo($"F{i}", "X", TipoOperacion.Despegue, (NivelPrioridad)rnd.Next(1, 5), "", "", hora));
            }

            int previaP = 0;
            long previaSeq = 0;
            int extraidos = 0;
            bool ordenado = true;
            while (cola.TryDesencolar(out Vuelo? v) && v is not null)
            {
                int p = (int)v.Prioridad;
                if (p < previaP || (p == previaP && v.Secuencia < previaSeq))
                {
                    ordenado = false;
                }

                previaP = p;
                previaSeq = v.Secuencia;
                extraidos++;
            }

            return (ordenado && extraidos == 10_000 && cola.EstaVacia,
                    $"Extraídos = {extraidos:N0}; prioridad no decreciente y secuencia creciente por nivel = {ordenado}");
        });

        Console.WriteLine();
        if (_aprobadas == _total)
        {
            Consola.Exito($"RESULTADO: {_aprobadas}/{_total} casos de prueba aprobados.");
        }
        else
        {
            Consola.Error($"RESULTADO: {_aprobadas}/{_total} casos de prueba aprobados.");
        }

        return _aprobadas == _total;
    }

    private static void Caso(string id, string escenario, Func<(bool Ok, string Salida)> prueba)
    {
        _total++;
        (bool ok, string salida) = prueba();
        if (ok)
        {
            _aprobadas++;
        }

        Console.WriteLine($"\n[{id}] {escenario}");
        Console.WriteLine($"   Resultado: {salida}");
        if (ok)
        {
            Consola.Exito("PASA");
        }
        else
        {
            Consola.Error("FALLA");
        }
    }

    private static string Vaciar(TorreDeControl t)
    {
        string orden = string.Empty;
        while (t.Cola.TryDesencolar(out Vuelo? v) && v is not null)
        {
            orden += (orden.Length == 0 ? "" : " ") + v.Codigo;
        }

        return orden;
    }

    private static string Lista(TorreDeControl t) => string.Join(" ", CodigosCola(t.Cola.ObtenerInstantanea()));

    private static string[] CodigosCola(Vuelo[] vuelos)
    {
        var c = new string[vuelos.Length];
        for (int i = 0; i < vuelos.Length; i++)
        {
            c[i] = vuelos[i].Codigo;
        }

        return c;
    }

    private static string Historial(TorreDeControl t)
    {
        RegistroOperacion[] ops = t.Bitacora.ObtenerInstantanea();
        var c = new string[ops.Length];
        for (int i = 0; i < ops.Length; i++)
        {
            c[i] = ops[i].Vuelo.Codigo;
        }

        return string.Join(" ", c);
    }
}
