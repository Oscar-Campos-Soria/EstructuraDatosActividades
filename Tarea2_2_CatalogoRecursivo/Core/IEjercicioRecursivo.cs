namespace Tarea2_2_CatalogoRecursivo.Core;

/// <summary>
/// Complejidad teórica de un algoritmo expresada en notación Big-O.
/// </summary>
/// <param name="Temporal">Crecimiento del tiempo de ejecución respecto a la entrada.</param>
/// <param name="Espacial">Memoria adicional requerida (incluye el Call Stack en la versión recursiva).</param>
public readonly record struct Complejidad(string Temporal, string Espacial)
{
    /// <inheritdoc />
    public override string ToString() => $"T: {Temporal} · E: {Espacial}";
}

/// <summary>
/// Contrato común de los ejercicios del catálogo. Describe el algoritmo para que la
/// interfaz de usuario pueda presentarlo sin conocer su implementación concreta.
/// </summary>
public interface IEjercicioRecursivo
{
    /// <summary>Nombre corto del ejercicio.</summary>
    string Nombre { get; }

    /// <summary>Definición matemática o descripción del problema.</summary>
    string Descripcion { get; }

    /// <summary>Descripción textual del CASO BASE (condición de salida).</summary>
    string CasoBase { get; }

    /// <summary>Descripción textual del CASO RECURSIVO (reducción del problema).</summary>
    string CasoRecursivo { get; }

    /// <summary>Complejidad teórica de la versión recursiva.</summary>
    Complejidad ComplejidadRecursiva { get; }

    /// <summary>Complejidad teórica de la versión iterativa.</summary>
    Complejidad ComplejidadIterativa { get; }
}
