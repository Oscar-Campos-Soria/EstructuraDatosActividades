using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>
/// Generador de laberintos perfectos (árbol de expansión: exactamente un camino entre
/// cualquier par de celdas) mediante el algoritmo <b>Recursive Backtracker</b>:
/// una búsqueda en profundidad (DFS) aleatorizada que "talla" pasillos sobre una
/// cuadrícula llena de muros.
/// <para>
/// Complejidad: O(C) en tiempo y O(C) de profundidad de pila en el peor caso, donde
/// C = ((N-1)/2)·((M-1)/2) es el número de nodos (celdas de coordenadas impares).
/// </para>
/// </summary>
public sealed class GeneradorLaberinto
{
    // Desplazamientos en el orden: Abajo, Derecha, Arriba, Izquierda.
    private static readonly int[] DeltaFila = [1, 0, -1, 0];
    private static readonly int[] DeltaColumna = [0, 1, 0, -1];

    private Laberinto _laberinto = null!;
    private Random _azar = null!;
    private TelemetriaRecursion _telemetria = null!;

    /// <summary>
    /// Genera un laberinto perfecto de <paramref name="filas"/> x <paramref name="columnas"/>.
    /// </summary>
    /// <param name="filas">Filas (impar ≥ 5).</param>
    /// <param name="columnas">Columnas (impar ≥ 5).</param>
    /// <param name="semilla">Semilla reproducible; si es <c>null</c> se elige una aleatoria (y queda registrada).</param>
    /// <param name="telemetria">Telemetría opcional para medir la recursión de generación.</param>
    public Laberinto Generar(int filas, int columnas, int? semilla = null, TelemetriaRecursion? telemetria = null)
    {
        int semillaEfectiva = semilla ?? Random.Shared.Next(1, int.MaxValue);
        _laberinto = new Laberinto(filas, columnas, semillaEfectiva);
        _azar = new Random(semillaEfectiva);
        _telemetria = telemetria ?? new TelemetriaRecursion();

        _telemetria.Iniciar();
        Tallar(_laberinto.EntradaFila, _laberinto.EntradaColumna);
        _telemetria.Detener();

        return _laberinto;
    }

    /// <summary>
    /// Paso recursivo del Recursive Backtracker sobre el nodo (<paramref name="fila"/>, <paramref name="columna"/>).
    /// </summary>
    private unsafe void Tallar(int fila, int columna)
    {
        byte sonda = 0;
        _telemetria.Entrar((nint)(&sonda));

        _laberinto[fila, columna] = Celda.Libre;

        // Orden aleatorio de las 4 direcciones (Fisher–Yates) en la PILA: cero asignaciones en el heap.
        Span<int> orden = stackalloc int[] { 0, 1, 2, 3 };
        for (int i = orden.Length - 1; i > 0; i--)
        {
            int j = _azar.Next(i + 1);
            (orden[i], orden[j]) = (orden[j], orden[i]);
        }

        bool tallóAlgunVecino = false;

        // ─────────────────────────────────────────────────────────────────────────
        // CASO RECURSIVO:
        //   Para cada vecino a distancia 2 (en orden aleatorio) que siga siendo muro
        //   (no visitado) y esté dentro del borde, se derriba el muro intermedio y se
        //   invoca Tallar(vecino). Cada llamada reduce el problema: hay un nodo no
        //   visitado menos, por lo que la recursión siempre converge.
        // ─────────────────────────────────────────────────────────────────────────
        for (int k = 0; k < orden.Length; k++)
        {
            int d = orden[k];
            int vecinoFila = fila + (2 * DeltaFila[d]);
            int vecinoColumna = columna + (2 * DeltaColumna[d]);

            bool dentroDelBorde = vecinoFila > 0 && vecinoFila < _laberinto.Filas - 1
                               && vecinoColumna > 0 && vecinoColumna < _laberinto.Columnas - 1;

            if (dentroDelBorde && _laberinto[vecinoFila, vecinoColumna] == Celda.Muro)
            {
                _laberinto[fila + DeltaFila[d], columna + DeltaColumna[d]] = Celda.Libre;
                tallóAlgunVecino = true;
                Tallar(vecinoFila, vecinoColumna);
            }
        }

        // ─────────────────────────────────────────────────────────────────────────
        // CASO BASE:
        //   El nodo actual ya no tiene vecinos sin visitar (todos fueron tallados o
        //   están fuera del borde). El bucle termina sin nuevas llamadas y la función
        //   retorna: el marco se libera y el DFS "retrocede" al nodo anterior.
        //   Si nunca se talló un vecino desde aquí, el nodo es un callejón sin salida.
        // ─────────────────────────────────────────────────────────────────────────
        if (!tallóAlgunVecino)
        {
            _telemetria.RegistrarRetroceso();
        }

        _telemetria.Salir();
    }
}
