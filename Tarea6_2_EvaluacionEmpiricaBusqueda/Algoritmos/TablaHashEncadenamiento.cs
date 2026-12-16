using System.Globalization;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>Nodo de la lista enlazada propia de una cubeta.</summary>
/// <typeparam name="TClave">Tipo de la clave.</typeparam>
/// <typeparam name="TValor">Tipo del valor.</typeparam>
public sealed class NodoHash<TClave, TValor>
{
    /// <summary>Crea un nodo.</summary>
    public NodoHash(TClave clave, TValor valor, uint codigo, NodoHash<TClave, TValor>? siguiente)
    {
        Clave = clave;
        Valor = valor;
        Codigo = codigo;
        Siguiente = siguiente;
    }

    /// <summary>Clave.</summary>
    public TClave Clave { get; }

    /// <summary>Valor asociado.</summary>
    public TValor Valor { get; set; }

    /// <summary>Código hash de la clave, guardado para reubicar el nodo sin recalcularlo al redimensionar.</summary>
    public uint Codigo { get; }

    /// <summary>Siguiente nodo de la misma cubeta.</summary>
    public NodoHash<TClave, TValor>? Siguiente { get; set; }
}

/// <summary>
/// Tabla hash con <b>encadenamiento separado</b> (<i>separate chaining</i>), implementada desde cero: un arreglo
/// de m cubetas, cada una con una <b>lista enlazada propia</b> (<see cref="NodoHash{TClave, TValor}"/>) con
/// las claves que caen en ella.
/// <list type="bullet">
/// <item>Índice: <c>h(k) = método(código(k), m)</c>; por defecto división modular con m primo.</item>
/// <item>Inserción: se recorre la cadena para detectar un duplicado y, si no existe, se agrega <b>al inicio</b>.</item>
/// <item>Búsqueda exitosa: 1 + α/2 comparaciones esperadas. Fallida: α (se recorre la cadena completa).</item>
/// <item>α puede ser mayor que 1. Si se rebasa <see cref="FactorCargaMaximo"/>, la tabla se redimensiona al primo
/// ≥ 2m (<b>rehashing</b>), lo que cuesta O(n) amortizado en O(1) por inserción.</item>
/// </list>
/// Peor caso O(n): todas las claves en una sola cubeta (función hash mala o entrada adversaria).
/// </summary>
/// <typeparam name="TClave">Tipo de la clave.</typeparam>
/// <typeparam name="TValor">Tipo del valor.</typeparam>
public sealed class TablaHashEncadenamiento<TClave, TValor> : ITablaHash<TClave, TValor> where TClave : notnull
{
    private readonly IEqualityComparer<TClave> _igualdad;
    private NodoHash<TClave, TValor>?[] _cubetas;

