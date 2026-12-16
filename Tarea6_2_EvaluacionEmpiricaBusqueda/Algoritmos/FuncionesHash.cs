using System.Diagnostics;

namespace Tarea6_2_EvaluacionEmpiricaBusqueda.Algoritmos;

/// <summary>Método para convertir el código numérico de una clave en un índice 0..m−1.</summary>
public enum MetodoDispersion
{
    /// <summary>División modular: h(k) = k mod m, con m primo.</summary>
    Division,

    /// <summary>Multiplicación (Knuth): h(k) = ⌊m · frac(k·A)⌋, con A = (√5 − 1)/2.</summary>
    Multiplicacion,

    /// <summary>Plegamiento: suma de los grupos de 3 dígitos decimales de k, mod m.</summary>
    Plegamiento,

    /// <summary>Mitad del cuadrado: los 32 bits centrales de k², mod m.</summary>
    MitadCuadrado,
}

/// <summary>Configuración global de instrumentación.</summary>
public static class Instrumentacion
{
    /// <summary>
    /// Si es <c>true</c>, cada búsqueda mide su propio tiempo con <see cref="Stopwatch"/> (≈ 2 lecturas del reloj,
    /// unas decenas de ns). El experimento lo desactiva al cronometrar lotes para que esa sobrecarga no
    /// contamine las búsquedas O(1), que duran del mismo orden.
    /// </summary>
    public static bool MedirTiempo { get; set; } = true;

    /// <summary>Marca de tiempo inicial (0 si la medición está desactivada).</summary>
    public static long Inicio() => MedirTiempo ? Stopwatch.GetTimestamp() : 0;

    /// <summary>Ticks transcurridos desde <paramref name="inicio"/> (0 si la medición está desactivada).</summary>
    public static long Desde(long inicio) => MedirTiempo ? Stopwatch.GetTimestamp() - inicio : 0;
}

/// <summary>
/// Funciones de dispersión implementadas desde cero. Primero se obtiene un <b>código</b> entero sin signo de
/// la clave (con <see cref="CodigoClave{T}"/>; las cadenas usan hashing polinómico). Después un <b>método</b>
/// lo reduce al rango 0..m−1.
/// </summary>
public static class FuncionesHash
{
    /// <summary>⌊A · 2³²⌋ con A = (√5 − 1)/2 ≈ 0.6180339887 (constante de Knuth).</summary>
    public const uint KnuthA32 = 2_654_435_769u;

    /// <summary>Base del hash polinómico de cadenas.</summary>
    public const uint BasePolinomica = 31;

    /// <summary>
    /// Código numérico de la clave: los enteros se usan tal cual (reinterpretados sin signo), las cadenas con
    /// <see cref="Polinomica"/> y los demás tipos con <c>GetHashCode</c>.
    /// </summary>
    public static uint CodigoClave<T>(T clave) => clave switch
    {
        int i => unchecked((uint)i),
        uint u => u,
        long l => unchecked((uint)l ^ (uint)(l >> 32)),
        string s => Polinomica(s),
        null => 0,
        _ => unchecked((uint)EqualityComparer<T>.Default.GetHashCode(clave)),
    };

    /// <summary>
    /// Hashing polinómico de cadenas por el método de Horner:
    /// h(s) = s₀·31ⁿ⁻¹ + s₁·31ⁿ⁻² + … + sₙ₋₁ (mod 2³²). Cada carácter influye y el orden importa
    /// ("ab" ≠ "ba"), a diferencia de una simple suma de códigos.
    /// </summary>
    public static uint Polinomica(string texto)
    {
        ArgumentNullException.ThrowIfNull(texto);
        uint h = 0;
        foreach (char c in texto)
        {
            h = unchecked((h * BasePolinomica) + c);
        }

        return h;
    }

    /// <summary>División modular: k mod m. Con m primo se aprovechan todos los bits de k.</summary>
    public static int Division(uint k, int m) => (int)(k % (uint)m);

    /// <summary>
    /// Multiplicación de Knuth: ⌊m · frac(k·A)⌋, calculada en aritmética entera de 32 bits:
    /// (k · ⌊A·2³²⌋) mod 2³² es frac(k·A)·2³², y multiplicar por m y tomar los 32 bits altos da el índice.
    /// No depende de que m sea primo (funciona bien incluso con m potencia de 2).
    /// </summary>
    public static int Multiplicacion(uint k, int m)
    {
        uint fraccion = unchecked(k * KnuthA32);
        return (int)(((ulong)fraccion * (uint)m) >> 32);
    }

    /// <summary>Plegamiento (folding): suma de los grupos de 3 dígitos decimales de k, después mod m.</summary>
    public static int Plegamiento(uint k, int m)
    {
        uint suma = 0;
        while (k > 0)
        {
            suma += k % 1000;
            k /= 1000;
        }

        return (int)(suma % (uint)m);
    }

    /// <summary>Mitad del cuadrado (mid-square): k² en 64 bits y los 32 bits centrales, después mod m.</summary>
    public static int MitadCuadrado(uint k, int m)
    {
        ulong cuadrado = (ulong)k * k;
        uint medio = (uint)(cuadrado >> 16);
        return (int)(medio % (uint)m);
    }

    /// <summary>Aplica el método indicado.</summary>
    public static int Aplicar(MetodoDispersion metodo, uint codigo, int m) => metodo switch
    {
        MetodoDispersion.Multiplicacion => Multiplicacion(codigo, m),
        MetodoDispersion.Plegamiento => Plegamiento(codigo, m),
        MetodoDispersion.MitadCuadrado => MitadCuadrado(codigo, m),
        _ => Division(codigo, m),
    };

    /// <summary>Indica si <paramref name="n"/> es primo (división por prueba, suficiente para capacidades de tabla).</summary>
    public static bool EsPrimo(int n)
    {
        if (n < 2)
        {
            return false;
        }

        if (n % 2 == 0)
        {
            return n == 2;
        }

        for (int d = 3; (long)d * d <= n; d += 2)
        {
            if (n % d == 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Menor primo ≥ <paramref name="n"/>.</summary>
    public static int SiguientePrimo(int n)
    {
        int p = Math.Max(2, n);
        while (!EsPrimo(p))
        {
            p++;
        }

        return p;
    }
}
