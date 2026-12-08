<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 5: <b>Métodos de Ordenamiento</b></p>
<h1>Práctica 5.2 — Banco de pruebas de métodos de ordenamiento</h1>
<p class="sub">Implementación desde cero de 4 métodos internos y 3 externos (sobre archivos en disco)<br>TUI con Spectre.Console · Dashboard web local · C# / .NET 10</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · .NET SDK 10.0.400 · C# 14 · AMD Ryzen 5 3450U</td></tr>
<tr><td>Fecha</td><td>7 de diciembre de 2026</td></tr>
</table>
</div>

# Reporte de la Práctica 5.2

## Índice

1. [Objetivo y alcance](#1-objetivo-y-alcance)
2. [Arquitectura del sistema](#2-arquitectura-del-sistema)
3. [Implementación de los algoritmos](#3-implementación-de-los-algoritmos)
4. [Retos técnicos y cómo se resolvieron](#4-retos-técnicos-y-cómo-se-resolvieron)
5. [Interfaz: TUI y dashboard web](#5-interfaz-tui-y-dashboard-web)
6. [Metodología del banco de pruebas](#6-metodología-del-banco-de-pruebas)
7. [Resultados reales](#7-resultados-reales)
8. [Gráficas](#8-gráficas)
9. [Análisis: teoría (Tarea 5.1) frente a mediciones](#9-análisis-teoría-tarea-51-frente-a-mediciones)
10. [Conclusiones](#10-conclusiones)
11. [Anexos: salidas completas](#anexo-a-pruebas-de-corrección)

---

## 1. Objetivo y alcance

El objetivo es implementar **desde cero** en C# los 7 métodos de ordenamiento estudiados en la Tarea 5.1 y medirlos con un **banco de pruebas** reproducible. El banco ofrece dos interfaces: una TUI enriquecida y un dashboard web.

**Restricción cumplida:** ningún algoritmo usa `Array.Sort`, `List.Sort` ni `OrderBy`. `Array.Sort` aparece únicamente como **oráculo de verificación**: se ordena una copia para comparar el resultado.

| Requisito | Implementación | Archivo |
|---|---|---|
| Burbuja | Optimizada: bandera de corte + frontera del último intercambio | `Algoritmos/Internos/BurbujaSort.cs` |
| Quicksort sin desbordamiento con N = 100 000 ordenado | Iterativo, **pila explícita** (parte menor primero), **mediana de tres**, partición de **Hoare**, corte a inserción ≤ 16 | `Algoritmos/Internos/QuickSort.cs` |
| ShellSort (Knuth o Ciura) | Secuencias **Shell, Knuth y Ciura** seleccionables; el banco usa Ciura | `Algoritmos/Internos/ShellSort.cs` |
| Radix con negativos | LSD base 256, clave `x ^ 0x8000_0000` (desplazamiento de 2³¹) | `Algoritmos/Internos/RadixSort.cs` |
| Intercalación externa | Merge de 2 archivos y de *k* archivos, lectura secuencial con búfer | `Algoritmos/Externos/IntercalacionExterna.cs` |
| Mezcla directa externa | Pasadas con bloques 2ᵏ sobre F, F1 y F2 en disco | `Algoritmos/Externos/MezclaDirectaExterna.cs` |
| Mezcla natural externa | Detección de rachas en disco; termina cuando queda 1 racha | `Algoritmos/Externos/MezclaNaturalExterna.cs` |
| TUI (Spectre.Console) | `SelectionPrompt`, `Progress`, tablas redondeadas verde/rojo, `BarChart` | `UI/AplicacionTui.cs`, `UI/VistaResultados.cs` |
| Dashboard web en `localhost:5055` | `HttpListener` + HTML5/CSS oscuro + Chart.js (con respaldo SVG), API JSON, CSV/JSON descargables | `Web/ServidorDashboard.cs`, `Web/wwwroot/index.html` |
| Banco: 10 000 / 50 000 / 100 000 × 3 condiciones | Tamaños configurables por separado para internos y externos | `Benchmark/BancoPruebas.cs` |
| Métricas | Reloj (`Stopwatch`), CPU (`Process.TotalProcessorTime`), comparaciones, escrituras, lecturas de disco, pasadas y verificación | `Algoritmos/Contadores.cs` |
| Exportación | `resultados/resultados_benchmark.csv` y `.json` | `Benchmark/Exportador.cs` |

---

## 2. Arquitectura del sistema

<div class="hoja-h">
<h3>Diagrama de clases (generado con Graphviz)</h3>
<img src="diagramas/clases_banco.svg" alt="Diagrama de clases del banco de pruebas">
<p class="pie">Figura 1. En verde, la interfaz (TUI, web, pruebas); en azul, el núcleo del banco y los algoritmos internos; en naranja, los algoritmos externos y la E/S con búfer; en gris, los datos. Las flechas con punta hueca indican implementación de interfaz.</p>
</div>

```text
Tarea5_2_BancoPruebasOrdenamiento/
├── Program.cs                         # TUI | --benchmark | --web | --pruebas | --demo | --fichas
├── Algoritmos/
│   ├── Contadores.cs                  # Contadores, FichaAlgoritmo, IOrdenamientoInterno/Externo
│   ├── Internos/  BurbujaSort · QuickSort · ShellSort · RadixSort
│   └── Externos/  ArchivoEnteros (Lector/Escritor con búfer) · IntercalacionExterna
│                  MezclaDirectaExterna · MezclaNaturalExterna
├── Benchmark/
│   ├── Modelos.cs · Catalogo.cs · GeneradorDatos.cs
│   ├── BancoPruebas.cs                # plan, medición, verificación, repeticiones
│   ├── Exportador.cs                  # CSV / JSON
│   └── PruebasCorreccion.cs           # 92 casos límite
├── UI/       AplicacionTui.cs · VistaResultados.cs          (Spectre.Console 0.57.2)
├── Web/      ServidorDashboard.cs · wwwroot/index.html      (incrustado en el ensamblado)
├── resultados/                        # resultados_benchmark.csv / .json (salida real)
└── diagramas/                         # clases_banco + 5 gráficas SVG generadas del JSON
```

**Separación de responsabilidades:**

- Los algoritmos solo conocen `Contadores` y no saben nada de la interfaz.
- `BancoPruebas` publica el avance por medio de `IProgress<AvanceBanco>` y de un *callback* por resultado.
- La TUI convierte ese avance en barras de progreso, y el servidor web lo expone en `/api/estado` para que el navegador lo consulte cada 400 ms.
- El mismo núcleo atiende ambas interfaces sin duplicar código.

---

## 3. Implementación de los algoritmos

### 3.1 Internos

| Algoritmo | Detalles de implementación |
|---|---|
| **Burbuja** | `limite ← últimoIntercambio` en cada pasada. Si no hubo intercambios, `limite = 0` y termina: con datos ordenados hace **una** pasada de n − 1 comparaciones (99 999 con N = 100 000, verificado) |
| **Quicksort** | Pila de intervalos en `stackalloc int[64]`; se apila la partición **mayor** y se itera sobre la menor. Mediana de tres sobre a[lo], a[medio] y a[hi]. Hoare con `do…while`. Inserción para subarreglos ≤ 16 |
| **ShellSort** | `Brechas(secuencia, n)`: Shell (n/2ᵏ), Knuth (3h + 1 hasta n/3) y Ciura (1, 4, 10, 23, 57, 132, 301, 701, 1750, × 2.25). Con N = 100 000, Ciura da 13 brechas: 44842 … 4, 1 |
| **Radix LSD** | 4 pasadas de *counting sort* de un byte: histograma → prefijos → distribución estable. Alterna dos arreglos. **Omite** las pasadas en que todos comparten el dígito; por ejemplo, el byte alto de 1…100 000 es siempre 0x80 después del desplazamiento, así que con datos ordenados o inversos hace 3 pasadas en lugar de 4 |

### 3.2 Externos (sobre archivos binarios reales)

Los datos se guardan como enteros de 32 bits *little-endian* en archivos `.bin`.

- `LectorEnteros` envuelve un `FileStream` con un búfer de **4 KiB** (1 024 enteros), abierto con `FileOptions.SequentialScan`.
- Expone `Actual`/`Fin`, es decir, un elemento de **anticipación**, para que las mezclas comparen el siguiente valor sin consumirlo.
- Solo avanza hacia adelante, como una cinta.

**Ningún algoritmo externo carga el archivo completo en memoria:** su memoria es O(1) más los búferes. La única excepción es la *verificación* posterior, que lee el archivo de salida.

| Algoritmo | Archivos | Pasadas en el banco (N = 100 000) |
|---|---|---|
| Intercalación | F1 + F2 (ordenados) → SALIDA | 1 (100 000 lecturas, 100 000 escrituras) |
| Mezcla Directa | ENTRADA → F1, F2 → F → … → SALIDA | **17** = ⌈log₂ 100 000⌉ en las 3 condiciones |
| Mezcla Natural | ENTRADA → F1, F2 → F → … → SALIDA | 16 (aleatorio: 50 006 rachas) · **0** (ordenado: 1 racha) · 17 (inverso: 100 000 rachas) |

---

## 4. Retos técnicos y cómo se resolvieron

### 4.1 Evitar `StackOverflowException` en Quicksort con N = 100 000 ordenado

Con pivote fijo en un extremo y datos ordenados, la recursión alcanzaría **100 000 niveles**. Cada marco ocupa del orden de 100 bytes, lo que supera la pila de 1 MiB de un hilo secundario. En .NET esta excepción **no se puede capturar**: el proceso termina. La solución combina tres medidas:

1. **Mediana de tres:** en datos ordenados o inversos el pivote es exactamente la mediana, así que cada partición divide a la mitad.
2. **Pila explícita en lugar de recursión.** Se procesa primero la **parte menor** y se apila la mayor. Toda partición apilada mide al menos el doble que la que se está procesando, así que la profundidad es ≤ ⌈log₂ n⌉ = 17 **incluso en el peor caso teórico**.
3. **Pila de tamaño fijo** de 64 entradas en `stackalloc`: no consume el *heap* y nunca puede desbordarse.

Medición real (columna Observación de la tabla de operaciones): profundidad máxima de **13** niveles con datos ordenados e inversos, y de **9** con aleatorios. Las pruebas de corrección n.º 61 y 62 verifican explícitamente N = 100 000 ordenado e inverso con pila ≤ 17 (resultado: 13).

### 4.2 Pasadas en disco para la mezcla directa y la natural

```text
MezclaDirecta(ENTRADA → SALIDA):                    MezclaNatural(ENTRADA → SALIDA):
  fuente ← ENTRADA;  k ← 1                            fuente ← ENTRADA
  mientras k < n:                                     repetir:
     Particionar(fuente → F1, F2, k)                     r ← Distribuir(fuente → F1, F2)  // cuenta rachas
     Fusionar(F1, F2 → F, k)                             si r ≤ 1: salir                   // ya ordenado
     fuente ← F;  k ← 2k                                 Fusionar(F1, F2 → F)              // racha a racha
  mover F → SALIDA                                       fuente ← F
                                                      mover fuente → SALIDA
```

- La **primera** partición lee directamente el archivo de entrada; las siguientes leen F. Al final, F se **renombra** como salida (`File.Move`), sin copiarlo.
- En `Fusionar` de la mezcla directa se cuentan los elementos tomados de cada bloque (i < k, j < k). Así se respeta el límite de bloque aunque los valores sigan creciendo de un bloque al siguiente.
- En la mezcla natural, el fin de racha se detecta al tomar un elemento: si el siguiente valor del mismo archivo es menor, la racha terminó (`Tomar(...)` devuelve `true`). Las rachas que se "sueldan" en un archivo auxiliar se tratan de forma natural como una sola.
- Las pruebas verifican el comportamiento con un búfer de solo **16 bytes** (4 enteros), con archivos vacíos, con un elemento y con duplicados. También verifican el número exacto de pasadas: 14 para N = 10 000 en la mezcla directa, y 0 y 14 en la natural.

### 4.3 Radix Sort con enteros negativos

En complemento a dos, `-1 = 0xFFFFFFFF` quedaría como el mayor. La clave de ordenamiento es `(uint)x ^ 0x8000_0000`, que equivale a sumar 2³¹ y lleva `int.MinValue … int.MaxValue` a `0 … 2³² − 1` **conservando el orden**. Las pruebas incluyen `int.MinValue`, `int.MaxValue`, −5, −1 y 0. Los datos aleatorios del banco están en [−1 000 000, 1 000 000].

### 4.4 Medición confiable

- **`TieredCompilation=false`:** el JIT compila cada método **una sola vez** con optimización completa. Se evita que las primeras mediciones corran código de Tier-0.
- **Calentamiento:** cada algoritmo se ejecuta una vez con 2 000 elementos antes del banco, fuera del registro.
- **Fuera del cronómetro:** generar datos, copiar el arreglo, escribir el archivo de entrada, preparar F1 y F2 para la intercalación y hacer `GC.Collect()` completo antes de cada medición.
- **Repeticiones adaptativas:** si una ejecución dura menos de 50 ms se repite hasta 5 veces con datos frescos y se reporta la **mejor**. Así se filtran interrupciones del sistema operativo en las mediciones de microsegundos. Los contadores son deterministas.
- **Reloj frente a CPU:** `Stopwatch` mide el tiempo transcurrido, y `Process.TotalProcessorTime` mide el tiempo de CPU del proceso (usuario + sistema). En los externos la diferencia es **espera** de E/S y del planificador (sección 9.4).

### 4.5 Verificación automática

Cada ejecución compara la salida, sea el arreglo o el archivo leído completo, con una copia ordenada por `Array.Sort`. La igualdad elemento a elemento prueba a la vez que la salida está **ordenada** y que es una **permutación** de la entrada: no se perdieron ni duplicaron datos. **Las 63 ejecuciones del banco quedaron verificadas.**

---

## 5. Interfaz: TUI y dashboard web

### 5.1 TUI con Spectre.Console (`dotnet run`)

- **Menú navegable con flechas** (`SelectionPrompt`): banco completo, banco rápido, ejecución personalizada (`MultiSelectionPrompt` de algoritmos, tamaños y condiciones), últimos resultados, demostración, fichas técnicas, pruebas y dashboard web.
- **Barras de progreso animadas** (`AnsiConsole.Progress()`), con descripción de la ejecución en curso, porcentaje, tiempo transcurrido y *spinner*.
- **Tablas con bordes redondeados.** En cada columna (N × condición), el tiempo **más rápido va en verde** y el **más lento en rojo**. Se acompañan de una tabla de operaciones.
- **Gráficos de barras horizontales** (`BarChart`) por condición con el N mayor. La longitud de la barra es log₁₀(1 + ms), porque Burbuja tarda ~10⁴ veces más que Radix; la etiqueta muestra el valor real.
- Si la salida está redirigida (no es una terminal), las barras de progreso se sustituyen por una línea por ejecución. Así se capturaron las salidas de este reporte.

### 5.2 Dashboard web (`dotnet run -c Release -- --web` → http://localhost:5055)

| Ruta | Función |
|---|---|
| `GET /` | Interfaz HTML5 de tema oscuro, incrustada en el ensamblado como recurso |
| `GET /api/algoritmos` | Fichas técnicas (Ω, Θ, O, espacio, estabilidad) |
| `GET /api/entorno` | CPU, SO, runtime y semilla |
| `POST /api/ejecutar` | Inicia el banco en segundo plano con `{ tamanos, condiciones, algoritmos }` |
| `GET /api/estado` | Progreso y resultados parciales; el navegador lo consulta cada 400 ms para mostrar los resultados **en vivo** |
| `POST /api/cancelar` | Cancela entre ejecuciones (`CancellationToken`) |
| `GET /api/resultados.csv`, `/api/resultados.json` | Descarga de los resultados |

El navegador muestra:

- casillas para elegir tamaños (1 000 a 100 000), condiciones y algoritmos;
- barra de progreso y tarjetas KPI;
- **gráfica de crecimiento** (N contra reloj, CPU, comparaciones o escrituras, en escala **lineal o logarítmica**);
- **gráfica de barras** por N y condición;
- tabla ordenable con resaltado del más rápido y del más lento;
- tarjetas de **complejidad teórica**.

Las gráficas usan **Chart.js 4** desde un CDN. Si no hay conexión, un renderizador **SVG propio** dibuja gráficas equivalentes, de modo que el dashboard funciona sin internet.

El servidor se verificó de punta a punta con `curl`: `GET /` devolvió el HTML, `/api/algoritmos` las 7 fichas, y `POST /api/ejecutar` completó 12/12 ejecuciones en vivo. También se comprobaron el CSV descargable, la respuesta 404 para rutas desconocidas y el cierre ordenado con SIGTERM.

---

## 6. Metodología del banco de pruebas

| Parámetro | Valor |
|---|---|
| Fecha de ejecución | 2026-12-07 23:43:45 |
| Sistema operativo | Fedora Linux 44 (Forty Four) X64 |
| Procesador | AMD Ryzen 5 3450U with Radeon Vega Mobile Gfx (8 hilos lógicos) |
| Runtime / compilación | .NET 10.0.11 · Release · `TieredCompilation=false` |
| Semilla aleatoria | 2026 |
| Búfer de E/S por archivo (externos) | 4096 bytes = 1024 enteros |
| Ejecuciones | 63 (63 verificadas como ordenadas) |

| Dimensión | Valores |
|---|---|
| Tamaños (internos y externos) | 10 000, 50 000 y 100 000. Configurables por separado: `--tamanos` y `--externos 1000000` para archivos mayores |
| Condiciones iniciales | **Aleatorio** (uniforme en [−10⁶, 10⁶], semilla 2026 + N), **Ordenado** (1…N), **Inverso** (N…1) |
| Algoritmos | 7 (4 internos + 3 externos): 3 × 3 × 7 = **63 ejecuciones** |
| Métricas | Tiempo de reloj, tiempo de CPU, comparaciones, escrituras, intercambios, lecturas de disco, pasadas, profundidad de pila y verificación |
| Intercalación | Entrada: dos archivos de N/2, cada uno ordenado con el Quicksort propio **fuera del cronómetro**. Se mide solo la fusión de F1 y F2 en la salida |
| Disco | Los archivos auxiliares se escriben en `resultados/trabajo/` (Btrfs en SSD). Con N ≤ 100 000 (≤ 400 KB) el *page cache* de Linux absorbe la mayor parte de la E/S física: lo medido es el costo de las **llamadas al sistema y copias por pasada**, que es justo lo que distingue a los métodos externos |

Comando para reproducir:

```bash
cd Tarea5_2_BancoPruebasOrdenamiento
dotnet run -c Release -- --benchmark
python3 ../scripts/graficas/graficas_benchmark.py resultados/resultados_benchmark.json diagramas
```

---

## 7. Resultados reales

Tiempos de la ejecución completa (37.8 s de reloj en total), tomados de `resultados/resultados_benchmark.json`:

**N = 10 000** · tiempo de reloj / tiempo de CPU (más rápido de cada columna en **negritas**, más lento en *cursivas*)

| Algoritmo | Tipo | Aleatorio: reloj | Aleatorio: CPU | Ordenado: reloj | Ordenado: CPU | Inverso: reloj | Inverso: CPU |
|---|---|---:|---:|---:|---:|---:|---:|
| Burbuja | Interno | *119.6 ms* | 119.2 ms | **0.011 ms** | 0.014 ms | *102.8 ms* | 102.3 ms |
| Quicksort | Interno | 0.592 ms | 0.601 ms | 0.184 ms | 0.206 ms | 0.171 ms | 0.199 ms |
| ShellSort (Ciura) | Interno | 0.852 ms | 0.875 ms | 0.191 ms | 0.261 ms | 0.376 ms | 0.428 ms |
| Radix Sort (LSD) | Interno | **0.117 ms** | 0.140 ms | 0.084 ms | 0.107 ms | **0.086 ms** | 0.110 ms |
| Intercalación | Externo | 0.699 ms | 0.722 ms | 0.641 ms | 0.662 ms | 0.631 ms | 0.655 ms |
| Mezcla Directa | Externo | 22.3 ms | 18.8 ms | *26.3 ms* | 19.0 ms | 27.2 ms | 16.9 ms |
| Mezcla Natural | Externo | 19.0 ms | 17.5 ms | 0.870 ms | 0.889 ms | 27.7 ms | 20.9 ms |

**N = 50 000** · tiempo de reloj / tiempo de CPU (más rápido de cada columna en **negritas**, más lento en *cursivas*)

| Algoritmo | Tipo | Aleatorio: reloj | Aleatorio: CPU | Ordenado: reloj | Ordenado: CPU | Inverso: reloj | Inverso: CPU |
|---|---|---:|---:|---:|---:|---:|---:|
| Burbuja | Interno | *3.74 s* | 3.72 s | **0.060 ms** | 0.082 ms | *2.54 s* | 2.53 s |
| Quicksort | Interno | 3.552 ms | 3.593 ms | 1.056 ms | 1.080 ms | 1.029 ms | 1.070 ms |
| ShellSort (Ciura) | Interno | 5.288 ms | 5.293 ms | 1.148 ms | 1.163 ms | 2.164 ms | 2.172 ms |
| Radix Sort (LSD) | Interno | **0.650 ms** | 0.668 ms | 0.440 ms | 0.450 ms | **0.434 ms** | 0.448 ms |
| Intercalación | Externo | 2.946 ms | 2.996 ms | 2.869 ms | 2.869 ms | 2.787 ms | 2.828 ms |
| Mezcla Directa | Externo | 113.1 ms | 95.8 ms | *135.6 ms* | 94.5 ms | 135.7 ms | 99.5 ms |
| Mezcla Natural | Externo | 99.6 ms | 96.2 ms | 3.132 ms | 3.182 ms | 142.0 ms | 93.1 ms |

**N = 100 000** · tiempo de reloj / tiempo de CPU (más rápido de cada columna en **negritas**, más lento en *cursivas*)

| Algoritmo | Tipo | Aleatorio: reloj | Aleatorio: CPU | Ordenado: reloj | Ordenado: CPU | Inverso: reloj | Inverso: CPU |
|---|---|---:|---:|---:|---:|---:|---:|
| Burbuja | Interno | *15.81 s* | 15.75 s | **0.086 ms** | 0.125 ms | *10.17 s* | 10.12 s |
| Quicksort | Interno | 7.280 ms | 7.339 ms | 2.099 ms | 2.148 ms | 2.181 ms | 2.232 ms |
| ShellSort (Ciura) | Interno | 11.4 ms | 11.4 ms | 2.450 ms | 2.466 ms | 4.607 ms | 4.612 ms |
| Radix Sort (LSD) | Interno | **1.679 ms** | 1.709 ms | 1.014 ms | 1.033 ms | **1.023 ms** | 1.037 ms |
| Intercalación | Externo | 5.815 ms | 5.862 ms | 5.487 ms | 5.441 ms | 5.406 ms | 5.401 ms |
| Mezcla Directa | Externo | 208.4 ms | 185.2 ms | *293.1 ms* | 197.3 ms | 284.8 ms | 187.1 ms |
| Mezcla Natural | Externo | 206.0 ms | 183.4 ms | 5.392 ms | 5.370 ms | 290.2 ms | 194.6 ms |

### 7.1 Operaciones con N = 100 000

<div class="tabla-densa">

| Algoritmo | Condición | Comparaciones | Escrituras | Lecturas de disco | Pasadas | Observación |
|---|---|---:|---:|---:|---:|---|
| Burbuja | Aleatorio | 4 999 559 611 | 4 999 873 230 | — | 99342 | — |
| Burbuja | Ordenado | 99 999 | 0 | — | 1 | — |
| Burbuja | Inverso | 4 999 950 000 | 9 999 900 000 | — | 99999 | — |
| Quicksort | Aleatorio | 1 943 307 | 954 180 | — | 0 | Pila explícita máx.: 9 niveles |
| Quicksort | Ordenado | 1 424 572 | 0 | — | 0 | Pila explícita máx.: 13 niveles |
| Quicksort | Inverso | 1 424 573 | 100 004 | — | 0 | Pila explícita máx.: 13 niveles |
| ShellSort (Ciura) | Aleatorio | 2 558 640 | 2 063 073 | — | 13 | 13 brechas (Ciura) |
| ShellSort (Ciura) | Ordenado | 1 219 454 | 0 | — | 13 | 13 brechas (Ciura) |
| ShellSort (Ciura) | Inverso | 1 678 307 | 990 512 | — | 13 | 13 brechas (Ciura) |
| Radix Sort (LSD) | Aleatorio | 0 | 400 000 | — | 4 | — |
| Radix Sort (LSD) | Ordenado | 0 | 400 000 | — | 3 | — |
| Radix Sort (LSD) | Inverso | 0 | 400 000 | — | 3 | — |
| Intercalación | Aleatorio | 99 999 | 100 000 | 100 000 | 1 | F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del cronómetro) |
| Intercalación | Ordenado | 50 000 | 100 000 | 100 000 | 1 | F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del cronómetro) |
| Intercalación | Inverso | 50 000 | 100 000 | 100 000 | 1 | F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del cronómetro) |
| Mezcla Directa | Aleatorio | 1 566 363 | 3 400 000 | 3 400 000 | 17 | 17 pasadas (k = 1 … 2^16) |
| Mezcla Directa | Ordenado | 877 968 | 3 400 000 | 3 400 000 | 17 | 17 pasadas (k = 1 … 2^16) |
| Mezcla Directa | Inverso | 815 024 | 3 400 000 | 3 400 000 | 17 | 17 pasadas (k = 1 … 2^16) |
| Mezcla Natural | Aleatorio | 4 777 450 | 3 300 000 | 3 300 000 | 16 | 50,006 rachas iniciales; 16 fusiones |
| Mezcla Natural | Ordenado | 99 999 | 100 000 | 100 000 | 0 | 1 rachas iniciales; 0 fusiones |
| Mezcla Natural | Inverso | 4 307 971 | 3 500 000 | 3 500 000 | 17 | 100,000 rachas iniciales; 17 fusiones |

</div>

---

## 8. Gráficas

Todas las gráficas se generaron con **matplotlib** a partir del JSON real (`scripts/graficas/graficas_benchmark.py`). Se exportaron a **SVG con el texto como texto**, así que son vectoriales en este PDF.

<div class="figura">
<img src="diagramas/grafica_tiempo_reloj.svg" alt="Tiempo de reloj" width="100%">
<p class="pie">Figura 2. Tiempo de reloj contra N en escala log-log. La pendiente de cada recta es el exponente empírico: Burbuja tiene pendiente ≈ 2 (O(n²)); el resto, ≈ 1 (O(n log n) y O(d·n)).</p>
</div>

<div class="figura">
<img src="diagramas/grafica_tiempo_cpu.svg" alt="Tiempo de CPU" width="100%">
<p class="pie">Figura 3. Tiempo de CPU contra N. En los internos coincide con el reloj; en los externos es menor (ver la Figura 6).</p>
</div>

<div class="figura">
<img src="diagramas/grafica_comparaciones.svg" alt="Comparaciones" width="80%">
<p class="pie">Figura 4. Comparaciones con datos aleatorios. Las líneas punteadas son referencias ∝ n² y ∝ n·log₂ n, calibradas en N = 10 000: Burbuja sigue n² y Quicksort sigue n log n.</p>
</div>

<div class="figura">
<img src="diagramas/grafica_barras_nmax.svg" alt="Barras N=100000" width="100%">
<p class="pie">Figura 5. Los 7 algoritmos con N = 100 000 en las 3 condiciones (escala logarítmica).</p>
</div>

<div class="figura">
<img src="diagramas/grafica_externos_reloj_cpu.svg" alt="Externos reloj vs CPU" width="100%">
<p class="pie">Figura 6. Algoritmos externos con N = 100 000: tiempo de reloj frente a tiempo de CPU.</p>
</div>

---

## 9. Análisis: teoría (Tarea 5.1) frente a mediciones

### 9.1 Crecimiento asintótico

| Algoritmo | Teoría (promedio) | b aleatorio | b ordenado | b inverso | T(100 000) / T(10 000) aleatorio |
|---|---|:--:|:--:|:--:|:--:|
| Burbuja | n² → b = 2 | 2.12 | 0.90 | 2.00 | 132.1× |
| Quicksort | n log n → b ≈ 1.1 | 1.09 | 1.06 | 1.11 | 12.3× |
| ShellSort (Ciura) | ≈ n^1.2 | 1.13 | 1.11 | 1.09 | 13.4× |
| Radix Sort (LSD) | d·n → b = 1 | 1.16 | 1.08 | 1.07 | 14.4× |
| Intercalación | n → b = 1 | 0.92 | 0.93 | 0.93 | 8.3× |
| Mezcla Directa | n log n → b ≈ 1.1 | 0.97 | 1.05 | 1.02 | 9.3× |
| Mezcla Natural | n log r → b ≈ 1.1 | 1.04 | 0.79 | 1.02 | 10.9× |

Referencia: al pasar de N = 10 000 a 100 000 (×10), un algoritmo Θ(n) crece ×10, uno Θ(n log n) crece ×12.5 y uno Θ(n²) crece ×100.

- **Burbuja confirma Θ(n²).** Al multiplicar N por 10, el tiempo creció **×132** con datos aleatorios y la pendiente log-log fue **2.12** (2.00 con datos inversos). Las comparaciones (4 999 559 611 ≈ n²/2) coinciden exactamente con la teoría. El exceso sobre ×100 se explica porque con N = 100 000 el arreglo (400 KB) deja de caber en la caché L2 del Ryzen 5 3450U (512 KB por núcleo, compartida con el resto del proceso).
- **Quicksort y ShellSort confirman ≈ n log n:** pendientes de 1.06 a 1.13, frente al ×12.5 esperado para n log n. Quicksort hizo **1 943 307 comparaciones**, frente a las ≈ 1.98 M que predice 1.19·n·log₂ n para mediana de tres: un error menor al 2 %.
- **Radix confirma Θ(d·n):** 4 pasadas × 100 000 = 400 000 escrituras, **cero comparaciones**. El crecimiento ligeramente mayor que ×10 (pendiente 1.08–1.16) se debe a la caché: los 256 contadores caben siempre, pero los arreglos de origen y destino (2 × 400 KB) ya no caben en L2 con N = 100 000.
- **Los externos crecen casi linealmente** (pendientes de 0.92 a 1.05) a pesar de su factor log n: de 14 pasadas con N = 10 000 se pasa a 17 con N = 100 000 (solo +21 %). Además, con N pequeño domina un **costo fijo** por pasada: abrir y cerrar 3 archivos y vaciar búferes. Eso aplana la curva.

### 9.2 Efecto de la condición inicial

| Observación | Explicación (Tarea 5.1) |
|---|---|
| Burbuja con datos **ordenados**: 0.086 ms con N = 100 000 (≈ 180 000 veces más rápido que con datos aleatorios) | La **bandera de corte** da Ω(n): una sola pasada de 99 999 comparaciones y 0 intercambios |
| Burbuja con datos **inversos** (10.2 s) es **más rápida** que con aleatorios (15.8 s), aunque hace el **doble** de intercambios (10¹⁰ frente a 5·10⁹ escrituras) | Efecto de la microarquitectura: con datos inversos la comparación `a[j] > a[j+1]` es siempre verdadera y el **predictor de saltos** acierta casi siempre; con aleatorios falla ~50 % de las veces (≈ 15 ciclos cada fallo). La teoría de conteo de operaciones no captura este costo |
| Quicksort **ordenado/inverso** (2.1 ms) es 3.5 veces más rápido que aleatorio (7.3 ms) | Con mediana de tres el pivote es la mediana exacta y las particiones son perfectas. Además el predictor acierta y casi no hay intercambios (0 con datos ordenados) |
| ShellSort con datos **ordenados**: 2.4 ms frente a 11.4 ms aleatorio | Cada brecha hace una pasada lineal sin desplazamientos: Ω(n log n) con 13 brechas |
| Radix es **igual de rápido** en las tres condiciones (1.0–1.7 ms) | No es adaptativo: Θ(d·n) siempre. Solo ahorra una pasada cuando todos comparten el byte alto |
| **Mezcla Natural ordenada: 5.4 ms**, frente a 293 ms de la Mezcla Directa | La natural detecta **1 racha** y termina tras una lectura (Ω(n)). La directa hace **las 17 pasadas** aunque los datos ya estén ordenados |
| Mezcla Natural **inversa** ≈ Mezcla Directa (290 frente a 285 ms) | Con datos inversos hay r = n rachas de longitud 1: el peor caso de la natural es exactamente la mezcla directa |
| Mezcla Natural aleatoria: 16 fusiones contra 17 | r ≈ n/2 = 50 006 rachas ⇒ ⌈log₂ r⌉ = 16: ahorra exactamente una pasada, como predice la teoría |

### 9.3 Internos frente a externos

Con N = 100 000 y datos aleatorios, la Mezcla Directa en disco (208 ms) es **29 veces más lenta** que Quicksort en RAM (7.3 ms), aunque ambas son O(n log n). Cada pasada externa:

- atraviesa la pila de E/S del sistema operativo (llamadas `read`/`write` por cada bloque de 4 KiB, copias entre el *page cache* y el espacio de usuario);
- escribe todos los datos **dos veces**: 3 400 000 escrituras frente a 954 180 de Quicksort.

Aun así, sus ≈ 200 ms para ordenar 400 KB con solo **12 KiB de búferes** demuestran el punto de los métodos externos: la memoria que usan **no depende de N**. Con el parámetro `--externos 1000000` el mismo código ordena un archivo de 4 MB sin cambiar su consumo de RAM.

La **intercalación** es el método externo más barato (5.8 ms con N = 100 000) porque hace **una sola pasada** con n − 1 comparaciones como máximo (99 999 en el caso aleatorio; 50 000 con datos ordenados o inversos, porque un archivo se agota antes que el otro). Esto confirma por qué la intercalación de k vías es la fase final de todo ordenamiento externo real.

### 9.4 Reloj frente a CPU

En los algoritmos internos, el reloj y la CPU coinciden con diferencias menores al 1 %: el hilo está siempre ocupado. En las mezclas externas que hacen muchas pasadas, el reloj supera a la CPU entre un 12 % y un 52 % (por ejemplo, Mezcla Directa con datos ordenados: 293 ms de reloj frente a 197 ms de CPU). En cambio, la intercalación y la mezcla natural con datos ordenados hacen una sola pasada y su relación es ≈ 1.0. Esa diferencia es el tiempo en que el proceso está **bloqueado** esperando E/S o el *writeback* del sistema de archivos: **no se ve en la CPU, pero sí la sufre el usuario**. Esta es la razón por la que en el ordenamiento externo se mide el número de pasadas, y no las comparaciones.

### 9.5 Teoría confirmada y matices

**Confirmado:**

- Ω, Θ y O de los 7 métodos.
- Adaptatividad de Burbuja con bandera y de la Mezcla Natural.
- No adaptatividad de la Mezcla Directa y de Radix.
- Ausencia de comparaciones en Radix.
- ⌈log₂ n⌉ pasadas de la mezcla directa.
- ⌈log₂ r⌉ fusiones de la natural.
- Profundidad de pila O(log n) del Quicksort iterativo.

**Matices que la notación asintótica no muestra:**

1. Las constantes: Radix es 4.3 veces más rápido que Quicksort con el mismo N.
2. La predicción de saltos: Burbuja con datos inversos es más rápida que con aleatorios.
3. La jerarquía de memoria: los exponentes son ligeramente mayores que los teóricos cuando los datos dejan de caber en caché.
4. La E/S del sistema operativo: los externos son 30 veces más lentos que los internos con el mismo Big-O.

---

## 10. Conclusiones

1. Se implementaron los **7 métodos desde cero**: 4 internos sobre arreglos y 3 externos sobre **archivos binarios reales** con búferes de 4 KiB. Las **63 ejecuciones** del banco y los **92 casos** de la suite de pruebas quedaron verificados contra un oráculo independiente.
2. El reto de **Quicksort con N = 100 000 ordenado** se resolvió con mediana de tres + pila explícita (parte menor primero). La profundidad medida fue de 13 niveles, con cota garantizada de ⌈log₂ n⌉. La versión recursiva ingenua con pivote fijo habría terminado el proceso con `StackOverflowException`.
3. Las mediciones confirman la teoría: **Burbuja ∝ n²** (pendiente 2.12, 15.8 s con N = 100 000), **Quicksort y ShellSort ∝ n log n** (≈ 1.1), **Radix ∝ d·n** (el más rápido: 1.7 ms) y la **mezcla natural adaptativa** (5.4 ms con datos ordenados frente a 293 ms de la mezcla directa).
4. El trabajo mostró que, además del Big-O, el rendimiento real depende de la **caché**, la **predicción de saltos** y la **E/S del sistema operativo**. Por eso un banco de pruebas empírico complementa el análisis teórico.
5. La doble interfaz (**TUI con Spectre.Console** y **dashboard web**) permite ejecutar, visualizar y exportar los resultados de forma profesional. Ambas comparten el mismo núcleo `BancoPruebas` sin duplicar código.

---

## Anexo A: pruebas de corrección

`dotnet run -c Release -- --pruebas`:

<div class="tabla-densa">

```text
                                        Pruebas de corrección (oráculo: Array.Sort)                                        
╭────┬───────────────────┬────────────────────────────────────────────────────────────────┬───────────┬───────────────────╮
│ #  │ Algoritmo         │ Caso                                                           │ Resultado │ Detalle           │
├────┼───────────────────┼────────────────────────────────────────────────────────────────┼───────────┼───────────────────┤
│ 1  │ Burbuja           │ vacío                                                          │ ✔ PASA    │                   │
│ 2  │ Burbuja           │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 3  │ Burbuja           │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 4  │ Burbuja           │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 5  │ Burbuja           │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 6  │ Burbuja           │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 7  │ Burbuja           │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 8  │ Burbuja           │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 9  │ Burbuja           │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 10 │ Burbuja           │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 11 │ Quicksort         │ vacío                                                          │ ✔ PASA    │                   │
│ 12 │ Quicksort         │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 13 │ Quicksort         │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 14 │ Quicksort         │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 15 │ Quicksort         │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 16 │ Quicksort         │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 17 │ Quicksort         │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 18 │ Quicksort         │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 19 │ Quicksort         │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 20 │ Quicksort         │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 21 │ ShellSort (Ciura) │ vacío                                                          │ ✔ PASA    │                   │
│ 22 │ ShellSort (Ciura) │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 23 │ ShellSort (Ciura) │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 24 │ ShellSort (Ciura) │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 25 │ ShellSort (Ciura) │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 26 │ ShellSort (Ciura) │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 27 │ ShellSort (Ciura) │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 28 │ ShellSort (Ciura) │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 29 │ ShellSort (Ciura) │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 30 │ ShellSort (Ciura) │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 31 │ Radix Sort (LSD)  │ vacío                                                          │ ✔ PASA    │                   │
│ 32 │ Radix Sort (LSD)  │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 33 │ Radix Sort (LSD)  │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 34 │ Radix Sort (LSD)  │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 35 │ Radix Sort (LSD)  │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 36 │ Radix Sort (LSD)  │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 37 │ Radix Sort (LSD)  │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 38 │ Radix Sort (LSD)  │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 39 │ Radix Sort (LSD)  │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 40 │ Radix Sort (LSD)  │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 41 │ ShellSort (Shell) │ vacío                                                          │ ✔ PASA    │                   │
│ 42 │ ShellSort (Shell) │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 43 │ ShellSort (Shell) │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 44 │ ShellSort (Shell) │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 45 │ ShellSort (Shell) │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 46 │ ShellSort (Shell) │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 47 │ ShellSort (Shell) │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 48 │ ShellSort (Shell) │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 49 │ ShellSort (Shell) │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 50 │ ShellSort (Shell) │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 51 │ ShellSort (Knuth) │ vacío                                                          │ ✔ PASA    │                   │
│ 52 │ ShellSort (Knuth) │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 53 │ ShellSort (Knuth) │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 54 │ ShellSort (Knuth) │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 55 │ ShellSort (Knuth) │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 56 │ ShellSort (Knuth) │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 57 │ ShellSort (Knuth) │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 58 │ ShellSort (Knuth) │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 59 │ ShellSort (Knuth) │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 60 │ ShellSort (Knuth) │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 61 │ Quicksort         │ N = 100 000 ordenado: sin desbordamiento, pila ≤ ⌈log₂ n⌉ = 17 │ ✔ PASA    │ pila máx. = 13    │
│ 62 │ Quicksort         │ N = 100 000 inverso: sin desbordamiento, pila ≤ ⌈log₂ n⌉ = 17  │ ✔ PASA    │ pila máx. = 13    │
│ 63 │ Radix Sort (LSD)  │ no comparativo: 0 comparaciones                                │ ✔ PASA    │ comparaciones = 0 │
│ 64 │ Mezcla Directa    │ vacío                                                          │ ✔ PASA    │                   │
│ 65 │ Mezcla Directa    │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 66 │ Mezcla Directa    │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 67 │ Mezcla Directa    │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 68 │ Mezcla Directa    │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 69 │ Mezcla Directa    │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 70 │ Mezcla Directa    │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 71 │ Mezcla Directa    │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 72 │ Mezcla Directa    │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 73 │ Mezcla Directa    │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 74 │ Mezcla Directa    │ búfer de solo 16 bytes (4 enteros), 20 001 aleatorios          │ ✔ PASA    │                   │
│ 75 │ Mezcla Natural    │ vacío                                                          │ ✔ PASA    │                   │
│ 76 │ Mezcla Natural    │ 1 elemento                                                     │ ✔ PASA    │                   │
│ 77 │ Mezcla Natural    │ 2 elementos invertidos                                         │ ✔ PASA    │                   │
│ 78 │ Mezcla Natural    │ todos iguales (1 000)                                          │ ✔ PASA    │                   │
│ 79 │ Mezcla Natural    │ muchos duplicados (5 000 en [0, 9])                            │ ✔ PASA    │                   │
│ 80 │ Mezcla Natural    │ extremos int.MinValue/MaxValue y negativos                     │ ✔ PASA    │                   │
│ 81 │ Mezcla Natural    │ ordenado (5 000)                                               │ ✔ PASA    │                   │
│ 82 │ Mezcla Natural    │ inverso (5 000)                                                │ ✔ PASA    │                   │
│ 83 │ Mezcla Natural    │ órgano 1…n…1 (5 001)                                           │ ✔ PASA    │                   │
│ 84 │ Mezcla Natural    │ aleatorio impar (20 001)                                       │ ✔ PASA    │                   │
│ 85 │ Mezcla Natural    │ búfer de solo 16 bytes (4 enteros), 20 001 aleatorios          │ ✔ PASA    │                   │
│ 86 │ Mezcla Directa    │ pasadas = ⌈log₂ 10 000⌉ = 14 aun con datos ordenados           │ ✔ PASA    │ pasadas = 14      │
│ 87 │ Mezcla Natural    │ datos ordenados: 1 racha ⇒ 0 fusiones (Ω(n))                   │ ✔ PASA    │ fusiones = 0      │
│ 88 │ Mezcla Natural    │ inverso: 10 000 rachas ⇒ ⌈log₂ 10 000⌉ = 14 fusiones           │ ✔ PASA    │ fusiones = 14     │
│ 89 │ Intercalación     │ 2 archivos, uno vacío                                          │ ✔ PASA    │                   │
│ 90 │ Intercalación     │ 2 archivos con duplicados cruzados                             │ ✔ PASA    │                   │
│ 91 │ Intercalación     │ 2 archivos disjuntos (F1 < F2)                                 │ ✔ PASA    │                   │
│ 92 │ Intercalación     │ 3 archivos (intercalación multivía)                            │ ✔ PASA    │                   │
╰────┴───────────────────┴────────────────────────────────────────────────────────────────┴───────────┴───────────────────╯
✔ 92/92 pruebas aprobadas.
$ echo $?
0
```

</div>

## Anexo B: salida completa del banco de pruebas

`dotnet run -c Release -- --benchmark` (salida no interactiva; en una terminal se muestran barras de progreso animadas):

```text
  ____                   _       ____                          _     
 / ___|    ___    _ __  | |_    | __ )    ___   _ __     ___  | |__  
 \___ \   / _ \  | '__| | __|   |  _ \   / _ \ | '_ \   / __| | '_ \ 
  ___) | | (_) | | |    | |_    | |_) | |  __/ | | | | | (__  | | | |
 |____/   \___/  |_|     \__|   |____/   \___| |_| |_|  \___| |_| |_|
                                                                     
── Tarea 5.2 · Banco de pruebas de métodos de ordenamiento internos y externos ───────────────────────────────────────────────────────────────────────
Burbuja · Quicksort · ShellSort · Radix · Intercalación · Mezcla Directa · Mezcla Natural — .NET 10 en Fedora

╭─Entorno──────────────────────────────────────────────────────────────────────╮
│ Fecha                2026-12-07 23:43:45                                     │
│ Sistema              Fedora Linux 44 (Forty Four) X64                        │
│ CPU                  AMD Ryzen 5 3450U with Radeon Vega Mobile Gfx · 8 hilos │
│ Runtime              .NET 10.0.11 · Release                                  │
│ Semilla / búfer E/S  2026 / 4096 B                                           │
╰──────────────────────────────────────────────────────────────────────────────╯
[  1/63] Burbuja                Aleatorio  N =   10,000  reloj    119.6 ms  cpu    119.2 ms  ✔ ordenado
[  2/63] Quicksort              Aleatorio  N =   10,000  reloj    0.592 ms  cpu    0.601 ms  ✔ ordenado
[  3/63] ShellSort (Ciura)      Aleatorio  N =   10,000  reloj    0.852 ms  cpu    0.875 ms  ✔ ordenado
[  4/63] Radix Sort (LSD)       Aleatorio  N =   10,000  reloj    0.117 ms  cpu    0.140 ms  ✔ ordenado
[  5/63] Intercalación          Aleatorio  N =   10,000  reloj    0.699 ms  cpu    0.722 ms  ✔ ordenado
[  6/63] Mezcla Directa         Aleatorio  N =   10,000  reloj     22.3 ms  cpu     18.8 ms  ✔ ordenado
[  7/63] Mezcla Natural         Aleatorio  N =   10,000  reloj     19.0 ms  cpu     17.5 ms  ✔ ordenado
[  8/63] Burbuja                Ordenado   N =   10,000  reloj    0.011 ms  cpu    0.014 ms  ✔ ordenado
[  9/63] Quicksort              Ordenado   N =   10,000  reloj    0.184 ms  cpu    0.206 ms  ✔ ordenado
[ 10/63] ShellSort (Ciura)      Ordenado   N =   10,000  reloj    0.191 ms  cpu    0.261 ms  ✔ ordenado
[ 11/63] Radix Sort (LSD)       Ordenado   N =   10,000  reloj    0.084 ms  cpu    0.107 ms  ✔ ordenado
[ 12/63] Intercalación          Ordenado   N =   10,000  reloj    0.641 ms  cpu    0.662 ms  ✔ ordenado
[ 13/63] Mezcla Directa         Ordenado   N =   10,000  reloj     26.3 ms  cpu     19.0 ms  ✔ ordenado
[ 14/63] Mezcla Natural         Ordenado   N =   10,000  reloj    0.870 ms  cpu    0.889 ms  ✔ ordenado
[ 15/63] Burbuja                Inverso    N =   10,000  reloj    102.8 ms  cpu    102.3 ms  ✔ ordenado
[ 16/63] Quicksort              Inverso    N =   10,000  reloj    0.171 ms  cpu    0.199 ms  ✔ ordenado
[ 17/63] ShellSort (Ciura)      Inverso    N =   10,000  reloj    0.376 ms  cpu    0.428 ms  ✔ ordenado
[ 18/63] Radix Sort (LSD)       Inverso    N =   10,000  reloj    0.086 ms  cpu    0.110 ms  ✔ ordenado
[ 19/63] Intercalación          Inverso    N =   10,000  reloj    0.632 ms  cpu    0.655 ms  ✔ ordenado
[ 20/63] Mezcla Directa         Inverso    N =   10,000  reloj     27.2 ms  cpu     16.9 ms  ✔ ordenado
[ 21/63] Mezcla Natural         Inverso    N =   10,000  reloj     27.7 ms  cpu     20.9 ms  ✔ ordenado
[ 22/63] Burbuja                Aleatorio  N =   50,000  reloj      3.74 s  cpu      3.72 s  ✔ ordenado
[ 23/63] Quicksort              Aleatorio  N =   50,000  reloj    3.552 ms  cpu    3.593 ms  ✔ ordenado
[ 24/63] ShellSort (Ciura)      Aleatorio  N =   50,000  reloj    5.288 ms  cpu    5.293 ms  ✔ ordenado
[ 25/63] Radix Sort (LSD)       Aleatorio  N =   50,000  reloj    0.650 ms  cpu    0.668 ms  ✔ ordenado
[ 26/63] Intercalación          Aleatorio  N =   50,000  reloj    2.946 ms  cpu    2.996 ms  ✔ ordenado
[ 27/63] Mezcla Directa         Aleatorio  N =   50,000  reloj    113.1 ms  cpu     95.8 ms  ✔ ordenado
[ 28/63] Mezcla Natural         Aleatorio  N =   50,000  reloj     99.6 ms  cpu     96.2 ms  ✔ ordenado
[ 29/63] Burbuja                Ordenado   N =   50,000  reloj    0.060 ms  cpu    0.082 ms  ✔ ordenado
[ 30/63] Quicksort              Ordenado   N =   50,000  reloj    1.056 ms  cpu    1.080 ms  ✔ ordenado
[ 31/63] ShellSort (Ciura)      Ordenado   N =   50,000  reloj    1.148 ms  cpu    1.163 ms  ✔ ordenado
[ 32/63] Radix Sort (LSD)       Ordenado   N =   50,000  reloj    0.440 ms  cpu    0.450 ms  ✔ ordenado
[ 33/63] Intercalación          Ordenado   N =   50,000  reloj    2.869 ms  cpu    2.869 ms  ✔ ordenado
[ 34/63] Mezcla Directa         Ordenado   N =   50,000  reloj    135.6 ms  cpu     94.5 ms  ✔ ordenado
[ 35/63] Mezcla Natural         Ordenado   N =   50,000  reloj    3.132 ms  cpu    3.182 ms  ✔ ordenado
[ 36/63] Burbuja                Inverso    N =   50,000  reloj      2.54 s  cpu      2.53 s  ✔ ordenado
[ 37/63] Quicksort              Inverso    N =   50,000  reloj    1.029 ms  cpu    1.070 ms  ✔ ordenado
[ 38/63] ShellSort (Ciura)      Inverso    N =   50,000  reloj    2.164 ms  cpu    2.172 ms  ✔ ordenado
[ 39/63] Radix Sort (LSD)       Inverso    N =   50,000  reloj    0.434 ms  cpu    0.448 ms  ✔ ordenado
[ 40/63] Intercalación          Inverso    N =   50,000  reloj    2.787 ms  cpu    2.828 ms  ✔ ordenado
[ 41/63] Mezcla Directa         Inverso    N =   50,000  reloj    135.7 ms  cpu     99.5 ms  ✔ ordenado
[ 42/63] Mezcla Natural         Inverso    N =   50,000  reloj    142.0 ms  cpu     93.1 ms  ✔ ordenado
[ 43/63] Burbuja                Aleatorio  N =  100,000  reloj     15.81 s  cpu     15.75 s  ✔ ordenado
[ 44/63] Quicksort              Aleatorio  N =  100,000  reloj    7.280 ms  cpu    7.339 ms  ✔ ordenado
[ 45/63] ShellSort (Ciura)      Aleatorio  N =  100,000  reloj     11.4 ms  cpu     11.4 ms  ✔ ordenado
[ 46/63] Radix Sort (LSD)       Aleatorio  N =  100,000  reloj    1.679 ms  cpu    1.709 ms  ✔ ordenado
[ 47/63] Intercalación          Aleatorio  N =  100,000  reloj    5.815 ms  cpu    5.862 ms  ✔ ordenado
[ 48/63] Mezcla Directa         Aleatorio  N =  100,000  reloj    208.4 ms  cpu    185.2 ms  ✔ ordenado
[ 49/63] Mezcla Natural         Aleatorio  N =  100,000  reloj    206.0 ms  cpu    183.4 ms  ✔ ordenado
[ 50/63] Burbuja                Ordenado   N =  100,000  reloj    0.086 ms  cpu    0.125 ms  ✔ ordenado
[ 51/63] Quicksort              Ordenado   N =  100,000  reloj    2.099 ms  cpu    2.148 ms  ✔ ordenado
[ 52/63] ShellSort (Ciura)      Ordenado   N =  100,000  reloj    2.450 ms  cpu    2.466 ms  ✔ ordenado
[ 53/63] Radix Sort (LSD)       Ordenado   N =  100,000  reloj    1.014 ms  cpu    1.033 ms  ✔ ordenado
[ 54/63] Intercalación          Ordenado   N =  100,000  reloj    5.487 ms  cpu    5.441 ms  ✔ ordenado
[ 55/63] Mezcla Directa         Ordenado   N =  100,000  reloj    293.1 ms  cpu    197.3 ms  ✔ ordenado
[ 56/63] Mezcla Natural         Ordenado   N =  100,000  reloj    5.392 ms  cpu    5.370 ms  ✔ ordenado
[ 57/63] Burbuja                Inverso    N =  100,000  reloj     10.17 s  cpu     10.12 s  ✔ ordenado
[ 58/63] Quicksort              Inverso    N =  100,000  reloj    2.181 ms  cpu    2.232 ms  ✔ ordenado
[ 59/63] ShellSort (Ciura)      Inverso    N =  100,000  reloj    4.607 ms  cpu    4.612 ms  ✔ ordenado
[ 60/63] Radix Sort (LSD)       Inverso    N =  100,000  reloj    1.023 ms  cpu    1.037 ms  ✔ ordenado
[ 61/63] Intercalación          Inverso    N =  100,000  reloj    5.406 ms  cpu    5.401 ms  ✔ ordenado
[ 62/63] Mezcla Directa         Inverso    N =  100,000  reloj    284.8 ms  cpu    187.1 ms  ✔ ordenado
[ 63/63] Mezcla Natural         Inverso    N =  100,000  reloj    290.2 ms  cpu    194.6 ms  ✔ ordenado
✔ Resultados exportados: ./resultados/resultados_benchmark.csv y 
./resultados/resultados_benchmark.json
                            N = 10,000 · tiempo de reloj / tiempo de CPU                             
╭───────────────────┬─────────┬─────────────────────┬─────────────────────┬─────────────────────┬───╮
│ Algoritmo         │ Tipo    │           Aleatorio │            Ordenado │             Inverso │ ✓ │
├───────────────────┼─────────┼─────────────────────┼─────────────────────┼─────────────────────┼───┤
│ Burbuja           │ Interno │ 119.6 ms / 119.2 ms │ 0.011 ms / 0.014 ms │ 102.8 ms / 102.3 ms │ ✔ │
│ Quicksort         │ Interno │ 0.592 ms / 0.601 ms │ 0.184 ms / 0.206 ms │ 0.171 ms / 0.199 ms │ ✔ │
│ ShellSort (Ciura) │ Interno │ 0.852 ms / 0.875 ms │ 0.191 ms / 0.261 ms │ 0.376 ms / 0.428 ms │ ✔ │
│ Radix Sort (LSD)  │ Interno │ 0.117 ms / 0.140 ms │ 0.084 ms / 0.107 ms │ 0.086 ms / 0.110 ms │ ✔ │
│ Intercalación     │ Externo │ 0.699 ms / 0.722 ms │ 0.641 ms / 0.662 ms │ 0.632 ms / 0.655 ms │ ✔ │
│ Mezcla Directa    │ Externo │   22.3 ms / 18.8 ms │   26.3 ms / 19.0 ms │   27.2 ms / 16.9 ms │ ✔ │
│ Mezcla Natural    │ Externo │   19.0 ms / 17.5 ms │ 0.870 ms / 0.889 ms │   27.7 ms / 20.9 ms │ ✔ │
╰───────────────────┴─────────┴─────────────────────┴─────────────────────┴─────────────────────┴───╯
                                                               N = 10,000 · operaciones                                                               
╭───────────────────┬───────────┬───────────────┬────────────┬─────────────┬─────────┬───────────────────────────────────────────────────────────────╮
│ Algoritmo         │ Condición │ Comparaciones │ Escrituras │ Lect. disco │ Pasadas │ Observación                                                   │
├───────────────────┼───────────┼───────────────┼────────────┼─────────────┼─────────┼───────────────────────────────────────────────────────────────┤
│ Burbuja           │ Aleatorio │    49,954,518 │ 49,815,996 │           — │    9916 │                                                               │
│ Quicksort         │ Aleatorio │       147,967 │     80,572 │           — │       0 │ Pila explícita máx.: 7 niveles                                │
│ ShellSort (Ciura) │ Aleatorio │       192,151 │    153,694 │           — │      11 │ 11 brechas (Ciura)                                            │
│ Radix Sort (LSD)  │ Aleatorio │             0 │     40,000 │           — │       4 │                                                               │
│ Intercalación     │ Aleatorio │         9,998 │     10,000 │      10,000 │       1 │ F1, F2 ordenados de 5,000 y 5,000 (preparados fuera del       │
│                   │           │               │            │             │         │ cronómetro)                                                   │
│ Mezcla Directa    │ Aleatorio │       123,629 │    280,000 │     280,000 │      14 │ 14 pasadas (k = 1 … 2^13)                                     │
│ Mezcla Natural    │ Aleatorio │       390,735 │    270,000 │     270,000 │      13 │ 4,955 rachas iniciales; 13 fusiones                           │
│ Burbuja           │ Ordenado  │         9,999 │          0 │           — │       1 │                                                               │
│ Quicksort         │ Ordenado  │       113,068 │          0 │           — │       0 │ Pila explícita máx.: 10 niveles                               │
│ ShellSort (Ciura) │ Ordenado  │        94,226 │          0 │           — │      11 │ 11 brechas (Ciura)                                            │
│ Radix Sort (LSD)  │ Ordenado  │             0 │     20,000 │           — │       2 │                                                               │
│ Intercalación     │ Ordenado  │         5,000 │     10,000 │      10,000 │       1 │ F1, F2 ordenados de 5,000 y 5,000 (preparados fuera del       │
│                   │           │               │            │             │         │ cronómetro)                                                   │
│ Mezcla Directa    │ Ordenado  │        71,712 │    280,000 │     280,000 │      14 │ 14 pasadas (k = 1 … 2^13)                                     │
│ Mezcla Natural    │ Ordenado  │         9,999 │     10,000 │      10,000 │       0 │ 1 rachas iniciales; 0 fusiones                                │
│ Burbuja           │ Inverso   │    49,995,000 │ 99,990,000 │           — │    9999 │                                                               │
│ Quicksort         │ Inverso   │       113,069 │     10,004 │           — │       0 │ Pila explícita máx.: 10 niveles                               │
│ ShellSort (Ciura) │ Inverso   │       134,535 │     85,602 │           — │      11 │ 11 brechas (Ciura)                                            │
│ Radix Sort (LSD)  │ Inverso   │             0 │     20,000 │           — │       2 │                                                               │
│ Intercalación     │ Inverso   │         5,000 │     10,000 │      10,000 │       1 │ F1, F2 ordenados de 5,000 y 5,000 (preparados fuera del       │
│                   │           │               │            │             │         │ cronómetro)                                                   │
│ Mezcla Directa    │ Inverso   │        64,608 │    280,000 │     280,000 │      14 │ 14 pasadas (k = 1 … 2^13)                                     │
│ Mezcla Natural    │ Inverso   │       350,891 │    290,000 │     290,000 │      14 │ 10,000 rachas iniciales; 14 fusiones                          │
╰───────────────────┴───────────┴───────────────┴────────────┴─────────────┴─────────┴───────────────────────────────────────────────────────────────╯

                            N = 50,000 · tiempo de reloj / tiempo de CPU                             
╭───────────────────┬─────────┬─────────────────────┬─────────────────────┬─────────────────────┬───╮
│ Algoritmo         │ Tipo    │           Aleatorio │            Ordenado │             Inverso │ ✓ │
├───────────────────┼─────────┼─────────────────────┼─────────────────────┼─────────────────────┼───┤
│ Burbuja           │ Interno │     3.74 s / 3.72 s │ 0.060 ms / 0.082 ms │     2.54 s / 2.53 s │ ✔ │
│ Quicksort         │ Interno │ 3.552 ms / 3.593 ms │ 1.056 ms / 1.080 ms │ 1.029 ms / 1.070 ms │ ✔ │
│ ShellSort (Ciura) │ Interno │ 5.288 ms / 5.293 ms │ 1.148 ms / 1.163 ms │ 2.164 ms / 2.172 ms │ ✔ │
│ Radix Sort (LSD)  │ Interno │ 0.650 ms / 0.668 ms │ 0.440 ms / 0.450 ms │ 0.434 ms / 0.448 ms │ ✔ │
│ Intercalación     │ Externo │ 2.946 ms / 2.996 ms │ 2.869 ms / 2.869 ms │ 2.787 ms / 2.828 ms │ ✔ │
│ Mezcla Directa    │ Externo │  113.1 ms / 95.8 ms │  135.6 ms / 94.5 ms │  135.7 ms / 99.5 ms │ ✔ │
│ Mezcla Natural    │ Externo │   99.6 ms / 96.2 ms │ 3.132 ms / 3.182 ms │  142.0 ms / 93.1 ms │ ✔ │
╰───────────────────┴─────────┴─────────────────────┴─────────────────────┴─────────────────────┴───╯
                                                               N = 50,000 · operaciones                                                               
╭───────────────────┬───────────┬───────────────┬───────────────┬─────────────┬─────────┬────────────────────────────────────────────────────────────╮
│ Algoritmo         │ Condición │ Comparaciones │    Escrituras │ Lect. disco │ Pasadas │ Observación                                                │
├───────────────────┼───────────┼───────────────┼───────────────┼─────────────┼─────────┼────────────────────────────────────────────────────────────┤
│ Burbuja           │ Aleatorio │ 1,249,805,459 │ 1,241,881,330 │           — │   49784 │                                                            │
│ Quicksort         │ Aleatorio │       872,902 │       458,176 │           — │       0 │ Pila explícita máx.: 10 niveles                            │
│ ShellSort (Ciura) │ Aleatorio │     1,183,361 │       948,875 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Aleatorio │             0 │       200,000 │           — │       4 │                                                            │
│ Intercalación     │ Aleatorio │        49,999 │        50,000 │      50,000 │       1 │ F1, F2 ordenados de 25,000 y 25,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Aleatorio │       733,321 │     1,600,000 │   1,600,000 │      16 │ 16 pasadas (k = 1 … 2^15)                                  │
│ Mezcla Natural    │ Aleatorio │     2,240,247 │     1,550,000 │   1,550,000 │      15 │ 24,961 rachas iniciales; 15 fusiones                       │
│ Burbuja           │ Ordenado  │        49,999 │             0 │           — │       1 │                                                            │
│ Quicksort         │ Ordenado  │       662,284 │             0 │           — │       0 │ Pila explícita máx.: 12 niveles                            │
│ ShellSort (Ciura) │ Ordenado  │       569,454 │             0 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Ordenado  │             0 │       100,000 │           — │       2 │                                                            │
│ Intercalación     │ Ordenado  │        25,000 │        50,000 │      50,000 │       1 │ F1, F2 ordenados de 25,000 y 25,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Ordenado  │       413,984 │     1,600,000 │   1,600,000 │      16 │ 16 pasadas (k = 1 … 2^15)                                  │
│ Mezcla Natural    │ Ordenado  │        49,999 │        50,000 │      50,000 │       0 │ 1 rachas iniciales; 0 fusiones                             │
│ Burbuja           │ Inverso   │ 1,249,975,000 │ 2,499,950,000 │           — │   49999 │                                                            │
│ Quicksort         │ Inverso   │       662,285 │        50,004 │           — │       0 │ Pila explícita máx.: 12 niveles                            │
│ ShellSort (Ciura) │ Inverso   │       786,803 │       463,722 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Inverso   │             0 │       100,000 │           — │       2 │                                                            │
│ Intercalación     │ Inverso   │        25,000 │        50,000 │      50,000 │       1 │ F1, F2 ordenados de 25,000 y 25,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Inverso   │       382,512 │     1,600,000 │   1,600,000 │      16 │ 16 pasadas (k = 1 … 2^15)                                  │
│ Mezcla Natural    │ Inverso   │     2,028,966 │     1,650,000 │   1,650,000 │      16 │ 50,000 rachas iniciales; 16 fusiones                       │
╰───────────────────┴───────────┴───────────────┴───────────────┴─────────────┴─────────┴────────────────────────────────────────────────────────────╯

                            N = 100,000 · tiempo de reloj / tiempo de CPU                            
╭───────────────────┬─────────┬─────────────────────┬─────────────────────┬─────────────────────┬───╮
│ Algoritmo         │ Tipo    │           Aleatorio │            Ordenado │             Inverso │ ✓ │
├───────────────────┼─────────┼─────────────────────┼─────────────────────┼─────────────────────┼───┤
│ Burbuja           │ Interno │   15.81 s / 15.75 s │ 0.086 ms / 0.125 ms │   10.17 s / 10.12 s │ ✔ │
│ Quicksort         │ Interno │ 7.280 ms / 7.339 ms │ 2.099 ms / 2.148 ms │ 2.181 ms / 2.232 ms │ ✔ │
│ ShellSort (Ciura) │ Interno │   11.4 ms / 11.4 ms │ 2.450 ms / 2.466 ms │ 4.607 ms / 4.612 ms │ ✔ │
│ Radix Sort (LSD)  │ Interno │ 1.679 ms / 1.709 ms │ 1.014 ms / 1.033 ms │ 1.023 ms / 1.037 ms │ ✔ │
│ Intercalación     │ Externo │ 5.815 ms / 5.862 ms │ 5.487 ms / 5.441 ms │ 5.406 ms / 5.401 ms │ ✔ │
│ Mezcla Directa    │ Externo │ 208.4 ms / 185.2 ms │ 293.1 ms / 197.3 ms │ 284.8 ms / 187.1 ms │ ✔ │
│ Mezcla Natural    │ Externo │ 206.0 ms / 183.4 ms │ 5.392 ms / 5.370 ms │ 290.2 ms / 194.6 ms │ ✔ │
╰───────────────────┴─────────┴─────────────────────┴─────────────────────┴─────────────────────┴───╯
                                                              N = 100,000 · operaciones                                                               
╭───────────────────┬───────────┬───────────────┬───────────────┬─────────────┬─────────┬────────────────────────────────────────────────────────────╮
│ Algoritmo         │ Condición │ Comparaciones │    Escrituras │ Lect. disco │ Pasadas │ Observación                                                │
├───────────────────┼───────────┼───────────────┼───────────────┼─────────────┼─────────┼────────────────────────────────────────────────────────────┤
│ Burbuja           │ Aleatorio │ 4,999,559,611 │ 4,999,873,230 │           — │   99342 │                                                            │
│ Quicksort         │ Aleatorio │     1,943,307 │       954,180 │           — │       0 │ Pila explícita máx.: 9 niveles                             │
│ ShellSort (Ciura) │ Aleatorio │     2,558,640 │     2,063,073 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Aleatorio │             0 │       400,000 │           — │       4 │                                                            │
│ Intercalación     │ Aleatorio │        99,999 │       100,000 │     100,000 │       1 │ F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Aleatorio │     1,566,363 │     3,400,000 │   3,400,000 │      17 │ 17 pasadas (k = 1 … 2^16)                                  │
│ Mezcla Natural    │ Aleatorio │     4,777,450 │     3,300,000 │   3,300,000 │      16 │ 50,006 rachas iniciales; 16 fusiones                       │
│ Burbuja           │ Ordenado  │        99,999 │             0 │           — │       1 │                                                            │
│ Quicksort         │ Ordenado  │     1,424,572 │             0 │           — │       0 │ Pila explícita máx.: 13 niveles                            │
│ ShellSort (Ciura) │ Ordenado  │     1,219,454 │             0 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Ordenado  │             0 │       400,000 │           — │       3 │                                                            │
│ Intercalación     │ Ordenado  │        50,000 │       100,000 │     100,000 │       1 │ F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Ordenado  │       877,968 │     3,400,000 │   3,400,000 │      17 │ 17 pasadas (k = 1 … 2^16)                                  │
│ Mezcla Natural    │ Ordenado  │        99,999 │       100,000 │     100,000 │       0 │ 1 rachas iniciales; 0 fusiones                             │
│ Burbuja           │ Inverso   │ 4,999,950,000 │ 9,999,900,000 │           — │   99999 │                                                            │
│ Quicksort         │ Inverso   │     1,424,573 │       100,004 │           — │       0 │ Pila explícita máx.: 13 niveles                            │
│ ShellSort (Ciura) │ Inverso   │     1,678,307 │       990,512 │           — │      13 │ 13 brechas (Ciura)                                         │
│ Radix Sort (LSD)  │ Inverso   │             0 │       400,000 │           — │       3 │                                                            │
│ Intercalación     │ Inverso   │        50,000 │       100,000 │     100,000 │       1 │ F1, F2 ordenados de 50,000 y 50,000 (preparados fuera del  │
│                   │           │               │               │             │         │ cronómetro)                                                │
│ Mezcla Directa    │ Inverso   │       815,024 │     3,400,000 │   3,400,000 │      17 │ 17 pasadas (k = 1 … 2^16)                                  │
│ Mezcla Natural    │ Inverso   │     4,307,971 │     3,500,000 │   3,500,000 │      17 │ 100,000 rachas iniciales; 17 fusiones                      │
╰───────────────────┴───────────┴───────────────┴───────────────┴─────────────┴─────────┴────────────────────────────────────────────────────────────╯

╭────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│                                      Tiempo de reloj · N = 100,000 · Aleatorio (barra en escala log₁₀)         │
│ Radix Sort (LSD) · 1.679 ms  ████████                                                                          │
│    Intercalación · 5.815 ms  ████████████████                                                                  │
│        Quicksort · 7.280 ms  █████████████████                                                                 │
│ ShellSort (Ciura) · 11.4 ms  █████████████████████                                                             │
│   Mezcla Natural · 206.0 ms  ████████████████████████████████████████████                                      │
│   Mezcla Directa · 208.4 ms  ████████████████████████████████████████████                                      │
│           Burbuja · 15.81 s  █████████████████████████████████████████████████████████████████████████████████ │
╰────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
╭────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│                                       Tiempo de reloj · N = 100,000 · Ordenado (barra en escala log₁₀)         │
│           Burbuja · 0.086 ms  █                                                                                │
│  Radix Sort (LSD) · 1.014 ms  █████████                                                                        │
│         Quicksort · 2.099 ms  ███████████████                                                                  │
│ ShellSort (Ciura) · 2.450 ms  █████████████████                                                                │
│    Mezcla Natural · 5.392 ms  ██████████████████████████                                                       │
│     Intercalación · 5.487 ms  ██████████████████████████                                                       │
│    Mezcla Directa · 293.1 ms  ████████████████████████████████████████████████████████████████████████████████ │
╰────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
╭────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│                                       Tiempo de reloj · N = 100,000 · Inverso (barra en escala log₁₀)          │
│  Radix Sort (LSD) · 1.023 ms  ██████                                                                           │
│         Quicksort · 2.181 ms  ██████████                                                                       │
│ ShellSort (Ciura) · 4.607 ms  ██████████████                                                                   │
│     Intercalación · 5.406 ms  ████████████████                                                                 │
│    Mezcla Directa · 284.8 ms  █████████████████████████████████████████████████                                │
│    Mezcla Natural · 290.2 ms  █████████████████████████████████████████████████                                │
│            Burbuja · 10.17 s  ████████████████████████████████████████████████████████████████████████████████ │
╰────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯

real	0m37.778s
user	0m36.560s
sys	0m0.919s
```

## Anexo C: demostración y fichas técnicas

`dotnet run -- --demo`:

```text
Entrada: 57 -69 -51 78 -1 -18 -78 96 -85 -1 42 97 63 -4 -3 28 -25 0 -29 98
╭───────────────────┬───────────────────────────────────────────────────────────────────┬───────┬───────┬─────────╮
│ Algoritmo         │ Salida                                                            │ Comp. │ Escr. │ Pasadas │
├───────────────────┼───────────────────────────────────────────────────────────────────┼───────┼───────┼─────────┤
│ Burbuja           │ -85 -78 -69 -51 -29 -25 -18 -4 -3 -1 -1 0 28 42 57 63 78 96 97 98 │   166 │   170 │      15 │
│ Quicksort         │ -85 -78 -69 -51 -29 -25 -18 -4 -3 -1 -1 0 28 42 57 63 78 96 97 98 │    79 │    65 │       0 │
│ ShellSort (Ciura) │ -85 -78 -69 -51 -29 -25 -18 -4 -3 -1 -1 0 28 42 57 63 78 96 97 98 │    78 │    62 │       3 │
│ Radix Sort (LSD)  │ -85 -78 -69 -51 -29 -25 -18 -4 -3 -1 -1 0 28 42 57 63 78 96 97 98 │     0 │    80 │       4 │
╰───────────────────┴───────────────────────────────────────────────────────────────────┴───────┴───────┴─────────╯
Brechas de ShellSort (Ciura) para n = 100 000: 44842, 19930, 8858, 3937, 1750, 701, 301, 132, 57, 23, 10, 4, 1
Brechas de Knuth para n = 100 000: 29524, 9841, 3280, 1093, 364, 121, 40, 13, 4, 1
```

`dotnet run -- --fichas`:

```text
                                                                   Fichas técnicas                                                                    
╭────────────────┬───────────────────┬─────────┬───────────────────┬────────────┬───────────────────┬───────────────────┬──────────────────┬─────────╮
│ Id             │ Algoritmo         │ Tipo    │ Estrategia        │ Mejor Ω    │ Promedio Θ        │ Peor O            │ Espacio          │ Estable │
├────────────────┼───────────────────┼─────────┼───────────────────┼────────────┼───────────────────┼───────────────────┼──────────────────┼─────────┤
│ burbuja        │ Burbuja           │ Interno │ Intercambio       │ Ω(n)       │ Θ(n²)             │ O(n²)             │ O(1)             │ Sí      │
│                │                   │         │ (comparación de   │            │                   │                   │                  │         │
│                │                   │         │ adyacentes)       │            │                   │                   │                  │         │
│ quicksort      │ Quicksort         │ Interno │ Divide y vencerás │ Ω(n log n) │ Θ(n log n)        │ O(n²)             │ O(log n)         │ No      │
│                │                   │         │ (partición)       │            │                   │                   │                  │         │
│ shellsort      │ ShellSort (Ciura) │ Interno │ Inserción con     │ Ω(n log n) │ ≈ Θ(n^1.2)        │ no demostrado (≤  │ O(1)             │ No      │
│                │                   │         │ brechas           │            │ (empírico)        │ O(n^1.5) obs.)    │                  │         │
│                │                   │         │ decrecientes      │            │                   │                   │                  │         │
│ radix          │ Radix Sort (LSD)  │ Interno │ Distribución por  │ Ω(d·n)     │ Θ(d·n)            │ O(d·n)            │ O(n + b)         │ Sí      │
│                │                   │         │ dígitos (no       │            │                   │                   │                  │         │
│                │                   │         │ comparativo)      │            │                   │                   │                  │         │
│ intercalacion  │ Intercalación     │ Externo │ Mezcla de         │ Ω(n)       │ Θ(n)              │ O(n)              │ O(k) + búferes   │ Sí      │
│                │                   │         │ archivos          │            │                   │                   │                  │         │
│                │                   │         │ ordenados (merge) │            │                   │                   │                  │         │
│ mezcla-directa │ Mezcla Directa    │ Externo │ Mezcla de         │ Ω(n log n) │ Θ(n log n)        │ O(n log n)        │ O(1) + 3         │ Sí      │
│                │                   │         │ secuencias de     │            │                   │                   │ archivos         │         │
│                │                   │         │ longitud 2ᵏ       │            │                   │                   │                  │         │
│ mezcla-natural │ Mezcla Natural    │ Externo │ Mezcla de rachas  │ Ω(n)       │ Θ(n log r)        │ O(n log n)        │ O(1) + 3         │ No      │
│                │                   │         │ naturales (runs)  │            │                   │                   │ archivos         │         │
╰────────────────┴───────────────────┴─────────┴───────────────────┴────────────┴───────────────────┴───────────────────┴──────────────────┴─────────╯
```
