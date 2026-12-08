using System.Text;

namespace Tarea4_2_ArbolBinarioBusqueda.Estructuras;

/// <summary>
/// Árbol Binario de Búsqueda (ABB) implementado desde cero con nodos dinámicos
/// (<see cref="NodoABB{T}"/>). No usa <c>SortedSet&lt;T&gt;</c> ni <c>SortedDictionary</c>.
/// <para><b>Propiedad de orden</b> (invariante): para todo nodo <c>x</c>,
/// los datos de su subárbol izquierdo son <c>&lt; x.Dato</c> y los de su subárbol
/// derecho son <c>&gt; x.Dato</c>. Por eso el recorrido inorden devuelve los datos en orden ascendente.</para>
/// <para><b>Duplicados:</b> se rechazan de forma controlada. <see cref="Insertar"/> devuelve
/// <c>Insertado = false</c> sin modificar el árbol, y el árbol se comporta como un conjunto.</para>
/// <para>Insertar, buscar y eliminar son <b>iterativos</b>: un árbol degenerado de gran altura
/// no consume la pila de llamadas. Cuestan O(h), donde h = altura: O(log n) si está balanceado
/// y O(n) en el peor caso (degenerado).</para>
/// </summary>
/// <typeparam name="T">Tipo comparable de los datos.</typeparam>
public sealed class ArbolBinarioBusqueda<T> where T : IComparable<T>
{
    /// <summary>Nodo raíz; <c>null</c> si el árbol está vacío.</summary>
    public NodoABB<T>? Raiz { get; private set; }

    /// <summary>Cantidad de nodos.</summary>
    public int Count { get; private set; }

    /// <summary>Indica si el árbol no tiene nodos.</summary>
    public bool EstaVacio => Raiz is null;

    // ═════════════════════════════════ INSERCIÓN ═════════════════════════════════

    /// <summary>
    /// Inserta <paramref name="dato"/> respetando la propiedad de orden. Desciende desde la raíz:
    /// a la izquierda si es menor y a la derecha si es mayor, hasta encontrar una referencia
    /// <c>null</c>; ahí cuelga el nodo nuevo como hoja. O(h).
    /// </summary>
    /// <returns>Detalle de la inserción; <c>Insertado = false</c> si el valor ya existía.</returns>
    public ResultadoInsercion Insertar(T dato)
    {
        ArgumentNullException.ThrowIfNull(dato);
        if (Raiz is null)
        {
            Raiz = new NodoABB<T>(dato);
            Count = 1;
            return new ResultadoInsercion(true, 0, 0, string.Empty, "raíz");
        }

        NodoABB<T> actual = Raiz;
        int comparaciones = 0;
        int nivel = 0;
        while (true)
        {
            int cmp = dato.CompareTo(actual.Dato);
            comparaciones++;
            if (cmp == 0)
            {
                return new ResultadoInsercion(false, comparaciones, nivel, string.Empty, string.Empty);  // duplicado
            }

            nivel++;
            if (cmp < 0)
            {
                if (actual.Izquierdo is null)
                {
                    actual.Izquierdo = new NodoABB<T>(dato);
                    Count++;
                    return new ResultadoInsercion(true, comparaciones, nivel, actual.ToString(), "izquierdo");
                }

                actual = actual.Izquierdo;
            }
            else
            {
                if (actual.Derecho is null)
                {
                    actual.Derecho = new NodoABB<T>(dato);
                    Count++;
                    return new ResultadoInsercion(true, comparaciones, nivel, actual.ToString(), "derecho");
                }

                actual = actual.Derecho;
            }
        }
    }

    /// <summary>Inserta varios valores en el orden dado.</summary>
    /// <returns>Cuántos se insertaron (los duplicados se omiten).</returns>
    public int InsertarVarios(IEnumerable<T> datos)
    {
        ArgumentNullException.ThrowIfNull(datos);
        int insertados = 0;
        foreach (T d in datos)
        {
            if (Insertar(d).Insertado)
            {
                insertados++;
            }
        }

        return insertados;
    }

    // ═════════════════════════════════ BÚSQUEDA ═════════════════════════════════

