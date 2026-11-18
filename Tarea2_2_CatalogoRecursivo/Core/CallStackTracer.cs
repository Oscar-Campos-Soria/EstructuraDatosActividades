namespace Tarea2_2_CatalogoRecursivo.Core;

/// <summary>
/// Fase de la recursión registrada por <see cref="CallStackTracer"/>.
/// </summary>
public enum FaseTraza
{
    /// <summary>Entrada a la función: se apila un nuevo marco (stack frame).</summary>
    Push,

    /// <summary>Se alcanzó la condición de salida (CASO BASE).</summary>
    CasoBase,

    /// <summary>Acción relevante dentro de un marco (por ejemplo, mover un disco).</summary>
    Accion,

    /// <summary>Retorno de la función: se desapila el marco con su valor devuelto.</summary>
    Pop
}

/// <summary>
/// Un renglón de la prueba de escritorio.
/// </summary>
/// <param name="Paso">Número consecutivo del evento (1, 2, 3…).</param>
/// <param name="Fase">Fase de la recursión.</param>
/// <param name="Profundidad">Nivel en el Call Stack (1 = primera llamada).</param>
/// <param name="Llamada">Firma de la llamada con sus parámetros actuales.</param>
/// <param name="Detalle">Información adicional (valor retornado, condición cumplida…).</param>
public sealed record EventoTraza(int Paso, FaseTraza Fase, int Profundidad, string Llamada, string Detalle);

/// <summary>
/// Trazador del Call Stack. Los algoritmos recursivos lo notifican en cada fase
/// (PUSH → BASE CASE → POP) para generar automáticamente la prueba de escritorio
/// y, al mismo tiempo, contar llamadas y medir la profundidad máxima.
/// </summary>
/// <remarks>
/// Los algoritmos reciben el trazador como parámetro opcional (<c>CallStackTracer?</c>)
/// y lo invocan con el operador <c>?.</c>; cuando es <c>null</c> los argumentos ni siquiera
/// se evalúan, por lo que las mediciones de tiempo no sufren sobrecosto.
/// </remarks>
public sealed class CallStackTracer
{
    private readonly Stack<string> _pila = new();
    private readonly List<EventoTraza> _eventos = [];
    private readonly bool _registrarEventos;
    private readonly int _maximoEventos;
    private int _profundidad;

    /// <summary>
    /// Crea un trazador.
    /// </summary>
    /// <param name="registrarEventos">
    /// <c>true</c> para guardar cada evento (prueba de escritorio);
    /// <c>false</c> para sólo contar llamadas y profundidad (modo métrica).
    /// </param>
    /// <param name="maximoEventos">Límite de eventos guardados para no agotar memoria.</param>
    public CallStackTracer(bool registrarEventos = true, int maximoEventos = 2_000)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maximoEventos, 1);
        _registrarEventos = registrarEventos;
        _maximoEventos = maximoEventos;
    }

    /// <summary>Eventos registrados en orden cronológico.</summary>
    public IReadOnlyList<EventoTraza> Eventos => _eventos;

    /// <summary>Total de llamadas (PUSH) realizadas.</summary>
    public long TotalLlamadas { get; private set; }

    /// <summary>Profundidad máxima alcanzada por el Call Stack.</summary>
    public int ProfundidadMaxima { get; private set; }

    /// <summary>Profundidad actual del Call Stack.</summary>
    public int ProfundidadActual => _profundidad;

    /// <summary>Indica si se alcanzó el límite de eventos y la traza quedó incompleta.</summary>
    public bool Truncado { get; private set; }

    /// <summary>Registra la entrada a una función recursiva (PUSH).</summary>
    /// <param name="llamada">Firma con los parámetros actuales, p. ej. <c>Factorial(3)</c>.</param>
    public void Push(string llamada)
    {
        TotalLlamadas++;
        _profundidad++;
        if (_profundidad > ProfundidadMaxima)
            ProfundidadMaxima = _profundidad;

        if (!_registrarEventos)
            return;

        _pila.Push(llamada);
        Registrar(FaseTraza.Push, llamada, "apila marco");
    }

    /// <summary>Registra que la llamada actual alcanzó su CASO BASE.</summary>
    public void CasoBase(string detalle)
    {
        if (_registrarEventos)
            Registrar(FaseTraza.CasoBase, LlamadaActual, detalle);
    }

    /// <summary>Registra una acción relevante dentro de la llamada actual.</summary>
    public void Accion(string detalle)
    {
        if (_registrarEventos)
            Registrar(FaseTraza.Accion, LlamadaActual, detalle);
    }

    /// <summary>Registra el retorno de la llamada actual (POP) con su valor.</summary>
    public void Pop<T>(T valor)
    {
        if (_profundidad == 0)
            throw new InvalidOperationException("POP sin un PUSH previo.");

        if (_registrarEventos)
        {
            Registrar(FaseTraza.Pop, LlamadaActual, $"retorna {valor}");
            _pila.Pop();
        }

        _profundidad--;
    }

    private string LlamadaActual => _pila.Count > 0 ? _pila.Peek() : string.Empty;

    private void Registrar(FaseTraza fase, string llamada, string detalle)
    {
        if (_eventos.Count >= _maximoEventos)
        {
            Truncado = true;
            return;
        }

        _eventos.Add(new EventoTraza(_eventos.Count + 1, fase, _profundidad, llamada, detalle));
    }
}
