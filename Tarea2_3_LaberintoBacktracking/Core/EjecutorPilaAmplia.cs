using System.Runtime.ExceptionServices;

namespace Tarea2_3_LaberintoBacktracking.Core;

/// <summary>
/// Ejecuta trabajo recursivo en un hilo dedicado con una pila de tamaño explícito.
/// <para>
/// En .NET una <see cref="StackOverflowException"/> NO se puede capturar: termina el
/// proceso. Por eso las pruebas grandes se ejecutan en un hilo cuya pila se dimensiona
/// a partir de la profundidad de peor caso estimada antes de iniciar la recursión.
/// </para>
/// </summary>
public static class EjecutorPilaAmplia
{
    /// <summary>Pila por defecto para el análisis: 256 MiB (memoria virtual, se compromete bajo demanda).</summary>
    public const int PilaPorDefectoBytes = 256 * 1024 * 1024;

    /// <summary>Máximo permitido por la API de <see cref="Thread"/> (≈ 2 GiB).</summary>
    public const long PilaMaximaBytes = int.MaxValue;

    /// <summary>Ejecuta <paramref name="trabajo"/> en un hilo con <paramref name="bytesPila"/> de pila y espera el resultado.</summary>
    public static T Ejecutar<T>(Func<T> trabajo, long bytesPila = PilaPorDefectoBytes)
    {
        ArgumentNullException.ThrowIfNull(trabajo);

        int tamaño = (int)Math.Clamp(bytesPila, 1024 * 1024, PilaMaximaBytes);
        T resultado = default!;
        ExceptionDispatchInfo? error = null;

        var hilo = new Thread(
            () =>
            {
                try
                {
                    resultado = trabajo();
                }
                catch (Exception ex)
                {
                    error = ExceptionDispatchInfo.Capture(ex);
                }
            },
            tamaño)
        {
            IsBackground = true,
            Name = "Recursion-PilaAmplia",
        };

        hilo.Start();
        hilo.Join();
        error?.Throw();
        return resultado;
    }
}
