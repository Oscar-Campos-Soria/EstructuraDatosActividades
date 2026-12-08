using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

namespace Tarea5_2_BancoPruebasOrdenamiento.Web;

/// <summary>Cuerpo de <c>POST /api/ejecutar</c>.</summary>
/// <param name="Tamanos">Tamaños para algoritmos internos.</param>
/// <param name="TamanosExternos">Tamaños para algoritmos externos (si es null, los mismos).</param>
/// <param name="Condiciones">Condiciones iniciales.</param>
/// <param name="Algoritmos">Identificadores de algoritmos.</param>
public sealed record SolicitudEjecucion(int[]? Tamanos, int[]? TamanosExternos, string[]? Condiciones, string[]? Algoritmos);

/// <summary>
/// Servidor HTTP ligero (<see cref="HttpListener"/>, sin dependencias externas) que sirve el dashboard
/// y una API JSON:
/// <code>
/// GET  /                        dashboard (HTML incrustado en el ensamblado)
/// GET  /api/algoritmos          fichas técnicas
/// GET  /api/entorno             equipo, runtime y semilla
/// POST /api/ejecutar            inicia el banco en segundo plano {tamanos, condiciones, algoritmos}
/// GET  /api/estado              progreso + resultados parciales (el dashboard lo consulta cada 400 ms)
/// POST /api/cancelar            detiene el banco tras la ejecución en curso
/// GET  /api/resultados.csv|json descarga de los últimos resultados
/// </code>
/// Solo escucha en <c>localhost</c>.
/// </summary>
public sealed class ServidorDashboard : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly object _candado = new();
    private readonly List<ResultadoEjecucion> _resultados = [];
    private CancellationTokenSource? _cancelacion;
    private Task? _tarea;
    private AvanceBanco _avance;
    private string? _error;
    private EntornoEjecucion? _entorno;

    /// <summary>Crea el servidor en <c>http://localhost:<paramref name="puerto"/>/</c>.</summary>
    public ServidorDashboard(int puerto)
    {
        Url = $"http://localhost:{puerto}/";
        _listener.Prefixes.Add(Url);
        InformeBanco? previo = Exportador.Cargar();
        if (previo is not null)
        {
            _resultados.AddRange(previo.Resultados);
            _entorno = previo.Entorno;
        }
    }

    /// <summary>URL base.</summary>
    public string Url { get; }

    /// <summary>Comienza a atender peticiones en segundo plano.</summary>
    public void Iniciar(bool abrirNavegador)
    {
        _listener.Start();
        _ = Task.Run(Atender);
        if (abrirNavegador)
        {
            try
            {
                Process.Start(new ProcessStartInfo("xdg-open", Url) { UseShellExecute = false, RedirectStandardError = true, RedirectStandardOutput = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Sin xdg-open (p. ej. servidor sin escritorio): el usuario abre la URL manualmente.
            }
        }
    }

    private async Task Atender()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext ctx;
            try
            {
                ctx = await _listener.GetContextAsync().ConfigureAwait(false);
            }
            catch (HttpListenerException)
            {
                return;   // detenido
            }
            catch (ObjectDisposedException)
            {
                return;
            }

            try
            {
                await Responder(ctx).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or HttpListenerException or JsonException or InvalidOperationException)
            {
                await Enviar(ctx, 500, "application/json", JsonSerializer.Serialize(new { error = ex.Message })).ConfigureAwait(false);
            }
        }
    }

    private async Task Responder(HttpListenerContext ctx)
    {
        string ruta = ctx.Request.Url?.AbsolutePath ?? "/";
        string metodo = ctx.Request.HttpMethod;
        switch ((metodo, ruta))
        {
            case ("GET", "/"):
            case ("GET", "/index.html"):
                await Enviar(ctx, 200, "text/html; charset=utf-8", LeerRecurso("index.html")).ConfigureAwait(false);
                break;

            case ("GET", "/api/algoritmos"):
                await Json(ctx, Catalogo.Todos.Select(e => new
                {
                    e.Id,
                    e.Ficha.Nombre,
                    Tipo = e.Ficha.Tipo.ToString(),
                    e.Ficha.Estrategia,
                    e.Ficha.Mejor,
                    e.Ficha.Promedio,
                    e.Ficha.Peor,
                    e.Ficha.Espacio,
                    e.Ficha.Estable,
                })).ConfigureAwait(false);
                break;

            case ("GET", "/api/entorno"):
                await Json(ctx, _entorno ?? new BancoPruebas(new ConfiguracionBanco()).Entorno()).ConfigureAwait(false);
                break;

            case ("GET", "/api/estado"):
                object estado;
                lock (_candado)
                {
                    estado = new
                    {
                        ejecutando = _tarea is { IsCompleted: false },
                        hechas = _avance.Hechas,
                        total = _avance.Total,
                        descripcion = _avance.Descripcion,
                        error = _error,
                        resultados = _resultados.ToArray(),
                    };
                }

                await Json(ctx, estado).ConfigureAwait(false);
                break;

            case ("POST", "/api/ejecutar"):
                await IniciarBanco(ctx).ConfigureAwait(false);
                break;

            case ("POST", "/api/cancelar"):
                _cancelacion?.Cancel();
                await Json(ctx, new { ok = true }).ConfigureAwait(false);
                break;

            case ("GET", "/api/resultados.csv"):
                ctx.Response.AddHeader("Content-Disposition", "attachment; filename=resultados_benchmark.csv");
                await Enviar(ctx, 200, "text/csv; charset=utf-8", Exportador.ACsv(Copia())).ConfigureAwait(false);
                break;

            case ("GET", "/api/resultados.json"):
                ctx.Response.AddHeader("Content-Disposition", "attachment; filename=resultados_benchmark.json");
                await Enviar(ctx, 200, "application/json; charset=utf-8",
                             Exportador.AJson(new InformeBanco(_entorno ?? new BancoPruebas(new ConfiguracionBanco()).Entorno(), Copia()))).ConfigureAwait(false);
                break;

            default:
                await Enviar(ctx, 404, "text/plain; charset=utf-8", "No encontrado").ConfigureAwait(false);
                break;
        }
    }

    private async Task IniciarBanco(HttpListenerContext ctx)
    {
        using var lector = new StreamReader(ctx.Request.InputStream, Encoding.UTF8);
        SolicitudEjecucion? s = JsonSerializer.Deserialize<SolicitudEjecucion>(await lector.ReadToEndAsync().ConfigureAwait(false), Exportador.OpcionesJson);
        bool ocupado;
        lock (_candado)
        {
            ocupado = _tarea is { IsCompleted: false };
        }

        if (ocupado)
        {
            await Json(ctx, new { ok = false, mensaje = "Ya hay un banco en ejecución." }, 409).ConfigureAwait(false);
            return;
        }

        lock (_candado)
        {

            int[] tamanos = s?.Tamanos is { Length: > 0 } t ? [.. t.Where(n => n is > 0 and <= 2_000_000)] : [10_000];
            var config = new ConfiguracionBanco
            {
                TamanosInternos = tamanos,
                TamanosExternos = s?.TamanosExternos is { Length: > 0 } te ? [.. te.Where(n => n is > 0 and <= 5_000_000)] : tamanos,
                Condiciones = s?.Condiciones is { Length: > 0 } cs ? [.. cs.Select(Enum.Parse<Condicion>)] : [Condicion.Aleatorio],
                Algoritmos = s?.Algoritmos is { Length: > 0 } al ? [.. al.Where(id => Catalogo.Todos.Any(e => e.Id == id))] : [],
            };

            var banco = new BancoPruebas(config);
            _entorno = banco.Entorno();
            _resultados.Clear();
            _error = null;
            _avance = new AvanceBanco(0, banco.ContarEjecuciones(), "Iniciando…");
            _cancelacion = new CancellationTokenSource();
            CancellationToken token = _cancelacion.Token;
            _tarea = Task.Run(() =>
            {
                try
                {
                    banco.Ejecutar(
                        new UI.ProgresoSincrono<AvanceBanco>(a => { lock (_candado) { _avance = a; } }),
                        r => { lock (_candado) { _resultados.Add(r); } },
                        token);
                    Exportador.Guardar(new InformeBanco(_entorno, Copia()));
                }
                catch (OperationCanceledException)
                {
                    lock (_candado)
                    {
                        _error = "Cancelado por el usuario.";
                        _avance = _avance with { Descripcion = "Cancelado" };
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
                {
                    lock (_candado)
                    {
                        _error = ex.Message;
                    }
                }
            }, token);
        }

        await Json(ctx, new { ok = true }).ConfigureAwait(false);
    }

    private List<ResultadoEjecucion> Copia()
    {
        lock (_candado)
        {
            return [.. _resultados];
        }
    }

    private static string LeerRecurso(string nombre)
    {
        using Stream? s = Assembly.GetExecutingAssembly().GetManifestResourceStream("wwwroot/" + nombre);
        if (s is null)
        {
            return "<h1>Recurso no encontrado</h1>";
        }

        using var r = new StreamReader(s, Encoding.UTF8);
        return r.ReadToEnd();
    }

    private static Task Json(HttpListenerContext ctx, object valor, int codigo = 200) =>
        Enviar(ctx, codigo, "application/json; charset=utf-8", JsonSerializer.Serialize(valor, Exportador.OpcionesJson));

    private static async Task Enviar(HttpListenerContext ctx, int codigo, string tipo, string cuerpo)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(cuerpo);
        ctx.Response.StatusCode = codigo;
        ctx.Response.ContentType = tipo;
        ctx.Response.ContentLength64 = bytes.Length;
        ctx.Response.AddHeader("Cache-Control", "no-store");
        try
        {
            await ctx.Response.OutputStream.WriteAsync(bytes).ConfigureAwait(false);
        }
        finally
        {
            ctx.Response.Close();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _cancelacion?.Cancel();
        try
        {
            _tarea?.Wait(TimeSpan.FromSeconds(30));
        }
        catch (AggregateException)
        {
            // La cancelación ya se registró en _error.
        }

        _listener.Close();
        _cancelacion?.Dispose();
    }
}
