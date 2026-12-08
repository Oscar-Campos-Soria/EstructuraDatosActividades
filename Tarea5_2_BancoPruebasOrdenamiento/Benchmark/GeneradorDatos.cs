namespace Tarea5_2_BancoPruebasOrdenamiento.Benchmark;

/// <summary>Genera los conjuntos de datos de prueba de forma determinista.</summary>
public static class GeneradorDatos
{
    /// <summary>Rango de los datos aleatorios: [−<see cref="Rango"/>, <see cref="Rango"/>].</summary>
    public const int Rango = 1_000_000;

    /// <summary>Crea un arreglo de <paramref name="n"/> enteros con la condición indicada.</summary>
    public static int[] Generar(Condicion condicion, int n, int semilla)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        var datos = new int[n];
        switch (condicion)
        {
            case Condicion.Ordenado:
                for (int i = 0; i < n; i++)
                {
                    datos[i] = i + 1;
                }

                break;

            case Condicion.Inverso:
                for (int i = 0; i < n; i++)
                {
                    datos[i] = n - i;
                }

                break;

            default:
                var rnd = new Random(semilla + n);   // misma semilla ⇒ mismo arreglo en cualquier equipo
                for (int i = 0; i < n; i++)
                {
                    datos[i] = rnd.Next(-Rango, Rango + 1);
                }

                break;
        }

        return datos;
    }
}