    /// <summary>
    /// Busca <paramref name="dato"/> y registra la ruta recorrida y las comparaciones.
    /// En cada nodo se descarta un subárbol completo. O(h).
    /// </summary>
    public ResultadoBusqueda<T> Buscar(T dato)
    {
        ArgumentNullException.ThrowIfNull(dato);
        var ruta = new List<T>();
        int comparaciones = 0;
        NodoABB<T>? actual = Raiz;
        while (actual is not null)
        {
            ruta.Add(actual.Dato);
            int cmp = dato.CompareTo(actual.Dato);
            comparaciones++;
            if (cmp == 0)
            {
                return new ResultadoBusqueda<T>(actual, ruta, comparaciones);
            }

            actual = cmp < 0 ? actual.Izquierdo : actual.Derecho;
        }

        return new ResultadoBusqueda<T>(null, ruta, comparaciones);
    }

    /// <summary>Indica si el árbol contiene <paramref name="dato"/>. O(h).</summary>
    public bool Contiene(T dato) => Buscar(dato).Encontrado;

    /// <summary>Dato mínimo: el nodo más a la izquierda. O(h).</summary>
    /// <exception cref="InvalidOperationException">Si el árbol está vacío.</exception>
    public T Minimo() => NodoMinimo(Raiz ?? throw new InvalidOperationException("El árbol está vacío.")).Dato;

    /// <summary>Dato máximo: el nodo más a la derecha. O(h).</summary>
    /// <exception cref="InvalidOperationException">Si el árbol está vacío.</exception>
    public T Maximo() => NodoMaximo(Raiz ?? throw new InvalidOperationException("El árbol está vacío.")).Dato;

    // ═════════════════════════════════ ELIMINACIÓN ═════════════════════════════════

    /// <summary>
    /// Elimina <paramref name="dato"/> aplicando los tres casos clásicos:
    /// <list type="number">
    /// <item><b>Hoja</b>: el padre apunta a <c>null</c>.</item>
    /// <item><b>Un hijo</b>: el padre apunta directamente al único hijo (lo "puentea").</item>
    /// <item><b>Dos hijos</b>: se copia en el nodo el dato del sucesor inorden (mínimo del subárbol
    /// derecho) o del predecesor inorden (máximo del izquierdo). Después se elimina ese nodo, que
    /// tiene a lo más un hijo, así que se reduce al caso 1 o 2.</item>
    /// </list>
    /// O(h).
    /// </summary>
    public ResultadoEliminacion<T> Eliminar(T dato, EstrategiaReemplazo estrategia = EstrategiaReemplazo.SucesorInorden)
    {
        ArgumentNullException.ThrowIfNull(dato);

        // 1) Localizar el nodo y su padre.
        NodoABB<T>? padre = null;
        NodoABB<T>? actual = Raiz;
        int comparaciones = 0;
        while (actual is not null)
        {
            int cmp = dato.CompareTo(actual.Dato);
            comparaciones++;
            if (cmp == 0)
            {
                break;
            }

            padre = actual;
            actual = cmp < 0 ? actual.Izquierdo : actual.Derecho;
        }

        if (actual is null)
        {
            return new ResultadoEliminacion<T>(CasoEliminacion.NoEncontrado, default, comparaciones);
        }

        ResultadoEliminacion<T> resultado;

        // 2) Aplicar el caso correspondiente.
        if (actual.EsHoja)
        {
            // CASO 1: hoja → desconectar.
            ReemplazarEnPadre(padre, actual, null);
            resultado = new ResultadoEliminacion<T>(CasoEliminacion.Hoja, default, comparaciones);
        }
        else if (actual.Izquierdo is null)
        {
            // CASO 2b: solo hijo derecho → el hijo sube.
            ReemplazarEnPadre(padre, actual, actual.Derecho);
            resultado = new ResultadoEliminacion<T>(CasoEliminacion.UnHijoDerecho, actual.Derecho!.Dato, comparaciones);
        }
        else if (actual.Derecho is null)
        {
            // CASO 2a: solo hijo izquierdo → el hijo sube.
            ReemplazarEnPadre(padre, actual, actual.Izquierdo);
            resultado = new ResultadoEliminacion<T>(CasoEliminacion.UnHijoIzquierdo, actual.Izquierdo.Dato, comparaciones);
        }
        else if (estrategia == EstrategiaReemplazo.SucesorInorden)
        {
            // CASO 3 con sucesor inorden: mínimo del subárbol derecho (no tiene hijo izquierdo).
            NodoABB<T> padreSucesor = actual;
            NodoABB<T> sucesor = actual.Derecho;
            while (sucesor.Izquierdo is not null)
            {
                padreSucesor = sucesor;
                sucesor = sucesor.Izquierdo;
            }

            actual.Dato = sucesor.Dato;  // copiar la clave del sucesor
            if (ReferenceEquals(padreSucesor, actual))
            {
                padreSucesor.Derecho = sucesor.Derecho;  // el sucesor era el hijo derecho directo
            }
            else
            {
                padreSucesor.Izquierdo = sucesor.Derecho;  // su posible hijo derecho sube
            }

            resultado = new ResultadoEliminacion<T>(CasoEliminacion.DosHijos, sucesor.Dato, comparaciones);
        }
        else
        {
            // CASO 3 con predecesor inorden: máximo del subárbol izquierdo (no tiene hijo derecho).
            NodoABB<T> padrePredecesor = actual;
            NodoABB<T> predecesor = actual.Izquierdo;
            while (predecesor.Derecho is not null)
            {
                padrePredecesor = predecesor;
                predecesor = predecesor.Derecho;
            }

            actual.Dato = predecesor.Dato;
            if (ReferenceEquals(padrePredecesor, actual))
            {
                padrePredecesor.Izquierdo = predecesor.Izquierdo;
            }
            else
            {
                padrePredecesor.Derecho = predecesor.Izquierdo;
            }

            resultado = new ResultadoEliminacion<T>(CasoEliminacion.DosHijos, predecesor.Dato, comparaciones);
        }

        Count--;
        return resultado;
    }

