namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>Tipo de evento emitido por el solucionador hacia el observador (animación).</summary>
public enum TipoPaso : byte
{
    /// <summary>La recursión avanzó a una celda nueva (push de un marco útil).</summary>
    Avance,

    /// <summary>Ninguna rama llevó a la salida: se desmarca la celda (backtrack / pop).</summary>
    Retroceso,

    /// <summary>La celda se confirma como parte de la ruta solución (desenrollado exitoso).</summary>
    Solucion,
}

/// <summary>Instantánea inmutable de un paso de la recursión.</summary>
/// <param name="Tipo">Tipo de evento.</param>
/// <param name="Fila">Fila de la celda involucrada.</param>
/// <param name="Columna">Columna de la celda involucrada.</param>
/// <param name="Profundidad">Profundidad del Call Stack en el momento del evento.</param>
public readonly record struct EventoPaso(TipoPaso Tipo, int Fila, int Columna, int Profundidad);
