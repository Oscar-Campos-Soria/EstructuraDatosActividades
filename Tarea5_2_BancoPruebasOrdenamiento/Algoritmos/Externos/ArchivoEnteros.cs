namespace Tarea5_2_BancoPruebasOrdenamiento.Algoritmos.Externos;

/// <summary>
/// Configuración global de E/S para los algoritmos externos. El búfer limita cuánta memoria usa
/// cada archivo abierto: el algoritmo nunca carga el archivo completo en RAM.
/// </summary>
public static class ConfiguracionES
{
    /// <summary>Tamaño del búfer por archivo abierto, en bytes (4 KiB = 1 024 enteros = 1 página).</summary>
    public static int TamanoBufer { get; set; } = 4096;
}

/// <summary>
/// Lector secuencial de un archivo de enteros (Int32 little-endian) con <b>un elemento de anticipación</b>
/// (<see cref="Actual"/>). Las mezclas necesitan comparar el elemento que sigue en cada archivo sin
/// consumirlo todavía. Solo permite acceso <b>secuencial</b>, como una cinta.
/// </summary>
public sealed class LectorEnteros : IDisposable
{
    private readonly BinaryReader _lector;
    private readonly Contadores? _contadores;
    private long _restantes;

    /// <summary>Abre <paramref name="ruta"/> y carga el primer elemento.</summary>
    public LectorEnteros(string ruta, Contadores? contadores = null)
    {
        var flujo = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read, ConfiguracionES.TamanoBufer, FileOptions.SequentialScan);
        _lector = new BinaryReader(flujo);
        _contadores = contadores;
        _restantes = flujo.Length / sizeof(int);   // se calcula una vez: evita una llamada al SO por lectura
        Avanzar();
    }

    /// <summary>Elemento actual (válido solo si <see cref="Fin"/> es <c>false</c>).</summary>
    public int Actual { get; private set; }

    /// <summary>Indica que ya no hay más elementos.</summary>
    public bool Fin { get; private set; }

    /// <summary>Lee el siguiente elemento del archivo.</summary>
    public void Avanzar()
    {
        if (_restantes == 0)
        {
            Fin = true;
            return;
        }

        _restantes--;
        Actual = _lector.ReadInt32();
        if (_contadores is not null)
        {
            _contadores.LecturasDisco++;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _lector.Dispose();
}

/// <summary>Escritor secuencial de enteros con búfer limitado; cuenta cada elemento escrito.</summary>
public sealed class EscritorEnteros : IDisposable
{
    private readonly BinaryWriter _escritor;
    private readonly Contadores? _contadores;

    /// <summary>Crea (o trunca) el archivo <paramref name="ruta"/>.</summary>
    public EscritorEnteros(string ruta, Contadores? contadores = null)
    {
        var flujo = new FileStream(ruta, FileMode.Create, FileAccess.Write, FileShare.None, ConfiguracionES.TamanoBufer);
        _escritor = new BinaryWriter(flujo);
        _contadores = contadores;
    }

    /// <summary>Elementos escritos por este escritor.</summary>
    public long Cantidad { get; private set; }

    /// <summary>Escribe un entero al final del archivo.</summary>
    public void Escribir(int valor)
    {
        _escritor.Write(valor);
        Cantidad++;
        if (_contadores is not null)
        {
            _contadores.Escrituras++;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _escritor.Dispose();
}

/// <summary>Utilidades para crear, leer y verificar archivos de enteros.</summary>
public static class ArchivoEnteros
{
    /// <summary>Escribe <paramref name="datos"/> en un archivo binario.</summary>
    public static void Guardar(string ruta, ReadOnlySpan<int> datos)
    {
        using var e = new EscritorEnteros(ruta);
        foreach (int x in datos)
        {
            e.Escribir(x);
        }
    }

    /// <summary>Lee el archivo completo (solo para verificación y pruebas, no lo usan los algoritmos).</summary>
    public static int[] Leer(string ruta)
    {
        byte[] bytes = File.ReadAllBytes(ruta);
        var datos = new int[bytes.Length / sizeof(int)];
        Buffer.BlockCopy(bytes, 0, datos, 0, datos.Length * sizeof(int));
        return datos;
    }

    /// <summary>Número de enteros en el archivo.</summary>
    public static long Contar(string ruta) => new FileInfo(ruta).Length / sizeof(int);

    /// <summary>Copia secuencial de un archivo a otro (con contadores).</summary>
    public static void Copiar(string origen, string destino, Contadores c)
    {
        using var l = new LectorEnteros(origen, c);
        using var e = new EscritorEnteros(destino, c);
        while (!l.Fin)
        {
            e.Escribir(l.Actual);
            l.Avanzar();
        }
    }
}