    /// <summary>Elimina todos los nodos (el GC recolecta la estructura). O(1).</summary>
    public void Limpiar()
    {
        Raiz = null;
        Count = 0;
    }

    // ═════════════════════════════════ RECORRIDOS ═════════════════════════════════

    /// <summary>Preorden (Raíz → Izquierdo → Derecho). Útil para copiar o serializar el árbol. O(n).</summary>
    public List<T> Preorden()
    {
        var salida = new List<T>(Count);
        Preorden(Raiz, salida);
        return salida;
    }

    /// <summary>Inorden (Izquierdo → Raíz → Derecho). En un ABB devuelve los datos en orden <b>ascendente</b>. O(n).</summary>
    public List<T> Inorden()
    {
        var salida = new List<T>(Count);
        Inorden(Raiz, salida);
        return salida;
    }

    /// <summary>Postorden (Izquierdo → Derecho → Raíz). Útil para liberar o evaluar el árbol. O(n).</summary>
    public List<T> Postorden()
    {
        var salida = new List<T>(Count);
        Postorden(Raiz, salida);
        return salida;
    }

    /// <summary>Recorrido por niveles (en anchura), con una cola auxiliar. O(n).</summary>
    public List<T> PorNiveles()
    {
        var salida = new List<T>(Count);
        if (Raiz is null)
        {
            return salida;
        }

        var cola = new Queue<NodoABB<T>>();
        cola.Enqueue(Raiz);
        while (cola.TryDequeue(out NodoABB<T>? n))
        {
            salida.Add(n.Dato);
            if (n.Izquierdo is not null)
            {
                cola.Enqueue(n.Izquierdo);
            }

            if (n.Derecho is not null)
            {
                cola.Enqueue(n.Derecho);
            }
        }

        return salida;
    }

    private static void Preorden(NodoABB<T>? n, List<T> salida)
    {
        if (n is null)
        {
            return;                 // caso base: subárbol vacío
        }

        salida.Add(n.Dato);         // R
        Preorden(n.Izquierdo, salida);  // I
        Preorden(n.Derecho, salida);    // D
    }

    private static void Inorden(NodoABB<T>? n, List<T> salida)
    {
        if (n is null)
        {
            return;
        }

        Inorden(n.Izquierdo, salida);   // I
        salida.Add(n.Dato);             // R
        Inorden(n.Derecho, salida);     // D
    }

    private static void Postorden(NodoABB<T>? n, List<T> salida)
    {
        if (n is null)
        {
            return;
        }

        Postorden(n.Izquierdo, salida); // I
        Postorden(n.Derecho, salida);   // D
        salida.Add(n.Dato);             // R
    }

    // ═════════════════════════════════ MÉTRICAS ═════════════════════════════════

