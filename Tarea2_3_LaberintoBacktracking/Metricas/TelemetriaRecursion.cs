using System.Diagnostics;

namespace Tarea2_3_LaberintoBacktracking.Metricas;

/// <summary>
/// Instrumentación de bajo costo para algoritmos recursivos. Registra profundidad del
/// Call Stack, número de invocaciones, retrocesos, tiempo y memoria.
/// <para>
/// El reloj y el contador de asignaciones se pueden pausar (<see cref="PausarMedicion"/>)
/// para excluir el costo de renderizado cuando un observador anima la ejecución.
/// </para>
/// <para>
/// Tamaño real del marco: el método recursivo pasa la dirección de una variable local
/// (<c>&amp;sonda</c>) en cada entrada. La diferencia absoluta entre las direcciones en
/// profundidad 1 y 2 es exactamente el tamaño de un marco de pila de ese método,
/// medido sobre el código nativo generado por el JIT.
/// </para>
/// </summary>
public sealed class TelemetriaRecursion
{
    /// <summary>Estimación usada si no fue posible medir el marco (profundidad &lt; 2).</summary>
    public const int BytesPorMarcoPorDefecto = 128;

    private readonly Stopwatch _reloj = new();
    private long _bytesInicio;
    private long _bytesExcluidos;
    private long _bytesInicioPausa;
    private nint _sondaNivel1;
    private nint _sondaNivel2;

    /// <summary>Marcos del método recursivo vivos en este instante.</summary>
    public int ProfundidadActual { get; private set; }

    /// <summary>Pico de marcos simultáneos en el Call Stack.</summary>
    public int ProfundidadMaximaAlcanzada { get; private set; }

    /// <summary>Total de invocaciones del método recursivo (incluye las podadas por caso base).</summary>
    public long TotalLlamadasRecursivas { get; private set; }

    /// <summary>Veces que el algoritmo deshizo una decisión al encontrar un callejón sin salida.</summary>
    public long TotalRetrocesos { get; private set; }

    /// <summary>Celdas de la ruta válida entrada → salida (0 si no hay solución).</summary>
    public int LongitudRutaSolucion { get; set; }

    /// <summary>Ticks de <see cref="Stopwatch"/> (resolución de <see cref="Stopwatch.Frequency"/>).</summary>
    public long Ticks => _reloj.ElapsedTicks;

    /// <summary>Tiempo de ejecución puro en microsegundos.</summary>
    public double TiempoMicrosegundos => _reloj.ElapsedTicks * 1_000_000.0 / Stopwatch.Frequency;

    /// <summary>Bytes asignados en el heap administrado por el hilo durante la medición.</summary>
    public long MemoriaAsignadaBytes { get; private set; }

    /// <summary>Tamaño de un marco de pila medido empíricamente (0 si no se pudo medir).</summary>
    public int BytesPorMarcoMedido =>
        _sondaNivel1 != 0 && _sondaNivel2 != 0 ? (int)Math.Abs((long)_sondaNivel1 - _sondaNivel2) : 0;

    /// <summary>Tamaño de marco efectivo usado en las estimaciones.</summary>
    public int BytesPorMarco => BytesPorMarcoMedido > 0 ? BytesPorMarcoMedido : BytesPorMarcoPorDefecto;

    /// <summary>Estimación del espacio de pila ocupado en el pico: profundidad máxima × tamaño de marco.</summary>
    public long EstimacionPilaBytes => (long)ProfundidadMaximaAlcanzada * BytesPorMarco;

    /// <summary>Indica si se encontró solución (solo aplica al solucionador).</summary>
    public bool Exito { get; set; }

    /// <summary>Reinicia contadores y arranca reloj + contador de asignaciones.</summary>
    public void Iniciar()
    {
        ProfundidadActual = 0;
        ProfundidadMaximaAlcanzada = 0;
        TotalLlamadasRecursivas = 0;
        TotalRetrocesos = 0;
        LongitudRutaSolucion = 0;
        MemoriaAsignadaBytes = 0;
        Exito = false;
        _bytesExcluidos = 0;
        _sondaNivel1 = 0;
        _sondaNivel2 = 0;
        _reloj.Reset();
        _bytesInicio = GC.GetAllocatedBytesForCurrentThread();
        _reloj.Start();
    }

    /// <summary>Detiene la medición y consolida la memoria asignada.</summary>
    public void Detener()
    {
        _reloj.Stop();
        MemoriaAsignadaBytes = GC.GetAllocatedBytesForCurrentThread() - _bytesInicio - _bytesExcluidos;
    }

    /// <summary>Excluye de la medición lo que ocurra hasta <see cref="ReanudarMedicion"/> (p. ej. renderizado).</summary>
    public void PausarMedicion()
    {
        _reloj.Stop();
        _bytesInicioPausa = GC.GetAllocatedBytesForCurrentThread();
    }

    /// <summary>Reanuda la medición tras una pausa.</summary>
    public void ReanudarMedicion()
    {
        _bytesExcluidos += GC.GetAllocatedBytesForCurrentThread() - _bytesInicioPausa;
        _reloj.Start();
    }

    /// <summary>Registra la entrada a un nuevo marco (push).</summary>
    /// <param name="direccionSonda">Dirección de una variable local del marco recién creado.</param>
    public void Entrar(nint direccionSonda)
    {
        int profundidad = ++ProfundidadActual;
        TotalLlamadasRecursivas++;
        if (profundidad > ProfundidadMaximaAlcanzada)
        {
            ProfundidadMaximaAlcanzada = profundidad;
        }

        if (profundidad <= 2)
        {
            if (profundidad == 1)
            {
                _sondaNivel1 = direccionSonda;
            }
            else if (_sondaNivel2 == 0)
            {
                _sondaNivel2 = direccionSonda;
            }
        }
    }

    /// <summary>Registra la salida de un marco (pop).</summary>
    public void Salir() => ProfundidadActual--;

    /// <summary>Registra un retroceso (backtrack).</summary>
    public void RegistrarRetroceso() => TotalRetrocesos++;
}
