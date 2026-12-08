using Tarea4_2_ArbolBinarioBusqueda.Estructuras;

namespace Tarea4_2_ArbolBinarioBusqueda.UI;

/// <summary>
/// Suite de pruebas automatizadas P-01 … P-21 del ABB. Cada prueba imprime su escenario, la
/// salida obtenida y PASA/FALLA. Después de cada operación que modifica el árbol se verifica la
/// integridad (propiedad de orden y conteo).
/// </summary>
public static class PruebasABB
{
    private static int _total;
    private static int _aprobadas;

    /// <summary>Ejecuta la suite completa. Devuelve <c>true</c> si todas las pruebas pasan.</summary>
    public static bool Ejecutar()
    {
        _total = 0;
        _aprobadas = 0;
        Consola.Titulo("SUITE DE PRUEBAS AUTOMATIZADAS · ArbolBinarioBusqueda<T>");

        PruebasArbolVacio();
        ArbolBinarioBusqueda<int> abb = PruebasInsercionYRecorridos();
        PruebasBusqueda(abb);
        PruebasEliminacion(abb);
        PruebasVolumen();

        Console.WriteLine();
        string resumen = $"RESULTADO: {_aprobadas}/{_total} pruebas aprobadas.";
        if (_aprobadas == _total)
        {
            Consola.Exito(resumen);
        }
        else
        {
            Consola.Error(resumen);
        }

        return _aprobadas == _total;
    }

    // ───────────────────────────── Árbol vacío ─────────────────────────────

    private static void PruebasArbolVacio()
    {
        Consola.Subtitulo("Grupo A · Árbol vacío (casos límite)");
        var vacio = new ArbolBinarioBusqueda<int>();
        bool minimoLanza = false;
        try
        {
            vacio.Minimo();
        }
        catch (InvalidOperationException)
        {
            minimoLanza = true;
        }

        Verificar("P-01", "Árbol vacío: Count = 0, Altura = -1, recorridos vacíos, Buscar/Eliminar fallan sin excepción, Minimo() lanza",
            vacio.Count == 0 && vacio.Altura() == -1 && vacio.Inorden().Count == 0 && vacio.Preorden().Count == 0 &&
            !vacio.Buscar(5).Encontrado && vacio.Eliminar(5).Caso == CasoEliminacion.NoEncontrado && minimoLanza &&
            vacio.VerificarPropiedadABB(),
            $"Count = {vacio.Count}, Altura = {vacio.Altura()}, Buscar(5) = {vacio.Buscar(5).Encontrado}, " +
            $"Eliminar(5) = {vacio.Eliminar(5).Caso}, Minimo() lanza InvalidOperationException = {minimoLanza}");
    }

    // ───────────────────────────── Inserción y recorridos ─────────────────────────────