    /// <summary>
    /// Altura del árbol medida en <b>aristas</b>: árbol vacío = -1, solo raíz = 0.
    /// Se calcula por niveles (sin recursión). O(n).
    /// </summary>
    public int Altura()
    {
        if (Raiz is null)
        {
            return -1;
        }

        int altura = -1;
        var nivel = new Queue<NodoABB<T>>();
        nivel.Enqueue(Raiz);
        while (nivel.Count > 0)
        {
            altura++;
            for (int i = nivel.Count; i > 0; i--)
            {
                NodoABB<T> n = nivel.Dequeue();
                if (n.Izquierdo is not null)
                {
                    nivel.Enqueue(n.Izquierdo);
                }

                if (n.Derecho is not null)
                {
                    nivel.Enqueue(n.Derecho);
                }
            }
        }

        return altura;
    }

    /// <summary>Cuenta los nodos recorriendo el árbol (para contrastar con <see cref="Count"/>). O(n).</summary>
    public int ContarNodos() => Contar(Raiz, soloHojas: false);

    /// <summary>Cantidad de hojas (nodos externos). O(n).</summary>
    public int ContarHojas() => Contar(Raiz, soloHojas: true);

    private static int Contar(NodoABB<T>? raiz, bool soloHojas)
    {
        if (raiz is null)
        {
            return 0;
        }

        int total = 0;
        var pila = new Stack<NodoABB<T>>();
        pila.Push(raiz);
        while (pila.TryPop(out NodoABB<T>? n))
        {
            if (!soloHojas || n.EsHoja)
            {
                total++;
            }

            if (n.Izquierdo is not null)
            {
                pila.Push(n.Izquierdo);
            }

            if (n.Derecho is not null)
            {
                pila.Push(n.Derecho);
            }
        }

        return total;
    }

    /// <summary>
    /// Verifica la integridad completa: cada nodo respeta los límites (mín, máx) heredados de sus
    /// ancestros (no basta comparar con el padre), no hay duplicados y el conteo coincide con <see cref="Count"/>. O(n).
    /// </summary>
    public bool VerificarPropiedadABB()
    {
        int nodos = 0;
        var pila = new Stack<(NodoABB<T> Nodo, NodoABB<T>? Min, NodoABB<T>? Max)>();
        if (Raiz is not null)
        {
            pila.Push((Raiz, null, null));
        }

        while (pila.TryPop(out var item))
        {
            nodos++;
            T d = item.Nodo.Dato;
            if ((item.Min is not null && d.CompareTo(item.Min.Dato) <= 0) ||
                (item.Max is not null && d.CompareTo(item.Max.Dato) >= 0))
            {
                return false;
            }

            if (item.Nodo.Izquierdo is not null)
            {
                pila.Push((item.Nodo.Izquierdo, item.Min, item.Nodo));
            }

            if (item.Nodo.Derecho is not null)
            {
                pila.Push((item.Nodo.Derecho, item.Nodo, item.Max));
            }
        }

        return nodos == Count;
    }

    // ═════════════════════════════════ VISUALIZACIÓN ═════════════════════════════════

    /// <summary>
    /// Dibujo jerárquico tipo "árbol de directorios". Primero se muestra el hijo izquierdo
    /// <c>(I)</c> y después el derecho <c>(D)</c>; <c>∅</c> marca un hijo ausente cuando su hermano existe.
    /// </summary>
    public string DibujarJerarquico()
    {
        if (Raiz is null)
        {
            return "(árbol vacío)";
        }

        var sb = new StringBuilder();
        sb.AppendLine($"{Raiz.Dato}  (raíz)");
        DibujarHijos(Raiz, string.Empty, sb);
        return sb.ToString().TrimEnd();
    }

    private static void DibujarHijos(NodoABB<T> nodo, string prefijo, StringBuilder sb)
    {
        if (nodo.EsHoja)
        {
            return;
        }

        DibujarRama(nodo.Izquierdo, "I", prefijo, esUltimo: false, sb);
        DibujarRama(nodo.Derecho, "D", prefijo, esUltimo: true, sb);
    }

    private static void DibujarRama(NodoABB<T>? hijo, string lado, string prefijo, bool esUltimo, StringBuilder sb)
    {
        string conector = esUltimo ? "└── " : "├── ";
        if (hijo is null)
        {
            sb.Append(prefijo).Append(conector).AppendLine($"∅ ({lado})");
            return;
        }

        sb.Append(prefijo).Append(conector).AppendLine($"{hijo.Dato} ({lado})");
        DibujarHijos(hijo, prefijo + (esUltimo ? "    " : "│   "), sb);
    }

