using System.Diagnostics;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

/// <summary>Ficha técnica de un método de búsqueda.</summary>
/// <param name="Id">Identificador estable (CLI, API, CSV).</param>
/// <param name="Nombre">Nombre visible.</param>
/// <param name="Familia">Secuencial, Binaria o Hash.</param>
/// <param name="Requisito">Prerrequisito sobre los datos o la estructura.</param>
/// <param name="Mejor">Mejor caso.</param>
/// <param name="Promedio">Caso promedio.</param>
/// <param name="Peor">Peor caso.</param>
/// <param name="Espacio">Memoria adicional.</param>
public sealed record FichaBusqueda(string Id, string Nombre, string Familia, string Requisito, string Mejor, string Promedio, string Peor, string Espacio);

/// <summary>Estadísticas de construcción de la estructura de búsqueda.</summary>
/// <param name="RelojMs">Tiempo de reloj de la construcción (ordenar, copiar o insertar).</param>
/// <param name="CpuMs">Tiempo de CPU de la construcción.</param>
/// <param name="Colisiones">Colisiones al insertar (hash).</param>
/// <param name="Redimensionamientos">Rehashings (hash).</param>
/// <param name="AlfaFinal">α final (hash).</param>
/// <param name="Capacidad">m (hash).</param>
/// <param name="LongitudMaxCadena">Cadena más larga (encadenamiento).</param>
/// <param name="SondasInsercionProm">Sondas promedio por inserción (hash).</param>
public sealed record EstadisticasConstruccion(double RelojMs, double CpuMs, long Colisiones, int Redimensionamientos, double AlfaFinal,
                                              int Capacidad, int LongitudMaxCadena, double SondasInsercionProm);

/// <summary>Estructura lista para buscar (adaptador común de los 6 métodos).</summary>
public interface IBuscador
{
    /// <summary>Busca la clave.</summary>
    ResultadoBusqueda Buscar(int clave);

    /// <summary>Comprueba que el resultado sea correcto respecto al conjunto original.</summary>
    bool Correcto(int clave, ResultadoBusqueda r, bool debeExistir);

    /// <summary>Pasos de la búsqueda (vista paso a paso).</summary>
    List<PasoBusqueda> Pasos(int clave);
}

/// <summary>Registro central de los métodos evaluados, sus fichas y sus fórmulas teóricas.</summary>
public static class Catalogo
{
    /// <summary>Fichas de los 6 métodos del experimento.</summary>
    public static IReadOnlyList<FichaBusqueda> Fichas { get; } =
    [
        new("secuencial", "Secuencial", "Secuencial", "Ninguno (cualquier orden)", "Ω(1)", "Θ(n)", "O(n)", "O(1)"),
        new("secuencial-centinela", "Secuencial con centinela", "Secuencial", "Una posición libre al final", "Ω(1)", "Θ(n)", "O(n)", "O(1)"),
        new("binaria", "Binaria iterativa", "Binaria", "Arreglo ordenado (ordenar: Θ(n log n))", "Ω(1)", "Θ(log n)", "O(log n)", "O(1)"),
        new("hash-encadenamiento", "Hash · encadenamiento", "Hash", "Tabla de m cubetas + listas", "Ω(1)", "Θ(1 + α)", "O(n)", "O(n + m)"),
        new("hash-doble", "Hash · doble dispersión", "Hash", "Tabla de m celdas, α < 1", "Ω(1)", "Θ(1/(1−α))", "O(n)", "O(m)"),
        new("hash-lineal", "Hash · sondeo lineal", "Hash", "Tabla de m celdas, α < 1", "Ω(1)", "Θ(1/(1−α)²)", "O(n)", "O(m)"),
    ];

    /// <summary>Ficha por identificador.</summary>
    public static FichaBusqueda Ficha(string id) => Fichas.First(f => f.Id == id);