    private static ArbolBinarioBusqueda<int> PruebasInsercionYRecorridos()
    {
        Consola.Subtitulo("Grupo B · Inserción y recorridos");
        var abb = new ArbolBinarioBusqueda<int>();
        Console.WriteLine($"  Insertando en orden: {Vistas.Unir(Vistas.Ejemplo)}");
        foreach (int v in Vistas.Ejemplo)
        {
            ResultadoInsercion r = abb.Insertar(v);
            Console.WriteLine($"    Insertar({v,2}) → nivel {r.Nivel}, {(r.Lado == "raíz" ? "raíz" : $"hijo {r.Lado} de {r.Padre}")}, {r.Comparaciones} comparación(es)");
        }

        Console.WriteLine();
        Vistas.MostrarArbol(abb);

        Verificar("P-02", "Inserción de 10 valores: Count = 10 y propiedad ABB válida",
            abb.Count == 10 && abb.VerificarPropiedadABB(), $"Count = {abb.Count}, integridad = {abb.VerificarPropiedadABB()}");

        ResultadoInsercion dup = abb.Insertar(40);
        Verificar("P-03", "Duplicado controlado: Insertar(40) se rechaza y el árbol no cambia",
            !dup.Insertado && abb.Count == 10 && abb.VerificarPropiedadABB(),
            $"Insertado = {dup.Insertado} (encontrado en nivel {dup.Nivel} tras {dup.Comparaciones} comparaciones), Count = {abb.Count}");

        Esperar("P-04", "Preorden (Raíz-Izq-Der)", abb.Preorden(), "50 30 20 40 35 45 70 60 65 80");
        Esperar("P-05", "Inorden (Izq-Raíz-Der) = datos en orden ascendente", abb.Inorden(), "20 30 35 40 45 50 60 65 70 80");
        int[] ordenados = [.. Vistas.Ejemplo];
        Array.Sort(ordenados);
        Verificar("P-06", "Inorden coincide con Array.Sort() de la entrada",
            abb.Inorden().SequenceEqual(ordenados), $"Array.Sort = {Vistas.Unir(ordenados)}");
        Esperar("P-07", "Postorden (Izq-Der-Raíz)", abb.Postorden(), "20 35 45 40 30 65 60 80 70 50");
        Esperar("P-08", "Por niveles (BFS)", abb.PorNiveles(), "50 30 70 20 40 60 80 35 45 65");

        Verificar("P-09", "Métricas: altura 3, 10 nodos, 5 hojas (20 35 45 65 80), mínimo 20, máximo 80",
            abb.Altura() == 3 && abb.ContarNodos() == 10 && abb.ContarHojas() == 5 && abb.Minimo() == 20 && abb.Maximo() == 80,
            $"Altura = {abb.Altura()}, nodos = {abb.ContarNodos()}, hojas = {abb.ContarHojas()}, min = {abb.Minimo()}, max = {abb.Maximo()}");
        return abb;
    }

    // ───────────────────────────── Búsqueda ─────────────────────────────

    private static void PruebasBusqueda(ArbolBinarioBusqueda<int> abb)
    {
        Consola.Subtitulo("Grupo C · Búsqueda (ruta y comparaciones)");
        ResultadoBusqueda<int> ok = abb.Buscar(45);
        Verificar("P-10", "Búsqueda exitosa de 45: ruta 50 → 30 → 40 → 45, 4 comparaciones, nivel 3",
            ok.Encontrado && Vistas.Unir(ok.Ruta) == "50 30 40 45" && ok.Comparaciones == 4 && ok.Nivel == 3,
            $"Encontrado = {ok.Encontrado}, ruta = {string.Join(" → ", ok.Ruta)}, comparaciones = {ok.Comparaciones}, nivel = {ok.Nivel}");

        ResultadoBusqueda<int> falla = abb.Buscar(55);
        Verificar("P-11", "Búsqueda fallida de 55: se detiene en una referencia null tras 50 → 70 → 60",
            !falla.Encontrado && Vistas.Unir(falla.Ruta) == "50 70 60" && falla.Comparaciones == 3,
            $"Encontrado = {falla.Encontrado}, ruta = {string.Join(" → ", falla.Ruta)} → null, comparaciones = {falla.Comparaciones}");

        ResultadoBusqueda<int> raiz = abb.Buscar(50);
        Verificar("P-12", "Búsqueda de la raíz: 1 comparación; Contiene(80) = true, Contiene(-1) = false",
            raiz.Comparaciones == 1 && raiz.Nivel == 0 && abb.Contiene(80) && !abb.Contiene(-1),
            $"comparaciones = {raiz.Comparaciones}, nivel = {raiz.Nivel}, Contiene(80) = {abb.Contiene(80)}, Contiene(-1) = {abb.Contiene(-1)}");
    }

    // ───────────────────────────── Eliminación (3 casos) ─────────────────────────────

