using Spectre.Console;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>
/// Verificación integrada (<c>--pruebas</c>): comprueba los 6 métodos contra el conjunto de datos conocido en
/// tamaños pequeños, medianos y grandes, más las propiedades clave (centinela, lápidas, rehashing y punto
/// medio). Complementa al proyecto de pruebas unitarias xUnit (<c>Pruebas/</c>).
/// </summary>
public static class VerificacionRapida
{
    /// <summary>Ejecuta las verificaciones e imprime una tabla. Devuelve <c>true</c> si todas pasan.</summary>
    public static bool Ejecutar()
    {
        var filas = new List<(string Grupo, string Caso, bool Ok, string Detalle)>();

        foreach (int n in new[] { 1, 2, 3, 17, 1_000, 25_000 })
        {
            ConjuntoPrueba c = GeneradorClaves.Generar(n, Math.Min(n, 500), 99);
            foreach (FichaBusqueda f in Catalogo.Fichas)
            {
                IBuscador b = Catalogo.Construir(f.Id, c.Datos, 0, out _);
                bool ok = c.Datos.All(x => b.Correcto(x, b.Buscar(x), true)) && c.Fallidas.All(x => b.Correcto(x, b.Buscar(x), false));
                filas.Add((f.Nombre, $"N = {n:N0}: las {n:N0} claves se encuentran y {c.Fallidas.Length} ausentes no", ok, string.Empty));
            }
        }

        // Secuencial y binaria sobre arreglo vacío.
        bool vacio = !BusquedaSecuencial.Estandar([], 5).Encontrado && !BusquedaSecuencial.ConCentinela([0], 5).Encontrado
                     && !BusquedaBinaria.Iterativa([], 5).Encontrado && !BusquedaBinaria.Recursiva([], 5).Encontrado;
        filas.Add(("Secuencial / Binaria", "arreglo vacío: no encuentra y no lanza excepción", vacio, string.Empty));

        int[] d = [7, 3, 9, 1, 5];
        ResultadoBusqueda s = BusquedaSecuencial.Estandar(d, 4), cs = BusquedaSecuencial.ConCentinela([7, 3, 9, 1, 5, 0], 4);
        filas.Add(("Secuencial con centinela", "fallida en n = 5: 5 comparaciones de clave como la estándar (+1 del centinela), pero 1 de control en lugar de 6",
                   s.Comparaciones == 5 && s.ComparacionesLimite == 6 && cs.Comparaciones == 6 && cs.ComparacionesLimite == 1,
                   $"estándar: {s.Comparaciones} clave + {s.ComparacionesLimite} control · centinela: {cs.Comparaciones} clave + {cs.ComparacionesLimite} control"));

        int[] ord = Enumerable.Range(0, 100_000).Select(i => i * 2).ToArray();
        long maxIter = 0;
        for (int x = -1; x < 200_001; x += 7)
        {
            maxIter = Math.Max(maxIter, BusquedaBinaria.Iterativa(ord, x).Iteraciones);
        }

        filas.Add(("Binaria", "N = 100 000: nunca más de ⌊log₂ n⌋ + 1 = 17 iteraciones", maxIter <= 17, $"máximo observado = {maxIter}"));
        filas.Add(("Binaria", "punto medio seguro con bajo = 2³¹ − 3, alto = 2³¹ − 1 (la forma ingenua desborda)",
                   BusquedaBinaria.PuntoMedio(int.MaxValue - 2, int.MaxValue) == int.MaxValue - 1 && unchecked(int.MaxValue - 2 + int.MaxValue) / 2 < 0,
                   $"seguro = {BusquedaBinaria.PuntoMedio(int.MaxValue - 2, int.MaxValue)}, ingenuo = {unchecked(int.MaxValue - 2 + int.MaxValue) / 2}"));
        int[] dup = [1, 2, 2, 2, 5, 5, 9];
        filas.Add(("Binaria", "lower_bound/upper_bound con duplicados: [2] ocupa 1..3, rango [2, 5] = 5 elementos",
                   BusquedaBinaria.LimiteInferior(dup, 2) == 1 && BusquedaBinaria.LimiteSuperior(dup, 2) == 4 && BusquedaBinaria.ContarEnRango(dup, 2, 5) == 5,
                   string.Empty));

        // Tablas hash: lápidas, actualización, rehashing y métodos de dispersión.
        foreach (EstrategiaSondeo sondeo in Enum.GetValues<EstrategiaSondeo>())
        {
            var t = new TablaHashDireccionamientoAbierto<int, string>(11, 0.7, sondeo);
            foreach (int k in new[] { 5, 16, 27, 38 })
            {
                t.Insertar(k, $"v{k}");     // todas colisionan en h₁ = k mod 11 = 5
            }

            t.Eliminar(16);
            bool encuentra38 = t.Buscar(38, out string? v38).Encontrado && v38 == "v38";
            bool no16 = !t.Buscar(16, out _).Encontrado;
            t.Insertar(126, "v126");        // 126 ≡ 5 (mod 11) y h₂ = 7: en ambas estrategias pasa por la lápida de 16 y la reutiliza
            filas.Add(($"Direccionamiento abierto ({sondeo})", "tras eliminar 16 (lápida), 38 se sigue encontrando; 16 no; la lápida se reutiliza",
                       encuentra38 && no16 && t.Borradas == 0 && t.Count == 4, $"Count = {t.Count}, lápidas = {t.Borradas}"));
        }

        var enc = new TablaHashEncadenamiento<string, int>(3, 1.0);
        for (int i = 0; i < 200; i++)
        {
            enc.Insertar($"clave-{i}", i);
        }

        enc.Insertar("clave-7", 700);
        bool todas = Enumerable.Range(0, 200).All(i => enc.Buscar($"clave-{i}", out int v).Encontrado && v == (i == 7 ? 700 : i));
        filas.Add(("Encadenamiento (string, polinómico)", "200 inserciones desde m = 3: rehashing automático, α ≤ 1, actualización de una clave existente",
                   todas && enc.Count == 200 && enc.FactorCarga <= 1 && enc.Redimensionamientos > 0,
                   $"m = {enc.Capacidad}, α = {enc.FactorCarga:0.00}, rehashings = {enc.Redimensionamientos}"));

        foreach (MetodoDispersion metodo in Enum.GetValues<MetodoDispersion>())
        {
            var t = new TablaHashEncadenamiento<int, int>(101, 1.0, metodo);
            var t2 = new TablaHashDireccionamientoAbierto<int, int>(101, 0.7, EstrategiaSondeo.DobleDispersion, metodo);
            ConjuntoPrueba c = GeneradorClaves.Generar(3_000, 200, 5);
            foreach (int x in c.Datos)
            {
                t.Insertar(x, x);
                t2.Insertar(x, x);
            }

            bool ok = c.Datos.All(x => t.Buscar(x, out _).Encontrado && t2.Buscar(x, out _).Encontrado)
                      && c.Fallidas.All(x => !t.Buscar(x, out _).Encontrado && !t2.Buscar(x, out _).Encontrado);
            filas.Add(($"Función hash · {metodo}", "3 000 claves en ambas tablas: todas se encuentran, 200 ausentes no", ok,
                       $"cadena máx. = {t.LongitudMaximaCadena}"));
        }

        var tabla = new Table().RoundedBorder().Title("[bold]Verificación integrada (complementa las pruebas xUnit de Pruebas/)[/]");
        tabla.AddColumn("#").AddColumn("Grupo").AddColumn("Caso").AddColumn("Resultado").AddColumn("Detalle");
        int i2 = 0;
        foreach ((string g, string caso, bool ok, string det) in filas)
        {
            tabla.AddRow((++i2).ToString(System.Globalization.CultureInfo.InvariantCulture), Markup.Escape(g), Markup.Escape(caso),
                         ok ? "[green]✔ PASA[/]" : "[red]✘ FALLA[/]", Markup.Escape(det));
        }

        AnsiConsole.Write(tabla);
        int aprobadas = filas.Count(f => f.Ok);
        AnsiConsole.MarkupLine(aprobadas == filas.Count
            ? $"[green bold]✔ {aprobadas}/{filas.Count} verificaciones aprobadas.[/]"
            : $"[red bold]✘ {aprobadas}/{filas.Count} verificaciones aprobadas.[/]");
        return aprobadas == filas.Count;
    }
}
