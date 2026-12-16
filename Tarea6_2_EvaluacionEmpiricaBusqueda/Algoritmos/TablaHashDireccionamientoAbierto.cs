using System.Globalization;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>Estado de una celda en direccionamiento abierto.</summary>
public enum EstadoCelda : byte
{
    /// <summary>Nunca se ha usado: una búsqueda que llega aquí termina (la clave no existe).</summary>
    Vacia,

    /// <summary>Contiene una clave.</summary>
    Ocupada,

    /// <summary>
    /// Lápida (<i>tombstone</i>): contuvo una clave que se eliminó. Una búsqueda debe <b>continuar</b> al verla,
    /// porque marcarla como Vacía rompería la secuencia de sondeo de claves insertadas después. Una
    /// inserción sí puede reutilizarla.
    /// </summary>
    Borrada,
}

/// <summary>Secuencia de sondeo del direccionamiento abierto.</summary>
public enum EstrategiaSondeo
{
    /// <summary>h(k, i) = (h₁(k) + i) mod m. Simple y amigable con la caché, pero sufre agrupamiento primario.</summary>
    Lineal,

    /// <summary>h(k, i) = (h₁(k) + i·h₂(k)) mod m, con h₂(k) = 1 + (k mod (m − 1)). Evita el agrupamiento.</summary>
    DobleDispersion,
}

/// <summary>
/// Tabla hash con <b>direccionamiento abierto</b>, implementada desde cero: todas las claves viven en el propio
/// arreglo de m celdas (α ≤ 1 siempre). Ante una colisión se sondea la siguiente celda de la secuencia
/// h(k, 0), h(k, 1), … hasta encontrar la clave o una celda <see cref="EstadoCelda.Vacia"/>.
/// <list type="bullet">
/// <item><b>Doble dispersión</b> (por defecto). Con m primo, el paso h₂(k) ∈ [1, m−1] es coprimo con m y la
/// secuencia recorre las m celdas. Sondas esperadas (hashing uniforme): exitosa (1/α)·ln(1/(1−α)),
/// fallida 1/(1−α).</item>
/// <item><b>Sondeo lineal</b>. Exitosa ½(1 + 1/(1−α)); fallida ½(1 + 1/(1−α)²). Los bloques contiguos de
/// celdas ocupadas (agrupamiento primario) hacen que crezca mucho más rápido cuando α → 1.</item>
/// </list>
/// Las eliminaciones dejan <b>lápidas</b>, que cuentan para el factor de carga del redimensionamiento y se
/// limpian al reconstruir la tabla.
/// </summary>
/// <typeparam name="TClave">Tipo de la clave.</typeparam>
/// <typeparam name="TValor">Tipo del valor.</typeparam>
public sealed class TablaHashDireccionamientoAbierto<TClave, TValor> : ITablaHash<TClave, TValor> where TClave : notnull
{
    private readonly IEqualityComparer<TClave> _igualdad;
    private EstadoCelda[] _estados;
    private TClave[] _claves;
    private TValor[] _valores;
    private uint[] _codigos;

