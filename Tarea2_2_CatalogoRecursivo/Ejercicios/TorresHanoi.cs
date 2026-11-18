using System.Numerics;
using Tarea2_2_CatalogoRecursivo.Core;

namespace Tarea2_2_CatalogoRecursivo.Ejercicios;

/// <summary>
/// Un movimiento de las Torres de Hanói.
/// </summary>
/// <param name="Disco">Tamaño del disco (1 = el más pequeño).</param>
/// <param name="Origen">Torre de donde sale el disco.</param>
/// <param name="Destino">Torre a donde llega el disco.</param>
public readonly record struct Movimiento(int Disco, char Origen, char Destino);

/// <summary>
/// Torres de Hanói: mover n discos de la torre A a la C usando B como auxiliar,
/// sin colocar nunca un disco grande sobre uno pequeño.
/// </summary>
public sealed class TorresHanoi : IEjercicioRecursivo
{
    /// <summary>Límite seguro: 2²⁰ − 1 ≈ 1 millón de movimientos.</summary>
    public const int MaximoDiscos = 20;

    /// <summary>Límite para la animación/visualización gráfica (255 movimientos).</summary>
    public const int MaximoVisualizacion = 8;

    /// <summary>Límite recomendado para mostrar la prueba de escritorio.</summary>
    public const int MaximoTraza = 4;

    /// <inheritdoc />
    public string Nombre => "Torres de Hanói";

    /// <inheritdoc />
    public string Descripcion => "Mover n discos de A → C usando B; movimientos = 2ⁿ − 1";

    /// <inheritdoc />
    public string CasoBase => "n = 1 → mover el disco directamente al destino";

    /// <inheritdoc />
    public string CasoRecursivo => "Hanoi(n−1, origen→aux) · mover disco n · Hanoi(n−1, aux→destino)";

    /// <inheritdoc />
    public Complejidad ComplejidadRecursiva { get; } = new("O(2ⁿ)", "O(n)");

    /// <inheritdoc />
    public Complejidad ComplejidadIterativa { get; } = new("O(2ⁿ)", "O(1)");

    /// <summary>Resuelve de forma recursiva de A a C.</summary>
    /// <param name="discos">Número de discos entre 1 y <see cref="MaximoDiscos"/>.</param>
    /// <param name="traza">Trazador opcional del Call Stack.</param>
    /// <param name="alMover">Callback opcional invocado en cada movimiento (para animar).</param>
    /// <returns>Total de movimientos realizados.</returns>
    public long Recursivo(int discos, CallStackTracer? traza = null, Action<Movimiento>? alMover = null)
    {
        Validar(discos);
        return Resolver(discos, 'A', 'C', 'B', traza, alMover);
    }

    /// <summary>
    /// Resuelve de forma iterativa usando la propiedad binaria del problema:
    /// en el movimiento i se mueve el disco (ceros finales de i) + 1, de la torre
    /// (i &amp; (i − 1)) mod 3 a la torre ((i | (i − 1)) + 1) mod 3.
    /// </summary>
    /// <returns>Total de movimientos realizados.</returns>
    public long Iterativo(int discos, Action<Movimiento>? alMover = null)
    {
        Validar(discos);

        // Con n impar la fórmula termina en la clavija 2 y con n par en la 1;
        // se ajusta el mapeo para que el destino siempre sea la torre C.
        char[] torres = discos % 2 == 1 ? ['A', 'B', 'C'] : ['A', 'C', 'B'];
        long total = (1L << discos) - 1;

        for (long i = 1; i <= total; i++)
        {
            int disco = BitOperations.TrailingZeroCount(i) + 1;
            char origen = torres[(int)((i & (i - 1)) % 3)];
            char destino = torres[(int)(((i | (i - 1)) + 1) % 3)];
            alMover?.Invoke(new Movimiento(disco, origen, destino));
        }

        return total;
    }

    /// <summary>Obtiene la lista completa de movimientos (recursiva o iterativa).</summary>
    public IReadOnlyList<Movimiento> ListarMovimientos(int discos, bool recursivo)
    {
        var movimientos = new List<Movimiento>();
        if (recursivo)
            Recursivo(discos, alMover: movimientos.Add);
        else
            Iterativo(discos, movimientos.Add);
        return movimientos;
    }

    private static long Resolver(
        int n, char origen, char destino, char auxiliar,
        CallStackTracer? traza, Action<Movimiento>? alMover)
    {
        traza?.Push($"Hanoi({n}, {origen}→{destino}, aux={auxiliar})");

        // ───────── CASO BASE ─────────
        // Un solo disco: se mueve directamente y termina la recursión.
        if (n == 1)
        {
            alMover?.Invoke(new Movimiento(1, origen, destino));
            traza?.CasoBase($"Mover disco 1: {origen} → {destino}");
            traza?.Pop(1L);
            return 1;
        }

        // ───────── CASO RECURSIVO ─────────
        // 1) Mover los n − 1 discos superiores al auxiliar.
        long movimientos = Resolver(n - 1, origen, auxiliar, destino, traza, alMover);

        // 2) Mover el disco más grande (n) a su destino.
        alMover?.Invoke(new Movimiento(n, origen, destino));
        traza?.Accion($"Mover disco {n}: {origen} → {destino}");
        movimientos++;

        // 3) Mover los n − 1 discos del auxiliar encima del disco n.
        movimientos += Resolver(n - 1, auxiliar, destino, origen, traza, alMover);

        traza?.Pop(movimientos);
        return movimientos;
    }

    private static void Validar(int discos)
    {
        if (discos is < 1 or > MaximoDiscos)
            throw new ArgumentOutOfRangeException(nameof(discos), $"Los discos deben estar entre 1 y {MaximoDiscos}.");
    }
}

/// <summary>
/// Estado de las tres torres. Valida cada movimiento según las reglas del juego.
/// </summary>
public sealed class EstadoTorres
{
    /// <summary>Nombres de las torres en orden.</summary>
    public static IReadOnlyList<char> Torres { get; } = ['A', 'B', 'C'];

    private readonly Dictionary<char, List<int>> _torres;

    /// <summary>Crea el estado inicial con todos los discos en la torre A.</summary>
    public EstadoTorres(int discos)
    {
        Discos = discos;
        _torres = Torres.ToDictionary(t => t, _ => new List<int>());
        for (int d = discos; d >= 1; d--)
            _torres['A'].Add(d);
    }

    /// <summary>Número total de discos.</summary>
    public int Discos { get; }

    /// <summary>Indica si todos los discos llegaron a la torre C.</summary>
    public bool Resuelto => _torres['C'].Count == Discos;

    /// <summary>Discos de una torre, de abajo hacia arriba.</summary>
    public IReadOnlyList<int> DiscosEn(char torre) => _torres[torre];

    /// <summary>Aplica un movimiento validando las reglas.</summary>
    /// <exception cref="InvalidOperationException">Si el movimiento rompe las reglas.</exception>
    public void Aplicar(Movimiento movimiento)
    {
        var origen = _torres[movimiento.Origen];
        var destino = _torres[movimiento.Destino];

        if (origen.Count == 0 || origen[^1] != movimiento.Disco)
            throw new InvalidOperationException(
                $"Movimiento inválido: el disco {movimiento.Disco} no está en la cima de {movimiento.Origen}.");

        if (destino.Count > 0 && destino[^1] < movimiento.Disco)
            throw new InvalidOperationException(
                $"Movimiento inválido: el disco {movimiento.Disco} no puede ir sobre el disco {destino[^1]}.");

        origen.RemoveAt(origen.Count - 1);
        destino.Add(movimiento.Disco);
    }
}