    private static void PruebasEliminacion(ArbolBinarioBusqueda<int> abb)
    {
        Consola.Subtitulo("Grupo D · Eliminación: los 3 casos clásicos");

        Eliminar("P-13", abb, 30, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.DosHijos, 35,
                 "20 35 40 45 50 60 65 70 80", "Caso 3 (dos hijos, sucesor no adyacente): eliminar 30 → sucesor inorden 35 = mín(subárbol der.)");
        Eliminar("P-14", abb, 20, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.Hoja, null,
                 "35 40 45 50 60 65 70 80", "Caso 1 (hoja): eliminar 20");
        Eliminar("P-15", abb, 60, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.UnHijoDerecho, 65,
                 "35 40 45 50 65 70 80", "Caso 2 (un hijo derecho): eliminar 60 → 65 sube como hijo izquierdo de 70");
        Eliminar("P-16", abb, 80, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.Hoja, null,
                 "35 40 45 50 65 70", "Caso 1 (hoja): eliminar 80, que deja a 70 con un solo hijo");
        Eliminar("P-17", abb, 70, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.UnHijoIzquierdo, 65,
                 "35 40 45 50 65", "Caso 2 (un hijo izquierdo): eliminar 70 → 65 sube como hijo derecho de 50");
        Eliminar("P-18", abb, 50, EstrategiaReemplazo.SucesorInorden, CasoEliminacion.DosHijos, 65,
                 "35 40 45 65", "Caso 3 (dos hijos, RAÍZ; el sucesor es el hijo derecho directo): eliminar 50 → 65");

        var otro = new ArbolBinarioBusqueda<int>();
        otro.InsertarVarios(Vistas.Ejemplo);
        Eliminar("P-19", otro, 50, EstrategiaReemplazo.PredecesorInorden, CasoEliminacion.DosHijos, 45,
                 "20 30 35 40 45 60 65 70 80", "Caso 3 con PREDECESOR inorden (árbol original): eliminar 50 → 45 = máx(subárbol izq.)");

        int antes = otro.Count;
        ResultadoEliminacion<int> nada = otro.Eliminar(99);
        Verificar("P-20", "Eliminar un valor inexistente (99): NoEncontrado, el árbol no cambia",
            !nada.Eliminado && otro.Count == antes && otro.VerificarPropiedadABB(),
            $"Caso = {nada.Caso}, comparaciones = {nada.Comparaciones}, Count = {otro.Count}");

        int pasos = 0;
        bool integro = true;
        while (otro.Raiz is not null)
        {
            otro.Eliminar(otro.Raiz.Dato);
            integro &= otro.VerificarPropiedadABB();
            pasos++;
        }

        Verificar("P-21", "Vaciar eliminando la raíz repetidamente: integridad tras cada paso; Raiz = null, Count = 0",
            integro && otro.EstaVacio && otro.Count == 0 && pasos == 9,
            $"{pasos} eliminaciones de raíz, integridad en todos los pasos = {integro}, Count = {otro.Count}");
    }

    private static void Eliminar(string id, ArbolBinarioBusqueda<int> abb, int valor, EstrategiaReemplazo estrategia,
                                 CasoEliminacion casoEsperado, int? reemplazoEsperado, string inordenEsperado, string escenario)
    {
        ResultadoEliminacion<int> r = abb.Eliminar(valor, estrategia);
        string inorden = Vistas.Unir(abb.Inorden());
        bool ok = r.Caso == casoEsperado && (reemplazoEsperado is null || r.Reemplazo == reemplazoEsperado) &&
                  inorden == inordenEsperado && abb.VerificarPropiedadABB();
        Verificar(id, escenario, ok,
            $"{Vistas.Describir(r.Caso)}{(r.Caso is CasoEliminacion.Hoja ? string.Empty : $", reemplazo = {r.Reemplazo}")}; " +
            $"inorden = {inorden}; integridad = {abb.VerificarPropiedadABB()}");
        Vistas.MostrarArbol(abb, incluirJerarquico: false);
    }

    // ───────────────────────────── Volumen ─────────────────────────────