    /// <summary>Crea la tabla.</summary>
    /// <param name="capacidadInicial">Celdas iniciales (se usa el siguiente primo ≥ 3).</param>
    /// <param name="factorCargaMaximo">α máximo (ocupadas + borradas) / m antes de redimensionar; debe ser &lt; 1.</param>
    /// <param name="sondeo">Estrategia de sondeo.</param>
    /// <param name="metodo">Método de dispersión de h₁.</param>
    /// <param name="igualdad">Comparador de igualdad de claves.</param>
    public TablaHashDireccionamientoAbierto(int capacidadInicial = 11, double factorCargaMaximo = 0.7,
                                            EstrategiaSondeo sondeo = EstrategiaSondeo.DobleDispersion,
                                            MetodoDispersion metodo = MetodoDispersion.Division, IEqualityComparer<TClave>? igualdad = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacidadInicial, 1);
        if (factorCargaMaximo is <= 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(factorCargaMaximo), "En direccionamiento abierto α máximo debe estar en (0, 1).");
        }

        int m = FuncionesHash.SiguientePrimo(Math.Max(3, capacidadInicial));
        _estados = new EstadoCelda[m];
        _claves = new TClave[m];
        _valores = new TValor[m];
        _codigos = new uint[m];
        FactorCargaMaximo = factorCargaMaximo;
        Sondeo = sondeo;
        Metodo = metodo;
        _igualdad = igualdad ?? EqualityComparer<TClave>.Default;
    }

    /// <inheritdoc />
    public string Nombre => Sondeo == EstrategiaSondeo.Lineal ? "Direccionamiento abierto · sondeo lineal" : "Direccionamiento abierto · doble dispersión";

    /// <summary>α máximo permitido.</summary>
    public double FactorCargaMaximo { get; }

    /// <summary>Estrategia de sondeo.</summary>
    public EstrategiaSondeo Sondeo { get; }

    /// <summary>Método de dispersión de h₁.</summary>
    public MetodoDispersion Metodo { get; }

    /// <inheritdoc />
    public int Count { get; private set; }

    /// <summary>Celdas con lápida.</summary>
    public int Borradas { get; private set; }

    /// <inheritdoc />
    public int Capacidad => _estados.Length;

    /// <inheritdoc />
    public double FactorCarga => (double)Count / _estados.Length;

    /// <inheritdoc />
    public long ColisionesTotales { get; private set; }

    /// <inheritdoc />
    public int Redimensionamientos { get; private set; }

    /// <summary>Paso de sondeo para el código dado: 1 (lineal) o h₂(k) = 1 + (k mod (m − 1)) (doble dispersión).</summary>
    public int Paso(uint codigo) => Sondeo == EstrategiaSondeo.Lineal ? 1 : 1 + (int)(codigo % (uint)(_estados.Length - 1));

    /// <inheritdoc />
    public ResultadoInsercion Insertar(TClave clave, TValor valor)
    {
        bool redimensiono = false;
        if (Count + Borradas + 1.0 > FactorCargaMaximo * _estados.Length)
        {
            // Si muchas celdas son lápidas basta con reconstruir del mismo tamaño; si no, se duplica.
            int nueva = Count + 1.0 > FactorCargaMaximo * _estados.Length / 2
                ? FuncionesHash.SiguientePrimo((_estados.Length * 2) + 1)
                : _estados.Length;
            Redimensionar(nueva);
            redimensiono = true;
        }

        uint codigo = FuncionesHash.CodigoClave(clave);
        int m = _estados.Length;
        int i = FuncionesHash.Aplicar(Metodo, codigo, m);
        int paso = Paso(codigo);
        int primeraLapida = -1, colisiones = 0, sondas = 0;

        for (int intento = 0; intento < m; intento++)
        {
            sondas++;
            EstadoCelda e = _estados[i];
            if (e == EstadoCelda.Vacia)
            {
                break;
            }

            if (e == EstadoCelda.Ocupada)
            {
                if (_codigos[i] == codigo && _igualdad.Equals(_claves[i], clave))
                {
                    _valores[i] = valor;                  // ya existía: actualizar
                    return new ResultadoInsercion(false, 0, sondas, redimensiono);
                }

                colisiones++;
            }
            else if (primeraLapida < 0)
            {
                primeraLapida = i;                         // se puede reutilizar, pero hay que seguir buscando duplicados
            }

            i = (i + paso) % m;
        }

        int destino = primeraLapida >= 0 ? primeraLapida : i;
        if (_estados[destino] == EstadoCelda.Borrada)
        {
            Borradas--;
        }
        else if (_estados[destino] != EstadoCelda.Vacia)
        {
            throw new InvalidOperationException("La tabla está llena: no se encontró celda libre.");
        }

        _estados[destino] = EstadoCelda.Ocupada;
        _claves[destino] = clave;
        _valores[destino] = valor;
        _codigos[destino] = codigo;
        Count++;
        ColisionesTotales += colisiones;
        return new ResultadoInsercion(true, colisiones, sondas, redimensiono);
    }

    /// <inheritdoc />
    public ResultadoBusqueda Buscar(TClave clave, out TValor? valor)
    {
        long t0 = Instrumentacion.Inicio();
        uint codigo = FuncionesHash.CodigoClave(clave);
        int m = _estados.Length;
        int i = FuncionesHash.Aplicar(Metodo, codigo, m);
        int paso = Paso(codigo);
        long sondas = 0, comparaciones = 0;
        for (int intento = 0; intento < m; intento++)
        {
            sondas++;
            EstadoCelda e = _estados[i];
            if (e == EstadoCelda.Vacia)
            {
                break;                                     // celda nunca usada ⇒ la clave no existe
            }

            if (e == EstadoCelda.Ocupada)
            {
                comparaciones++;
                if (_igualdad.Equals(_claves[i], clave))
                {
                    valor = _valores[i];
                    return new ResultadoBusqueda(true, i, comparaciones, sondas, sondas, Instrumentacion.Desde(t0));
                }
            }

            i = (i + paso) % m;                            // ocupada por otra clave o lápida: siguiente sonda
        }

        valor = default;
        return new ResultadoBusqueda(false, -1, comparaciones, sondas, sondas, Instrumentacion.Desde(t0));
    }

    /// <inheritdoc />
    public bool Eliminar(TClave clave)
    {
        int idx = Buscar(clave, out _).IndiceOCuba;
        if (idx < 0)
        {
            return false;
        }

        _estados[idx] = EstadoCelda.Borrada;               // lápida, no Vacía
        _claves[idx] = default!;
        _valores[idx] = default!;
        Count--;
        Borradas++;
        return true;
    }

    /// <inheritdoc />
    public List<PasoBusqueda> Pasos(TClave clave)
    {
        uint codigo = FuncionesHash.CodigoClave(clave);
        int m = _estados.Length;
        int i = FuncionesHash.Aplicar(Metodo, codigo, m);
        int paso = Paso(codigo);
        var pasos = new List<PasoBusqueda>();
        int anterior = i;
        for (int intento = 0; intento < m; intento++)
        {
            EstadoCelda e = _estados[i];
            string formula = intento == 0
                ? $"h₁ = {codigo} mod {m} = {i}" + (Sondeo == EstrategiaSondeo.DobleDispersion ? $", h₂ = 1 + {codigo} mod {m - 1} = {paso}" : string.Empty)
                : $"sonda {intento}: ({anterior} + {paso}) mod {m} = {i}";
            anterior = i;
            if (e == EstadoCelda.Vacia)
            {
                pasos.Add(new PasoBusqueda(i, string.Empty, $"{formula} · celda vacía → no existe"));
                return pasos;
            }

            if (e == EstadoCelda.Borrada)
            {
                pasos.Add(new PasoBusqueda(i, "†", $"{formula} · lápida → continuar"));
            }
            else
            {
                bool igual = _igualdad.Equals(_claves[i], clave);
                pasos.Add(new PasoBusqueda(i, Convert.ToString(_claves[i], CultureInfo.InvariantCulture) ?? string.Empty,
                                           $"{formula} · {(igual ? "¡igual! → encontrado" : "ocupada por otra clave → colisión")}"));
                if (igual)
                {
                    return pasos;
                }
            }

            i = (i + paso) % m;
        }

        pasos.Add(new PasoBusqueda(-1, string.Empty, "se recorrieron las m celdas → no existe"));
        return pasos;
    }

    /// <inheritdoc />
    public List<CeldaVisible> Instantanea()
    {
        var celdas = new List<CeldaVisible>(_estados.Length);
        for (int i = 0; i < _estados.Length; i++)
        {
            celdas.Add(new CeldaVisible(i, _estados[i].ToString(),
                _estados[i] == EstadoCelda.Ocupada ? [Convert.ToString(_claves[i], CultureInfo.InvariantCulture) ?? string.Empty] : []));
        }

        return celdas;
    }

    /// <summary>Reconstruye la tabla con <paramref name="nuevaCapacidad"/> celdas (primo) y elimina las lápidas. O(n + m).</summary>
    private void Redimensionar(int nuevaCapacidad)
    {
        EstadoCelda[] estados = _estados;
        TClave[] claves = _claves;
        TValor[] valores = _valores;
        _estados = new EstadoCelda[nuevaCapacidad];
        _claves = new TClave[nuevaCapacidad];
        _valores = new TValor[nuevaCapacidad];
        _codigos = new uint[nuevaCapacidad];
        Count = 0;
        Borradas = 0;
        long colisiones = ColisionesTotales;
        for (int i = 0; i < estados.Length; i++)
        {
            if (estados[i] == EstadoCelda.Ocupada)
            {
                Insertar(claves[i], valores[i]);
            }
        }

        ColisionesTotales = colisiones;   // las reubicaciones no cuentan como colisiones de inserción del usuario
        Redimensionamientos++;
    }
}
