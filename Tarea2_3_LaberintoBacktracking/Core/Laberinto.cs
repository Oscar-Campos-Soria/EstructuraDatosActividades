namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>
/// Cuadrícula rectangular N x M (ambas dimensiones impares) almacenada en un arreglo
/// plano fila-mayor. Las celdas con coordenadas impares son "nodos"; las pares son
/// muros o conexiones entre nodos. Entrada fija en (1,1) y salida en (N-2, M-2).
/// </summary>
public sealed class Laberinto
{
    /// <summary>Dimensión mínima admitida (genera un laberinto de 2x2 nodos).</summary>
    public const int DimensionMinima = 5;

    private readonly Celda[] _celdas;

    /// <summary>Crea una cuadrícula llena de muros.</summary>
    public Laberinto(int filas, int columnas, int semilla)
    {
        if (filas < DimensionMinima || columnas < DimensionMinima)
        {
            throw new ArgumentOutOfRangeException(nameof(filas), $"Las dimensiones mínimas son {DimensionMinima}x{DimensionMinima}.");
        }

        if (filas % 2 == 0 || columnas % 2 == 0)
        {
            throw new ArgumentException("Las dimensiones del laberinto deben ser impares.", nameof(filas));
        }

        Filas = filas;
        Columnas = columnas;
        Semilla = semilla;
        _celdas = new Celda[filas * columnas]; // Celda.Muro == 0 → todo muro.
    }

    private Laberinto(Laberinto origen)
    {
        Filas = origen.Filas;
        Columnas = origen.Columnas;
        Semilla = origen.Semilla;
        _celdas = (Celda[])origen._celdas.Clone();
    }

    /// <summary>Número de filas (N).</summary>
    public int Filas { get; }

    /// <summary>Número de columnas (M).</summary>
    public int Columnas { get; }

    /// <summary>Semilla usada para generar el laberinto (reproducibilidad).</summary>
    public int Semilla { get; }

    /// <summary>Fila de la celda de entrada.</summary>
    public int EntradaFila => 1;

    /// <summary>Columna de la celda de entrada.</summary>
    public int EntradaColumna => 1;

    /// <summary>Fila de la celda de salida.</summary>
    public int SalidaFila => Filas - 2;

    /// <summary>Columna de la celda de salida.</summary>
    public int SalidaColumna => Columnas - 2;

    /// <summary>Texto "NxM".</summary>
    public string Dimensiones => $"{Filas}x{Columnas}";

    /// <summary>Acceso a una celda.</summary>
    public Celda this[int fila, int columna]
    {
        get => _celdas[(fila * Columnas) + columna];
        set => _celdas[(fila * Columnas) + columna] = value;
    }

    /// <summary>Normaliza una dimensión solicitada al impar válido más cercano (hacia arriba).</summary>
    public static int NormalizarDimension(int n)
    {
        if (n < DimensionMinima)
        {
            return DimensionMinima;
        }

        return n % 2 == 0 ? n + 1 : n;
    }

    /// <summary>Indica si la coordenada está dentro de la cuadrícula.</summary>
    public bool EnRango(int fila, int columna) =>
        (uint)fila < (uint)Filas && (uint)columna < (uint)Columnas;

    /// <summary>Cantidad de celdas transitables V (vértices del grafo implícito).</summary>
    public int ContarPasillos()
    {
        int total = 0;
        foreach (Celda celda in _celdas)
        {
            if (celda != Celda.Muro)
            {
                total++;
            }
        }

        return total;
    }

    /// <summary>Restaura todas las celdas transitables a <see cref="Celda.Libre"/>.</summary>
    public void ReiniciarExploracion()
    {
        for (int i = 0; i < _celdas.Length; i++)
        {
            if (_celdas[i] != Celda.Muro)
            {
                _celdas[i] = Celda.Libre;
            }
        }
    }

    /// <summary>Copia profunda (para resolver varias veces el mismo laberinto).</summary>
    public Laberinto Clonar() => new(this);
}