    /// <summary>
    /// Valor esperado según la teoría (Tarea 6.1) y la métrica a la que se refiere:
    /// <list type="bullet">
    /// <item>Secuencial: exitosa (n + 1)/2, fallida n comparaciones (con centinela, n + 1).</item>
    /// <item>Binaria (comparación de tres vías): exitosa ≈ log₂(n + 1) − 1, fallida ≈ log₂(n + 1).</item>
    /// <item>Encadenamiento: exitosa 1 + α/2, fallida α comparaciones.</item>
    /// <item>Doble dispersión (hashing uniforme): exitosa (1/α)·ln(1/(1−α)), fallida 1/(1−α) sondas.</item>
    /// <item>Sondeo lineal (Knuth): exitosa ½(1 + 1/(1−α)), fallida ½(1 + 1/(1−α)²) sondas.</item>
    /// </list>
    /// </summary>
    public static (double Valor, string Metrica) Teoria(string id, Escenario e, int n, double alfa)
    {
        bool ok = e == Escenario.Exitosa;
        return id switch
        {
            "secuencial" => (ok ? (n + 1) / 2.0 : n, "comparaciones"),
            "secuencial-centinela" => (ok ? (n + 1) / 2.0 : n + 1, "comparaciones"),
            "binaria" => (ok ? Math.Log2(n + 1) - 1 : Math.Log2(n + 1), "comparaciones"),
            "hash-encadenamiento" => (ok ? 1 + (alfa / 2) : alfa, "comparaciones"),
            "hash-doble" => (ok ? (1 / alfa) * Math.Log(1 / (1 - alfa)) : 1 / (1 - alfa), "sondas"),
            "hash-lineal" => (ok ? 0.5 * (1 + (1 / (1 - alfa))) : 0.5 * (1 + (1 / ((1 - alfa) * (1 - alfa)))), "sondas"),
            _ => (double.NaN, string.Empty),
        };
    }

    /// <summary>
    /// Construye la estructura del método <paramref name="id"/> a partir de <paramref name="datos"/> y mide su costo.
    /// </summary>
    /// <param name="id">Método.</param>
    /// <param name="datos">Claves distintas en orden aleatorio.</param>
    /// <param name="alfaObjetivo">
    /// Si es &gt; 0 (solo hash), la tabla se crea con m = siguiente primo ≥ n/α y <b>sin</b> redimensionamiento,
    /// para fijar el factor de carga. Si es 0 se usa la configuración por defecto (crece con rehashing).
    /// </param>
    /// <param name="estadisticas">Costo y estadísticas de la construcción.</param>
    public static IBuscador Construir(string id, int[] datos, double alfaObjetivo, out EstadisticasConstruccion estadisticas)
    {
        ArgumentNullException.ThrowIfNull(datos);
        TimeSpan cpu0 = Process.GetCurrentProcess().TotalProcessorTime;
        long t0 = Stopwatch.GetTimestamp();
        IBuscador b;
        long colisiones = 0;
        int redim = 0, capacidad = 0, maxCadena = 0;
        double alfa = 0, sondasIns = 0;

        switch (id)
        {
            case "secuencial":
                b = new BuscadorSecuencial(datos);
                break;
            case "secuencial-centinela":
                b = new BuscadorCentinela(datos);
                break;
            case "binaria":
                b = new BuscadorBinaria(datos);   // incluye el costo de ordenar
                break;
            default:
                ITablaHash<int, int> tabla = CrearTabla(id, datos.Length, alfaObjetivo);
                long sondas = 0;
                for (int i = 0; i < datos.Length; i++)
                {
                    sondas += tabla.Insertar(datos[i], i).Sondas;   // valor = posición en el arreglo original
                }

                colisiones = tabla.ColisionesTotales;
                redim = tabla.Redimensionamientos;
                capacidad = tabla.Capacidad;
                alfa = tabla.FactorCarga;
                sondasIns = (double)sondas / datos.Length;
                maxCadena = tabla is TablaHashEncadenamiento<int, int> enc ? enc.LongitudMaximaCadena : 0;
                b = new BuscadorHash(tabla, datos);
                break;
        }

        double reloj = Stopwatch.GetElapsedTime(t0).TotalMilliseconds;
        double cpu = (Process.GetCurrentProcess().TotalProcessorTime - cpu0).TotalMilliseconds;
        estadisticas = new EstadisticasConstruccion(reloj, cpu, colisiones, redim, alfa, capacidad, maxCadena, sondasIns);
        return b;
    }

