using Spectre.Console;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;
using Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Internos;

namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>
/// Pruebas de corrección: cada algoritmo se ejecuta sobre casos límite y el resultado se compara con
/// <c>Array.Sort</c>, que aquí se usa <b>solo como oráculo de verificación</b>.
/// </summary>
public static class PruebasCorreccion
{
    /// <summary>Ejecuta todas las pruebas, imprime una tabla y devuelve <c>true</c> si todas pasan.</summary>
    public static bool Ejecutar()
    {
        var filas = new List<(string Algoritmo, string Caso, bool Ok, string Detalle)>();
        var rnd = new Random(7);
        var casos = new List<(string Nombre, int[] Datos)>
        {
            ("vacío", []),
            ("1 elemento", [42]),
            ("2 elementos invertidos", [2, 1]),
            ("todos iguales (1 000)", Enumerable.Repeat(7, 1_000).ToArray()),
            ("muchos duplicados (5 000 en [0, 9])", Enumerable.Range(0, 5_000).Select(_ => rnd.Next(10)).ToArray()),
            ("extremos int.MinValue/MaxValue y negativos", [int.MaxValue, -1, 0, int.MinValue, 5, -5, int.MaxValue, int.MinValue, 1]),
            ("ordenado (5 000)", Enumerable.Range(1, 5_000).ToArray()),
            ("inverso (5 000)", Enumerable.Range(1, 5_000).Reverse().ToArray()),
            ("órgano 1…n…1 (5 001)", [.. Enumerable.Range(1, 2_500), .. Enumerable.Range(1, 2_501).Reverse()]),
            ("aleatorio impar (20 001)", Enumerable.Range(0, 20_001).Select(_ => rnd.Next(-1_000_000, 1_000_001)).ToArray()),
        };

        // ── Internos (incluye las 3 secuencias de ShellSort) ──
        var internos = new List<IOrdenamientoInterno>(Catalogo.Internos.Values)
        {
            new ShellSort(SecuenciaShell.Shell),
            new ShellSort(SecuenciaShell.Knuth),
        };
        foreach (IOrdenamientoInterno alg in internos)
        {
            foreach ((string nombre, int[] datos) in casos)
            {
                int[] copia = (int[])datos.Clone();
                int[] esperado = (int[])datos.Clone();
                Array.Sort(esperado);
                alg.Ordenar(copia, new Contadores());
                filas.Add((alg.Ficha.Nombre, nombre, copia.AsSpan().SequenceEqual(esperado), string.Empty));
            }
        }

        foreach (Condicion cond in new[] { Condicion.Ordenado, Condicion.Inverso })
        {
            int[] d = GeneradorDatos.Generar(cond, 100_000, 1);
            var c = new Contadores();
            new QuickSort().Ordenar(d, c);
            bool ok = IsOrdenado(d) && c.ProfundidadMaximaPila <= 17;
            filas.Add(("Quicksort", $"N = 100 000 {cond.ToString().ToLowerInvariant()}: sin desbordamiento, pila ≤ ⌈log₂ n⌉ = 17", ok,
                       $"pila máx. = {c.ProfundidadMaximaPila}"));
        }

        var cr = new Contadores();
        new RadixSort().Ordenar([3, -3, 2, -2], cr);
        filas.Add(("Radix Sort (LSD)", "no comparativo: 0 comparaciones", cr.Comparaciones == 0, $"comparaciones = {cr.Comparaciones}"));

        // ── Externos ──
        string dir = Path.Combine(Path.GetTempPath(), $"pruebas_ordenamiento_{Environment.ProcessId}");
        Directory.CreateDirectory(dir);
        int buferOriginal = ConfiguracionES.TamanoBufer;
        try
        {
            foreach ((string id, IOrdenamientoExterno alg) in Catalogo.Externos)
            {
                foreach ((string nombre, int[] datos) in casos)
                {
                    filas.Add((alg.Ficha.Nombre, nombre, OrdenarArchivo(alg, datos, dir, out _), string.Empty));
                }

                ConfiguracionES.TamanoBufer = 16;   // búfer mínimo: 4 enteros
                int[] grande = casos[^1].Datos;
                filas.Add((alg.Ficha.Nombre, "búfer de solo 16 bytes (4 enteros), 20 001 aleatorios", OrdenarArchivo(alg, grande, dir, out _), string.Empty));
                ConfiguracionES.TamanoBufer = buferOriginal;
            }

            // Número de pasadas esperado.
            int[] ord = GeneradorDatos.Generar(Condicion.Ordenado, 10_000, 1);
            int[] inv = GeneradorDatos.Generar(Condicion.Inverso, 10_000, 1);
            OrdenarArchivo(Catalogo.Externos["mezcla-directa"], ord, dir, out Contadores cd);
            filas.Add(("Mezcla Directa", "pasadas = ⌈log₂ 10 000⌉ = 14 aun con datos ordenados", cd.Pasadas == 14, $"pasadas = {cd.Pasadas}"));
            OrdenarArchivo(Catalogo.Externos["mezcla-natural"], ord, dir, out Contadores cn1);
            filas.Add(("Mezcla Natural", "datos ordenados: 1 racha ⇒ 0 fusiones (Ω(n))", cn1.Pasadas == 0, $"fusiones = {cn1.Pasadas}"));
            OrdenarArchivo(Catalogo.Externos["mezcla-natural"], inv, dir, out Contadores cn2);
            filas.Add(("Mezcla Natural", "inverso: 10 000 rachas ⇒ ⌈log₂ 10 000⌉ = 14 fusiones", cn2.Pasadas == 14, $"fusiones = {cn2.Pasadas}"));

            // Intercalación de 2 y de 3 archivos.
            var inter = new IntercalacionExterna();
            (string Caso, int[][] Archivos)[] mezclas =
            [
                ("2 archivos, uno vacío", [[], [1, 2, 3]]),
                ("2 archivos con duplicados cruzados", [[1, 3, 3, 5, 7], [2, 3, 3, 6]]),
                ("2 archivos disjuntos (F1 < F2)", [Enumerable.Range(1, 1_000).ToArray(), Enumerable.Range(1_001, 1_000).ToArray()]),
                ("3 archivos (intercalación multivía)", [[-5, 0, 9], [1, 1, 2], [-10, 100]]),
            ];
            foreach ((string caso, int[][] archivos) in mezclas)
            {
                var rutas = new List<string>();
                for (int i = 0; i < archivos.Length; i++)
                {
                    string r = Path.Combine(dir, $"I{i}.bin");
                    ArchivoEnteros.Guardar(r, archivos[i]);
                    rutas.Add(r);
                }

                string salida = Path.Combine(dir, "IS.bin");
                inter.IntercalarVarios(rutas, salida, new Contadores());
                int[] esperado = archivos.SelectMany(a => a).ToArray();
                Array.Sort(esperado);
                filas.Add(("Intercalación", caso, ArchivoEnteros.Leer(salida).AsSpan().SequenceEqual(esperado), string.Empty));
            }
        }
        finally
        {
            ConfiguracionES.TamanoBufer = buferOriginal;
            Directory.Delete(dir, recursive: true);
        }

        // ── Reporte ──
        var tabla = new Table().RoundedBorder().Title("[bold]Pruebas de corrección (oráculo: Array.Sort)[/]");
        tabla.AddColumn("#").AddColumn("Algoritmo").AddColumn("Caso").AddColumn("Resultado").AddColumn("Detalle");
        int k = 0;
        foreach ((string a, string caso, bool ok, string det) in filas)
        {
            tabla.AddRow((++k).ToString(System.Globalization.CultureInfo.InvariantCulture), Markup.Escape(a), Markup.Escape(caso),
                         ok ? "[green]✔ PASA[/]" : "[red]✘ FALLA[/]", Markup.Escape(det));
        }

        AnsiConsole.Write(tabla);
        int aprobadas = filas.Count(f => f.Ok);
        AnsiConsole.MarkupLine(aprobadas == filas.Count
            ? $"[green bold]✔ {aprobadas}/{filas.Count} pruebas aprobadas.[/]"
            : $"[red bold]✘ {aprobadas}/{filas.Count} pruebas aprobadas.[/]");
        return aprobadas == filas.Count;
    }

    private static bool OrdenarArchivo(IOrdenamientoExterno alg, int[] datos, string dir, out Contadores c)
    {
        c = new Contadores();
        string entrada = Path.Combine(dir, "E.bin"), salida = Path.Combine(dir, "S.bin");
        ArchivoEnteros.Guardar(entrada, datos);
        alg.Ordenar(entrada, salida, Path.Combine(dir, "trabajo"), c);
        int[] esperado = (int[])datos.Clone();
        Array.Sort(esperado);
        return ArchivoEnteros.Leer(salida).AsSpan().SequenceEqual(esperado);
    }

    private static bool IsOrdenado(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i - 1] > a[i])
            {
                return false;
            }
        }

        return true;
    }
}