    private static void PruebasVolumen()
    {
        Consola.Subtitulo("Grupo E · Volumen, degeneración y genéricos");

        var degenerado = new ArbolBinarioBusqueda<int>();
        for (int i = 1; i <= 1000; i++)
        {
            degenerado.Insertar(i);
        }

        var balanceado = new ArbolBinarioBusqueda<int>();
        InsertarMedianas(balanceado, 1, 1000);
        int cmpDeg = degenerado.Buscar(1000).Comparaciones;
        int cmpBal = balanceado.Buscar(1000).Comparaciones;
        Verificar("P-22", "1 000 claves ordenadas → árbol degenerado (lista): altura 999; insertadas por medianas → altura 9",
            degenerado.Altura() == 999 && balanceado.Altura() == 9 && cmpDeg == 1000 && cmpBal <= 10,
            $"Altura degenerado = {degenerado.Altura()}, balanceado = {balanceado.Altura()}; " +
            $"Buscar(1000): {cmpDeg} vs {cmpBal} comparaciones");

        var abb = new ArbolBinarioBusqueda<int>();
        var referencia = new HashSet<int>();
        var rnd = new Random(2026);
        bool coincide = true;
        int ins = 0, eli = 0, bus = 0;
        for (int op = 1; op <= 20_000; op++)
        {
            int v = rnd.Next(0, 2_000);
            switch (rnd.Next(3))
            {
                case 0:
                    coincide &= abb.Insertar(v).Insertado == referencia.Add(v);
                    ins++;
                    break;
                case 1:
                    coincide &= abb.Eliminar(v, op % 2 == 0 ? EstrategiaReemplazo.SucesorInorden : EstrategiaReemplazo.PredecesorInorden).Eliminado
                                == referencia.Remove(v);
                    eli++;
                    break;
                default:
                    coincide &= abb.Contiene(v) == referencia.Contains(v);
                    bus++;
                    break;
            }

            if (op % 1_000 == 0)
            {
                coincide &= abb.VerificarPropiedadABB();
            }
        }

        var esperado = referencia.ToList();
        esperado.Sort();
        coincide &= abb.Inorden().SequenceEqual(esperado) && abb.Count == referencia.Count;
        Verificar("P-23", "Estrés aleatorio: 20 000 operaciones (semilla 2026) contrastadas con HashSet<int>; integridad cada 1 000",
            coincide,
            $"{ins:N0} inserciones, {eli:N0} eliminaciones, {bus:N0} búsquedas; Count final = {abb.Count:N0}, " +
            $"altura = {abb.Altura()}, inorden = referencia ordenada → {coincide}");

        var palabras = new ArbolBinarioBusqueda<string>();
        palabras.InsertarVarios(["monclova", "saltillo", "acuña", "torreón", "monterrey", "parras", "zacatecas"]);
        Esperar("P-24", "Genéricos: ArbolBinarioBusqueda<string> ordena alfabéticamente (IComparable<string>)",
            palabras.Inorden(), "acuña monclova monterrey parras saltillo torreón zacatecas");
    }

    private static void InsertarMedianas(ArbolBinarioBusqueda<int> abb, int bajo, int alto)
    {
        if (bajo > alto)
        {
            return;
        }

        int medio = bajo + ((alto - bajo) / 2);
        abb.Insertar(medio);
        InsertarMedianas(abb, bajo, medio - 1);
        InsertarMedianas(abb, medio + 1, alto);
    }

    // ───────────────────────────── Auxiliares ─────────────────────────────

    private static void Esperar<T>(string id, string escenario, List<T> obtenido, string esperado)
    {
        string texto = Vistas.Unir(obtenido);
        Verificar(id, $"{escenario}: esperado [{esperado}]", texto == esperado, $"obtenido [{texto}]");
    }

    private static void Verificar(string id, string escenario, bool ok, string salida)
    {
        _total++;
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
}