    /// <summary>
    /// Dibujo vertical de arriba hacia abajo. La columna de cada nodo es su posición inorden,
    /// así que la proyección horizontal del dibujo es la secuencia ordenada.
    /// </summary>
    /// <param name="anchoMaximo">Si el dibujo excede este ancho se devuelve <c>null</c>.</param>
    public string? DibujarVertical(int anchoMaximo = 120)
    {
        if (Raiz is null)
        {
            return "(árbol vacío)";
        }

        // Columna de cada nodo = índice inorden × ancho de celda.
        var orden = new List<NodoABB<T>>(Count);
        RecolectarInorden(Raiz, orden);
        int celda = 2;
        foreach (NodoABB<T> n in orden)
        {
            celda = Math.Max(celda, n.ToString().Length + 1);
        }

        int ancho = orden.Count * celda;
        if (ancho > anchoMaximo)
        {
            return null;
        }

        var x = new Dictionary<NodoABB<T>, int>(ReferenceEqualityComparer.Instance);
        for (int i = 0; i < orden.Count; i++)
        {
            x[orden[i]] = (i * celda) + (celda / 2);
        }

        var sb = new StringBuilder();
        var nivel = new List<NodoABB<T>> { Raiz };
        while (nivel.Count > 0)
        {
            char[] etiquetas = Linea(ancho);
            char[] ramas = Linea(ancho);
            var siguiente = new List<NodoABB<T>>();
            foreach (NodoABB<T> n in nivel)
            {
                string texto = n.ToString();
                int inicio = Math.Max(0, x[n] - ((texto.Length - 1) / 2));
                texto.CopyTo(0, etiquetas, inicio, Math.Min(texto.Length, ancho - inicio));

                int xp = x[n];
                if (n.Izquierdo is not null)
                {
                    int xi = x[n.Izquierdo];
                    ramas[xi] = '┌';
                    for (int c = xi + 1; c < xp; c++)
                    {
                        ramas[c] = '─';
                    }

                    ramas[xp] = n.Derecho is null ? '┘' : '┴';
                    siguiente.Add(n.Izquierdo);
                }

                if (n.Derecho is not null)
                {
                    int xd = x[n.Derecho];
                    if (n.Izquierdo is null)
                    {
                        ramas[xp] = '└';
                    }

                    for (int c = xp + 1; c < xd; c++)
                    {
                        ramas[c] = '─';
                    }

                    ramas[xd] = '┐';
                    siguiente.Add(n.Derecho);
                }
            }

            sb.AppendLine(new string(etiquetas).TrimEnd());
            if (siguiente.Count > 0)
            {
                sb.AppendLine(new string(ramas).TrimEnd());
            }

            nivel = siguiente;
        }

        return sb.ToString().TrimEnd();
    }

    private static char[] Linea(int ancho)
    {
        var l = new char[ancho];
        Array.Fill(l, ' ');
        return l;
    }

    private static void RecolectarInorden(NodoABB<T>? n, List<NodoABB<T>> salida)
    {
        if (n is null)
        {
            return;
        }

        RecolectarInorden(n.Izquierdo, salida);
        salida.Add(n);
        RecolectarInorden(n.Derecho, salida);
    }

    // ═════════════════════════════════ AUXILIARES ═════════════════════════════════

    private void ReemplazarEnPadre(NodoABB<T>? padre, NodoABB<T> hijo, NodoABB<T>? nuevo)
    {
        if (padre is null)
        {
            Raiz = nuevo;                       // el nodo eliminado era la raíz
        }
        else if (ReferenceEquals(padre.Izquierdo, hijo))
        {
            padre.Izquierdo = nuevo;
        }
        else
        {
            padre.Derecho = nuevo;
        }
    }

    private static NodoABB<T> NodoMinimo(NodoABB<T> n)
    {
        while (n.Izquierdo is not null)
        {
            n = n.Izquierdo;
        }

        return n;
    }

    private static NodoABB<T> NodoMaximo(NodoABB<T> n)
    {
        while (n.Derecho is not null)
        {
            n = n.Derecho;
        }

        return n;
    }
}