    /// <summary>Crea la tabla.</summary>
    /// <param name="capacidadInicial">Cubetas iniciales (se usa el siguiente primo).</param>
    /// <param name="factorCargaMaximo">α máximo antes de redimensionar (<see cref="double.PositiveInfinity"/> = nunca).</param>
    /// <param name="metodo">Método de dispersión.</param>
    /// <param name="igualdad">Comparador de igualdad de claves (por defecto, el del tipo).</param>
    public TablaHashEncadenamiento(int capacidadInicial = 11, double factorCargaMaximo = 1.0,
                                   MetodoDispersion metodo = MetodoDispersion.Division, IEqualityComparer<TClave>? igualdad = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacidadInicial, 1);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factorCargaMaximo);
        _cubetas = new NodoHash<TClave, TValor>?[FuncionesHash.SiguientePrimo(capacidadInicial)];
        FactorCargaMaximo = factorCargaMaximo;
        Metodo = metodo;
        _igualdad = igualdad ?? EqualityComparer<TClave>.Default;
    }

    /// <inheritdoc />
    public string Nombre => $"Encadenamiento separado ({Metodo})";

    /// <summary>α máximo permitido antes de redimensionar.</summary>
    public double FactorCargaMaximo { get; }

    /// <summary>Método de dispersión.</summary>
    public MetodoDispersion Metodo { get; }

    /// <inheritdoc />
    public int Count { get; private set; }

    /// <inheritdoc />
    public int Capacidad => _cubetas.Length;

    /// <inheritdoc />
    public double FactorCarga => (double)Count / _cubetas.Length;

    /// <inheritdoc />
    public long ColisionesTotales { get; private set; }

    /// <inheritdoc />
    public int Redimensionamientos { get; private set; }

    /// <summary>Longitud de la cadena más larga.</summary>
    public int LongitudMaximaCadena
    {
        get
        {
            int max = 0;
            foreach (NodoHash<TClave, TValor>? cabeza in _cubetas)
            {
                int l = 0;
                for (NodoHash<TClave, TValor>? n = cabeza; n is not null; n = n.Siguiente)
                {
                    l++;
                }

                max = Math.Max(max, l);
            }

            return max;
        }
    }

    /// <summary>Cubetas sin ningún nodo.</summary>
    public int CubetasVacias => _cubetas.Count(c => c is null);

    /// <inheritdoc />
    public ResultadoInsercion Insertar(TClave clave, TValor valor)
    {
        bool redimensiono = false;
        if ((Count + 1.0) / _cubetas.Length > FactorCargaMaximo)
        {
            Redimensionar(FuncionesHash.SiguientePrimo((_cubetas.Length * 2) + 1));
            redimensiono = true;
        }

        uint codigo = FuncionesHash.CodigoClave(clave);
        int i = FuncionesHash.Aplicar(Metodo, codigo, _cubetas.Length);
        int sondas = 1;
        for (NodoHash<TClave, TValor>? n = _cubetas[i]; n is not null; n = n.Siguiente)
        {
            sondas++;
            if (n.Codigo == codigo && _igualdad.Equals(n.Clave, clave))
            {
                n.Valor = valor;                  // clave existente: actualizar
                return new ResultadoInsercion(false, 0, sondas, redimensiono);
            }
        }

        int colision = _cubetas[i] is null ? 0 : 1;
        _cubetas[i] = new NodoHash<TClave, TValor>(clave, valor, codigo, _cubetas[i]);   // al inicio: O(1)
        Count++;
        ColisionesTotales += colision;
        return new ResultadoInsercion(true, colision, sondas, redimensiono);
    }

    /// <inheritdoc />
    public ResultadoBusqueda Buscar(TClave clave, out TValor? valor)
    {
        long t0 = Instrumentacion.Inicio();
        uint codigo = FuncionesHash.CodigoClave(clave);
        int i = FuncionesHash.Aplicar(Metodo, codigo, _cubetas.Length);
        long comparaciones = 0;
        for (NodoHash<TClave, TValor>? n = _cubetas[i]; n is not null; n = n.Siguiente)
        {
            comparaciones++;
            if (_igualdad.Equals(n.Clave, clave))
            {
                valor = n.Valor;
                return new ResultadoBusqueda(true, i, comparaciones, 1 + comparaciones, comparaciones, Instrumentacion.Desde(t0));
            }
        }

        valor = default;
        return new ResultadoBusqueda(false, i, comparaciones, 1 + comparaciones, comparaciones, Instrumentacion.Desde(t0));
    }

    /// <inheritdoc />
    public bool Eliminar(TClave clave)
    {
        int i = FuncionesHash.Aplicar(Metodo, FuncionesHash.CodigoClave(clave), _cubetas.Length);
        NodoHash<TClave, TValor>? anterior = null;
        for (NodoHash<TClave, TValor>? n = _cubetas[i]; n is not null; anterior = n, n = n.Siguiente)
        {
            if (_igualdad.Equals(n.Clave, clave))
            {
                if (anterior is null)
                {
                    _cubetas[i] = n.Siguiente;
                }
                else
                {
                    anterior.Siguiente = n.Siguiente;
                }

                Count--;
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public List<PasoBusqueda> Pasos(TClave clave)
    {
        uint codigo = FuncionesHash.CodigoClave(clave);
        int i = FuncionesHash.Aplicar(Metodo, codigo, _cubetas.Length);
        var pasos = new List<PasoBusqueda>
        {
            new(i, string.Empty, $"h({clave}) = {codigo} {SimboloMetodo()} {_cubetas.Length} = {i} → cubeta {i}"),
        };
        int k = 0;
        for (NodoHash<TClave, TValor>? n = _cubetas[i]; n is not null; n = n.Siguiente)
        {
            k++;
            bool igual = _igualdad.Equals(n.Clave, clave);
            pasos.Add(new PasoBusqueda(i, Convert.ToString(n.Clave, CultureInfo.InvariantCulture) ?? string.Empty,
                                       igual ? $"nodo {k}: ¡igual! → encontrado" : $"nodo {k}: distinto → siguiente nodo"));
            if (igual)
            {
                return pasos;
            }
        }

        pasos.Add(new PasoBusqueda(i, string.Empty, k == 0 ? "cubeta vacía → no existe" : "fin de la cadena (null) → no existe"));
        return pasos;
    }

    /// <inheritdoc />
    public List<CeldaVisible> Instantanea()
    {
        var celdas = new List<CeldaVisible>(_cubetas.Length);
        for (int i = 0; i < _cubetas.Length; i++)
        {
            var claves = new List<string>();
            for (NodoHash<TClave, TValor>? n = _cubetas[i]; n is not null; n = n.Siguiente)
            {
                claves.Add(Convert.ToString(n.Clave, CultureInfo.InvariantCulture) ?? string.Empty);
            }

            celdas.Add(new CeldaVisible(i, claves.Count == 0 ? "Vacia" : "Cadena", claves));
        }

        return celdas;
    }

    /// <summary>Reubica todos los nodos en un arreglo de <paramref name="nuevaCapacidad"/> cubetas. O(n + m).</summary>
    private void Redimensionar(int nuevaCapacidad)
    {
        var nuevas = new NodoHash<TClave, TValor>?[nuevaCapacidad];
        foreach (NodoHash<TClave, TValor>? cabeza in _cubetas)
        {
            NodoHash<TClave, TValor>? n = cabeza;
            while (n is not null)
            {
                NodoHash<TClave, TValor>? siguiente = n.Siguiente;
                int i = FuncionesHash.Aplicar(Metodo, n.Codigo, nuevaCapacidad);
                n.Siguiente = nuevas[i];
                nuevas[i] = n;
                n = siguiente;
            }
        }

        _cubetas = nuevas;
        Redimensionamientos++;
    }

    private string SimboloMetodo() => Metodo == MetodoDispersion.Division ? "mod" : $"→{Metodo}→ m =";
}