    /// <summary>Crea la tabla hash del método indicado.</summary>
    public static ITablaHash<int, int> CrearTabla(string id, int n, double alfaObjetivo)
    {
        bool fijo = alfaObjetivo > 0;
        int m = fijo ? FuncionesHash.SiguientePrimo((int)Math.Ceiling(n / alfaObjetivo)) : 11;
        return id switch
        {
            "hash-encadenamiento" => new TablaHashEncadenamiento<int, int>(m, fijo ? double.PositiveInfinity : 1.0),
            "hash-doble" => new TablaHashDireccionamientoAbierto<int, int>(m, fijo ? 0.999 : 0.7, EstrategiaSondeo.DobleDispersion),
            "hash-lineal" => new TablaHashDireccionamientoAbierto<int, int>(m, fijo ? 0.999 : 0.5, EstrategiaSondeo.Lineal),
            _ => throw new ArgumentException($"No es un método hash: {id}", nameof(id)),
        };
    }

    // ───────────────────────── Adaptadores ─────────────────────────

    private sealed class BuscadorSecuencial(int[] datos) : IBuscador
    {
        public ResultadoBusqueda Buscar(int clave) => BusquedaSecuencial.Estandar(datos, clave);

        public bool Correcto(int clave, ResultadoBusqueda r, bool debeExistir) =>
            r.Encontrado == debeExistir && (!r.Encontrado || datos[r.IndiceOCuba] == clave);

        public List<PasoBusqueda> Pasos(int clave) => BusquedaSecuencial.Pasos(datos, clave);
    }

    private sealed class BuscadorCentinela : IBuscador
    {
        private readonly int[] _conEspacio;

        public BuscadorCentinela(int[] datos)
        {
            _conEspacio = new int[datos.Length + 1];   // n + 1: la última posición es para el centinela
            Array.Copy(datos, _conEspacio, datos.Length);
        }

        public ResultadoBusqueda Buscar(int clave) => BusquedaSecuencial.ConCentinela(_conEspacio, clave);

        public bool Correcto(int clave, ResultadoBusqueda r, bool debeExistir) =>
            r.Encontrado == debeExistir && (!r.Encontrado || _conEspacio[r.IndiceOCuba] == clave);

        public List<PasoBusqueda> Pasos(int clave)
        {
            List<PasoBusqueda> p = BusquedaSecuencial.Pasos(_conEspacio.AsSpan(0, _conEspacio.Length - 1), clave);
            if (p.Count == _conEspacio.Length - 1 && !p[^1].Decision.StartsWith('¡'))
            {
                p.Add(new PasoBusqueda(_conEspacio.Length - 1, clave.ToString(System.Globalization.CultureInfo.InvariantCulture),
                                       "centinela a[n] = clave → el ciclo termina sin comprobar i < n · no existe"));
            }

            return p;
        }
    }

    private sealed class BuscadorBinaria : IBuscador
    {
        private readonly int[] _ordenados;

        public BuscadorBinaria(int[] datos)
        {
            _ordenados = (int[])datos.Clone();
            Array.Sort(_ordenados);   // ordenamiento previo (introsort de .NET): su costo se mide como "Construccion"
        }

        public ResultadoBusqueda Buscar(int clave) => BusquedaBinaria.Iterativa(_ordenados, clave);

        public bool Correcto(int clave, ResultadoBusqueda r, bool debeExistir) =>
            r.Encontrado == debeExistir && (!r.Encontrado || _ordenados[r.IndiceOCuba] == clave);

        public List<PasoBusqueda> Pasos(int clave) => BusquedaBinaria.Pasos(_ordenados, clave);
    }

    private sealed class BuscadorHash(ITablaHash<int, int> tabla, int[] datos) : IBuscador
    {
        public ResultadoBusqueda Buscar(int clave) => tabla.Buscar(clave, out _);

        public bool Correcto(int clave, ResultadoBusqueda r, bool debeExistir)
        {
            ResultadoBusqueda otra = tabla.Buscar(clave, out int posicion);
            return r.Encontrado == debeExistir && otra.Encontrado == debeExistir && (!debeExistir || datos[posicion] == clave);
        }

        public List<PasoBusqueda> Pasos(int clave) => tabla.Pasos(clave);
    }
}
