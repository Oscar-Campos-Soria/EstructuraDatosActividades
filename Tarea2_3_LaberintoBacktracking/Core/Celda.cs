namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>
/// Estado de cada celda de la cuadrícula. Se usa <c>byte</c> como tipo subyacente
/// para que un laberinto de 2001x2001 ocupe ~4 MB en el heap.
/// </summary>
public enum Celda : byte
{
    /// <summary>Muro infranqueable.</summary>
    Muro = 0,

    /// <summary>Pasillo transitable aún no explorado por el solucionador.</summary>
    Libre = 1,

    /// <summary>Celda que forma parte de la ruta activa (marco vivo en el Call Stack).</summary>
    RutaActiva = 2,

    /// <summary>Celda visitada y descartada por backtracking (callejón sin salida).</summary>
    Descartada = 3,

    /// <summary>Celda que pertenece a la ruta solución final.</summary>
    Solucion = 4,
}
