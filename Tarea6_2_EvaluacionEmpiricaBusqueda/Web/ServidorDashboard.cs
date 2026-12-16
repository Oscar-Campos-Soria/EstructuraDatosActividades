using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;
using Tarea6_2_EvaluacionEmpiricaBusqueda.Experimento;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Web;

/// <summary>Cuerpo de <c>POST /api/buscar</c>.</summary>
/// <param name="N">Tamaño del conjunto.</param>
/// <param name="Tipo">"exitosa", "fallida" o "manual".</param>
/// <param name="Clave">Clave (solo si Tipo = "manual").</param>
public sealed record SolicitudBusqueda(int N, string? Tipo, int? Clave);

/// <summary>Cuerpo de <c>POST /api/ejecutar</c>.</summary>
/// <param name="Tamanos">Tamaños N.</param>
/// <param name="K">Consultas por lote.</param>
/// <param name="FactorCarga">Incluir el experimento de α.</param>
public sealed record SolicitudExperimento(int[]? Tamanos, int? K, bool? FactorCarga);

/// <summary>
/// Servidor HTTP ligero (<see cref="HttpListener"/>) que sirve el dashboard y una API JSON:
/// <code>
/// GET  /                         dashboard (HTML incrustado)
/// GET  /api/algoritmos           fichas teóricas
/// POST /api/buscar               búsqueda interactiva: resultado y pasos de los 6 métodos
/// GET  /api/demo-hash?claves=…&amp;buscar=…&amp;eliminar=…   estado de 3 tablas con m = 11
/// POST /api/ejecutar             experimento en segundo plano · GET /api/estado · POST /api/cancelar
/// GET  /api/resultados.csv|json  descarga
/// </code>
/// </summary>
public sealed class ServidorDashboard : IDisposable
{
    private const int MaxPasos = 60;
    private readonly HttpListener _listener = new();
    private readonly object _candado = new();
    private readonly Dictionary<int, (ConjuntoPrueba Conjunto, Dictionary<string, IBuscador> Buscadores)> _cache = [];
    private readonly List<ResultadoExperimento> _resultados = [];
    private readonly Random _azar = new(7);
    private CancellationTokenSource? _cancelacion;
    private Task? _tarea;
    private AvanceExperimento _avance;
    private string? _error;
    private EntornoEjecucion? _entorno;

    /// <summary>Crea el servidor en <c>http://localhost:<paramref name="puerto"/>/</c>.</summary>
    public ServidorDashboard(int puerto)
    {
        Url = $"http://localhost:{puerto}/";
        _listener.Prefixes.Add(Url);
        InformeExperimento? previo = Exportador.Cargar();
        if (previo is not null)
        {
            _resultados.AddRange(previo.Resultados);
            _entorno = previo.Entorno;
        }
    }

    /// <summary>URL base.</summary>
    public string Url { get; }

