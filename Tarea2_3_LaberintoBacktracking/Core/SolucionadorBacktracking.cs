using Tarea2_3_LaberintoBacktracking.Metricas;

namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>
/// Solucionador recursivo por <b>backtracking</b> (DFS con desmarcado). Busca la ruta
/// desde la entrada (1,1) hasta la salida (N-2, M-2) explorando en el orden fijo
/// Abajo → Derecha → Arriba → Izquierda.
/// <para>
/// Marcado de celdas:
/// <list type="bullet">
/// <item><see cref="Celda.RutaActiva"/>: el marco de esa celda sigue vivo en el Call Stack.</item>
/// <item><see cref="Celda.Descartada"/>: rama agotada sin éxito (backtrack).</item>
/// <item><see cref="Celda.Solucion"/>: celda confirmada al desenrollar la pila con éxito.</item>
/// </list>
/// </para>
/// <para>
/// Complejidad (V = celdas transitables): tiempo O(V) — cada celda se marca a lo sumo una
/// vez y genera ≤ 4 llamadas hijas, por lo que hay ≤ 4V + 1 invocaciones; espacio
/// auxiliar O(V) en el peor caso por la profundidad de la pila (camino serpenteante).
/// </para>
/// </summary>
public sealed class SolucionadorBacktracking
{
    /// <summary>Nombres de las direcciones en el orden de exploración.</summary>
    public static readonly string[] NombresDireccion = ["Abajo", "Derecha", "Arriba", "Izquierda"];

    // Orden de exploración exigido: Abajo, Derecha, Arriba, Izquierda.
    private static readonly int[] DeltaFila = [1, 0, -1, 0];
    private static readonly int[] DeltaColumna = [0, 1, 0, -1];

    private Laberinto _laberinto = null!;
    private TelemetriaRecursion _telemetria = null!;
    private Action<EventoPaso>? _observador;
    private int _destinoFila;
    private int _destinoColumna;

    /// <summary>
    /// Resuelve el laberinto in-place (las marcas quedan en la cuadrícula).
    /// </summary>
    /// <param name="laberinto">Laberinto a resolver; su exploración previa se reinicia.</param>
    /// <param name="telemetria">Telemetría donde se registran las métricas.</param>
    /// <param name="observador">
    /// Callback opcional por cada avance/retroceso/confirmación. Su costo (render, sleeps,
    /// asignaciones) se EXCLUYE de las métricas de tiempo y memoria.
    /// </param>
    /// <returns><c>true</c> si existe una ruta entrada → salida.</returns>
    public bool Resolver(Laberinto laberinto, TelemetriaRecursion telemetria, Action<EventoPaso>? observador = null)
    {
        ArgumentNullException.ThrowIfNull(laberinto);
        ArgumentNullException.ThrowIfNull(telemetria);

        laberinto.ReiniciarExploracion();
        _laberinto = laberinto;
        _telemetria = telemetria;
        _observador = observador;
        _destinoFila = laberinto.SalidaFila;
        _destinoColumna = laberinto.SalidaColumna;

        telemetria.Iniciar();
        bool exito = Explorar(laberinto.EntradaFila, laberinto.EntradaColumna);
        telemetria.Detener();

        telemetria.Exito = exito;
        _observador = null;
        return exito;
    }

    /// <summary>
    /// Función recursiva de backtracking. Cada invocación = un marco en el Call Stack.
    /// </summary>
    private unsafe bool Explorar(int fila, int columna)
    {
        byte sonda = 0;
        _telemetria.Entrar((nint)(&sonda));

        // ═════════════════════════════════════════════════════════════════════════
        // CASO BASE 1 (ÉXITO): se alcanzó la celda destino (N-2, M-2).
        //   Se marca como solución y se inicia el desenrollado exitoso de la pila:
        //   cada marco que reciba 'true' se marcará también como Solucion.
        // ═════════════════════════════════════════════════════════════════════════
        if (fila == _destinoFila && columna == _destinoColumna && _laberinto[fila, columna] == Celda.Libre)
        {
            _laberinto[fila, columna] = Celda.Solucion;
            _telemetria.LongitudRutaSolucion = 1;
            Notificar(TipoPaso.Solucion, fila, columna);
            _telemetria.Salir();
            return true;
        }

        // ═════════════════════════════════════════════════════════════════════════
        // CASO BASE 2 (PODA / INVÁLIDO): la llamada termina de inmediato si
        //   a) la coordenada está fuera de los límites de la cuadrícula,
        //   b) la celda es un muro, o
        //   c) la celda ya fue visitada (RutaActiva, Descartada o Solucion).
        //   La condición (c) garantiza la terminación: nunca se reentra en una celda.
        // ═════════════════════════════════════════════════════════════════════════
        if (!_laberinto.EnRango(fila, columna) || _laberinto[fila, columna] != Celda.Libre)
        {
            _telemetria.Salir();
            return false;
        }

        // ═════════════════════════════════════════════════════════════════════════
        // CASO RECURSIVO:
        //   1. Marcar la celda como parte de la ruta activa (decisión tentativa).
        //   2. Explorar recursivamente las 4 direcciones: Abajo, Derecha, Arriba,
        //      Izquierda. El primer subproblema que devuelva 'true' confirma la
        //      celda como Solucion y propaga el éxito hacia la entrada.
        //   3. BACKTRACK: si ninguna rama lleva a la salida, se desmarca la celda de
        //      la ruta activa (queda Descartada para no volver a explorarla) y se
        //      retorna 'false' para que el marco padre pruebe su siguiente dirección.
        // ═════════════════════════════════════════════════════════════════════════
        _laberinto[fila, columna] = Celda.RutaActiva;
        Notificar(TipoPaso.Avance, fila, columna);

        for (int d = 0; d < 4; d++)
        {
            if (Explorar(fila + DeltaFila[d], columna + DeltaColumna[d]))
            {
                _laberinto[fila, columna] = Celda.Solucion;
                _telemetria.LongitudRutaSolucion++;
                Notificar(TipoPaso.Solucion, fila, columna);
                _telemetria.Salir();
                return true;
            }
        }

        _laberinto[fila, columna] = Celda.Descartada;
        _telemetria.RegistrarRetroceso();
        Notificar(TipoPaso.Retroceso, fila, columna);
        _telemetria.Salir();
        return false;
    }

    private void Notificar(TipoPaso tipo, int fila, int columna)
    {
        if (_observador is null)
        {
            return;
        }

        _telemetria.PausarMedicion();
        _observador(new EventoPaso(tipo, fila, columna, _telemetria.ProfundidadActual));
        _telemetria.ReanudarMedicion();
    }
}