    /// <summary>Comienza a atender en segundo plano.</summary>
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
                // Sin escritorio: el usuario abre la URL manualmente.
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
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                return;
            }

            try
            {
                await Responder(ctx).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or HttpListenerException or JsonException or InvalidOperationException or ArgumentException or FormatException)
            {
                await Enviar(ctx, 400, "application/json", JsonSerializer.Serialize(new { error = ex.Message })).ConfigureAwait(false);
            }
        }
    }

    private async Task Responder(HttpListenerContext ctx)
    {
        string ruta = ctx.Request.Url?.AbsolutePath ?? "/";
        switch ((ctx.Request.HttpMethod, ruta))
        {
            case ("GET", "/"):
            case ("GET", "/index.html"):
                await Enviar(ctx, 200, "text/html; charset=utf-8", LeerRecurso("index.html")).ConfigureAwait(false);
                break;
            case ("GET", "/api/algoritmos"):
                await Json(ctx, Catalogo.Fichas).ConfigureAwait(false);
                break;
            case ("POST", "/api/buscar"):
                await Json(ctx, Buscar(await Leer<SolicitudBusqueda>(ctx).ConfigureAwait(false))).ConfigureAwait(false);
                break;
            case ("GET", "/api/demo-hash"):
                await Json(ctx, DemoHash(ctx.Request.QueryString["claves"], ctx.Request.QueryString["buscar"], ctx.Request.QueryString["eliminar"])).ConfigureAwait(false);
                break;
            case ("POST", "/api/ejecutar"):
                await IniciarExperimento(ctx).ConfigureAwait(false);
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
                        entorno = _entorno,
                        resultados = _resultados.ToArray(),
                    };
                }

                await Json(ctx, estado).ConfigureAwait(false);
                break;
            case ("POST", "/api/cancelar"):
                _cancelacion?.Cancel();
                await Json(ctx, new { ok = true }).ConfigureAwait(false);
                break;
            case ("GET", "/api/resultados.csv"):
                ctx.Response.AddHeader("Content-Disposition", "attachment; filename=resultados_busqueda.csv");
                await Enviar(ctx, 200, "text/csv; charset=utf-8", Exportador.ACsv(Copia())).ConfigureAwait(false);
                break;
            case ("GET", "/api/resultados.json"):
                ctx.Response.AddHeader("Content-Disposition", "attachment; filename=resultados_busqueda.json");
                await Enviar(ctx, 200, "application/json; charset=utf-8",
                             Exportador.AJson(new InformeExperimento(_entorno ?? new ExperimentoBusqueda(new ConfiguracionExperimento()).Entorno(), Copia()))).ConfigureAwait(false);
                break;
            default:
                await Enviar(ctx, 404, "text/plain; charset=utf-8", "No encontrado").ConfigureAwait(false);
                break;
        }
    }

    /// <summary>Ejecuta la consulta con los 6 métodos y devuelve contadores, tiempo y pasos.</summary>
    private object Buscar(SolicitudBusqueda? s)
    {
        int n = s?.N is > 0 and <= 200_000 ? s.N : 1_000;
        (ConjuntoPrueba c, Dictionary<string, IBuscador> buscadores) = Estructuras(n);
        int clave;
        lock (_candado)
        {
            clave = s?.Tipo switch
            {
                "manual" => s.Clave ?? 0,
                "fallida" => c.Fallidas[_azar.Next(c.Fallidas.Length)],
                _ => c.Exitosas[_azar.Next(c.Exitosas.Length)],
            };
        }

        var salida = new List<object>();
        foreach (FichaBusqueda f in Catalogo.Fichas)
        {
            IBuscador b = buscadores[f.Id];
            _ = b.Buscar(clave);                         // calentamiento: la 1.ª llamada incluye caché fría
            ResultadoBusqueda r = b.Buscar(clave);
            List<PasoBusqueda> pasos = b.Pasos(clave);
            salida.Add(new
            {
                f.Id, f.Nombre, r.Encontrado, Indice = r.IndiceOCuba, r.Comparaciones, r.Iteraciones, r.ComparacionesLimite,
                Ns = Math.Round(r.Nanosegundos, 1),
                Pasos = pasos.Take(MaxPasos),
                PasosOmitidos = f.Familia == "Secuencial" && pasos.Count >= MaxPasos ? r.Iteraciones - MaxPasos : 0,
            });
        }

        return new { n, clave, existe = buscadores["binaria"].Buscar(clave).Encontrado, muestra = n <= 32 ? c.Datos : null, resultados = salida };
    }

    private (ConjuntoPrueba, Dictionary<string, IBuscador>) Estructuras(int n)
    {
        lock (_candado)
        {
            if (!_cache.TryGetValue(n, out var e))
            {
                ConjuntoPrueba c = GeneradorClaves.Generar(n, 1_000, 2026);
                var b = Catalogo.Fichas.ToDictionary(f => f.Id, f => Catalogo.Construir(f.Id, c.Datos, 0, out _));
                e = (c, b);
                _cache[n] = e;
            }

            return e;
        }
    }

    /// <summary>Tres tablas pequeñas (m = 11) con las claves dadas, para la visualización de colisiones.</summary>
    private static object DemoHash(string? claves, string? buscar, string? eliminar)
    {
        int[] ks = string.IsNullOrWhiteSpace(claves)
            ? [5, 16, 27, 38, 3, 14, 9, 21, 60]
            : [.. claves.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => int.Parse(x.Trim(), CultureInfo.InvariantCulture)).Distinct().Take(10)];
        var tablas = new ITablaHash<int, int>[]
        {
            new TablaHashEncadenamiento<int, int>(11, double.PositiveInfinity),
            new TablaHashDireccionamientoAbierto<int, int>(11, 0.95, EstrategiaSondeo.Lineal),
            new TablaHashDireccionamientoAbierto<int, int>(11, 0.95, EstrategiaSondeo.DobleDispersion),
        };
        var inserciones = new List<object>();
        foreach (int k in ks)
        {
            inserciones.Add(new { clave = k, h1 = (int)(FuncionesHash.CodigoClave(k) % 11u), colisiones = tablas.Select(t => t.Insertar(k, k).Colisiones).ToArray() });
        }

        if (int.TryParse(eliminar, NumberStyles.Integer, CultureInfo.InvariantCulture, out int del))
        {
            foreach (ITablaHash<int, int> t in tablas)
            {
                t.Eliminar(del);
            }
        }

        bool hayBusqueda = int.TryParse(buscar, NumberStyles.Integer, CultureInfo.InvariantCulture, out int q);
        return new
        {
            claves = ks,
            inserciones,
            tablas = tablas.Select(t => new
            {
                nombre = t.Nombre,
                colisiones = t.ColisionesTotales,
                alfa = Math.Round(t.FactorCarga, 3),
                celdas = t.Instantanea(),
                busqueda = hayBusqueda ? new { resultado = t.Buscar(q, out _), pasos = t.Pasos(q) } : null,
            }),
        };
    }

    private async Task IniciarExperimento(HttpListenerContext ctx)
    {
        SolicitudExperimento? s = await Leer<SolicitudExperimento>(ctx).ConfigureAwait(false);
        bool ocupado;
        lock (_candado)
        {
            ocupado = _tarea is { IsCompleted: false };
        }

        if (ocupado)
        {
            await Json(ctx, new { ok = false, mensaje = "Ya hay un experimento en ejecución." }, 409).ConfigureAwait(false);
            return;
        }

        int[] tamanos = s?.Tamanos is { Length: > 0 } t ? [.. t.Where(x => x is > 0 and <= 200_000)] : [1_000, 10_000];
        var config = new ConfiguracionExperimento
        {
            Tamanos = tamanos,
            K = Math.Clamp(s?.K ?? 1_000, 10, 10_000),
            IncluirFactorCarga = s?.FactorCarga ?? true,
            NAlfa = Math.Min(50_000, Math.Max(10_000, tamanos.Max())),
        };
        var exp = new ExperimentoBusqueda(config);
        lock (_candado)
        {
            _entorno = exp.Entorno();
            _resultados.Clear();
            _error = null;
            _avance = new AvanceExperimento(0, exp.ContarMediciones(), "Iniciando…");
            _cancelacion = new CancellationTokenSource();
            CancellationToken token = _cancelacion.Token;
            _tarea = Task.Run(() =>
            {
                try
                {
                    exp.Ejecutar(new UI.ProgresoSincrono<AvanceExperimento>(a => { lock (_candado) { _avance = a; } }),
                                 r => { lock (_candado) { _resultados.Add(r); } }, token);
                    Exportador.Guardar(new InformeExperimento(_entorno, Copia()));
                }
                catch (OperationCanceledException)
                {
                    lock (_candado)
                    {
                        _error = "Cancelado por el usuario.";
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

    private List<ResultadoExperimento> Copia()
    {
        lock (_candado)
        {
            return [.. _resultados];
        }
    }

    private static async Task<T?> Leer<T>(HttpListenerContext ctx)
    {
        using var lector = new StreamReader(ctx.Request.InputStream, Encoding.UTF8);
        string cuerpo = await lector.ReadToEndAsync().ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(cuerpo) ? default : JsonSerializer.Deserialize<T>(cuerpo, Exportador.OpcionesJson);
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
            // Cancelación registrada en _error.
        }

        _listener.Close();
        _cancelacion?.Dispose();
    }
}
