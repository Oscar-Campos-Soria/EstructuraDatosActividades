# Tarea 5.2 — Banco de Pruebas de Métodos de Ordenamiento

**7 algoritmos implementados desde cero (4 internos + 3 externos sobre archivos) · TUI con Spectre.Console · Dashboard web local** · .NET 10 · C# · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 5:** Métodos de ordenamiento · **Alumno:** Oscar Uriel Campos Soria

| Internos (arreglos en RAM) | Externos (archivos binarios en disco, búfer de 4 KiB) |
|---|---|
| `BurbujaSort`: bandera de corte + frontera del último intercambio | `IntercalacionExterna`: fusión de 2 (o *k*) archivos ordenados |
| `QuickSort`: iterativo, pila explícita, mediana de tres, Hoare, corte a inserción | `MezclaDirectaExterna`: pasadas con bloques 1, 2, 4, …, 2ᵏ sobre F, F1 y F2 |
| `ShellSort`: secuencias Shell, Knuth y **Ciura** | `MezclaNaturalExterna`: distribución y fusión de rachas naturales |
| `RadixSort`: LSD base 256 con negativos (`x ^ 0x8000_0000`) | |

**No** se usa `Array.Sort`, `List.Sort` ni `OrderBy` para ordenar. `Array.Sort` se usa solo como **oráculo de verificación**.

Reporte formal: [`Reporte_Practica_5_2.md`](Reporte_Practica_5_2.md) y [`Reporte_Practica_5_2.pdf`](Reporte_Practica_5_2.pdf). Incluye portada, arquitectura, retos técnicos, tablas reales, gráficas vectoriales y el análisis contra la teoría de la [Tarea 5.1](../Tarea5_1_CuadroComparativoOrdenamiento/).

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | `Spectre.Console` 0.57.2 (se restaura solo con `dotnet build`) |
| Terminal | UTF-8, con color; ancho ≥ 120 columnas recomendado |
| Navegador (dashboard) | Cualquiera moderno. Chart.js se carga de un CDN; **sin conexión** se usa un renderizador SVG propio |
| Gráficas del reporte (opcional) | `python3-matplotlib` (`sudo dnf install python3-matplotlib`) |

## Uso

```bash
cd Tarea5_2_BancoPruebasOrdenamiento
dotnet build                                   # 0 Advertencia(s), 0 Errores (TreatWarningsAsErrors)

# 1) Interfaz TUI (menú con flechas ↑/↓ y Enter)
dotnet run -c Release

# 2) Dashboard web → abre http://localhost:5055 en el navegador
dotnet run -c Release -- --web                 # --puerto 5056 · --sin-navegador

# 3) Banco completo no interactivo (10 000 · 50 000 · 100 000 × 3 condiciones × 7 algoritmos, ~40 s)
dotnet run -c Release -- --benchmark
dotnet run -c Release -- --benchmark --rapido                       # N = 1 000 y 5 000
dotnet run -c Release -- --benchmark --externos 100000,1000000      # externos con archivos más grandes
dotnet run -c Release -- --benchmark --tamanos 20000 --bufer 512    # búfer de E/S de 512 B

# 4) Otros
dotnet run -- --pruebas      # 92 pruebas de corrección (exit code 1 si alguna falla)
dotnet run -- --demo         # ordena 20 números con cada interno y muestra los contadores
dotnet run -- --fichas       # tabla de complejidades
dotnet run -- --ayuda
```

> Usa **`-c Release`** para medir: en Debug el JIT no optimiza y los tiempos no son representativos.

### TUI (Spectre.Console)

| Opción del menú | Qué hace |
|---|---|
| ▶ Banco completo | 63 ejecuciones con **barras de progreso animadas** (`AnsiConsole.Progress`) y exportación CSV/JSON |
| ⚡ Banco rápido | N = 1 000 y 5 000 (≈ 2 s) |
| ⚙ Personalizado | `MultiSelectionPrompt` para elegir algoritmos, tamaños (hasta 1 000 000) y condiciones |
| ▤ Últimos resultados | Recarga `resultados/resultados_benchmark.json` |
| ◆ Demostración | 20 números con cada algoritmo interno + brechas de Ciura y Knuth |
| ≡ Fichas técnicas | Ω, Θ, O, espacio y estabilidad |
| ✓ Pruebas | Suite de corrección |
| ◎ Dashboard web | Levanta el servidor en el puerto 5055 hasta pulsar Enter |

Los resultados se muestran en **tablas con bordes redondeados**: por cada N y condición, el tiempo **más rápido en verde** y el **más lento en rojo**. Les siguen una tabla de operaciones y **gráficos de barras horizontales** (`BarChart`) en escala log₁₀, con el valor real en la etiqueta.

### Dashboard web (`--web`)

| Ruta | Descripción |
|---|---|
| `GET /` | Dashboard: HTML5 + CSS oscuro + Chart.js 4, incrustado en el ensamblado |
| `GET /api/algoritmos`, `GET /api/entorno` | Fichas técnicas y datos del equipo |
| `POST /api/ejecutar` | `{"tamanos":[10000,50000],"condiciones":["Aleatorio"],"algoritmos":["quicksort","radix"]}` |
| `GET /api/estado` | Progreso y resultados parciales; el navegador lo consulta cada 400 ms |
| `POST /api/cancelar` | Detiene el banco entre ejecuciones |
| `GET /api/resultados.csv` · `.json` | Descarga |

En el navegador se eligen tamaños, condiciones y algoritmos, y se ejecuta el banco **en vivo**. Se ven:

- la gráfica de **crecimiento con N**: reloj, CPU, comparaciones o escrituras, en escala **lineal o logarítmica**;
- la gráfica de **barras** por N y condición;
- una tabla ordenable con el más rápido en verde y el más lento en rojo;
- las tarjetas de **complejidad teórica**;
- los botones de descarga CSV y JSON.

El servidor solo escucha en `localhost`. Se cierra con Ctrl+C o con SIGTERM.

---

## Arquitectura

```text
Tarea5_2_BancoPruebasOrdenamiento/
├── Program.cs                          # modos: TUI | --benchmark | --web | --pruebas | --demo | --fichas
├── Algoritmos/
│   ├── Contadores.cs                   # contadores instrumentados, FichaAlgoritmo, interfaces
│   ├── Internos/   BurbujaSort.cs · QuickSort.cs · ShellSort.cs · RadixSort.cs
│   └── Externos/   ArchivoEnteros.cs (LectorEnteros/EscritorEnteros con búfer)
│                   IntercalacionExterna.cs · MezclaDirectaExterna.cs · MezclaNaturalExterna.cs
├── Benchmark/
│   ├── BancoPruebas.cs                 # plan, medición reloj/CPU, verificación, repeticiones
│   ├── Catalogo.cs · GeneradorDatos.cs · Modelos.cs · Exportador.cs
│   └── PruebasCorreccion.cs            # 92 casos límite
├── UI/       AplicacionTui.cs · VistaResultados.cs
├── Web/      ServidorDashboard.cs · wwwroot/index.html
├── resultados/                         # resultados_benchmark.csv / .json (ejecución real en Fedora)
├── diagramas/                          # clases_banco.svg + 5 gráficas SVG (matplotlib)
├── Reporte_Practica_5_2.md / .pdf
└── Tarea5_2_BancoPruebasOrdenamiento.csproj
```

**Métricas por ejecución:**

- tiempo de **reloj** (`Stopwatch`) y de **CPU** (`Process.TotalProcessorTime`);
- **comparaciones**, **escrituras**, **intercambios**, **lecturas de disco**, **pasadas** y **profundidad de pila**;
- **verificación**: la salida debe ser idéntica a la copia ordenada por el oráculo.

Las ejecuciones de menos de 50 ms se repiten hasta 5 veces y se reporta la mejor.

---

## Resultados (N = 100 000, Release, AMD Ryzen 5 3450U, Fedora 44)

| Algoritmo | Aleatorio | Ordenado | Inverso | Observación |
|---|---:|---:|---:|---|
| Burbuja | 15.81 s | 0.086 ms | 10.17 s | Θ(n²); la bandera da Ω(n) con datos ordenados |
| Quicksort | 7.28 ms | 2.10 ms | 2.18 ms | Pila máx. de 13 niveles con datos ordenados (sin desbordamiento) |
| ShellSort (Ciura) | 11.4 ms | 2.45 ms | 4.61 ms | 13 brechas |
| Radix Sort (LSD) | **1.68 ms** | **1.01 ms** | **1.02 ms** | 0 comparaciones |
| Intercalación (disco) | 5.82 ms | 5.49 ms | 5.41 ms | Una sola pasada |
| Mezcla Directa (disco) | 208 ms | 293 ms | 285 ms | Siempre 17 pasadas |
| Mezcla Natural (disco) | 206 ms | **5.39 ms** | 290 ms | 50 006 / 1 / 100 000 rachas |

Las tablas completas para 10 000, 50 000 y 100 000 están en el reporte y en `resultados/`. Para regenerar las gráficas:

```bash
python3 ../scripts/graficas/graficas_benchmark.py resultados/resultados_benchmark.json diagramas
```

---

## Evidencia (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea5_2_BancoPruebasOrdenamiento -> ./bin/Debug/net10.0/Tarea5_2_BancoPruebasOrdenamiento.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores

$ dotnet build -c Release
  Tarea5_2_BancoPruebasOrdenamiento -> ./bin/Release/net10.0/Tarea5_2_BancoPruebasOrdenamiento.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Pruebas de corrección (`dotnet run -c Release -- --pruebas`)

<details>
<summary>Ver las 92 pruebas</summary>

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

</details>

### Banco completo (`dotnet run -c Release -- --benchmark`)

<details open>
<summary>Ver salida completa (63 ejecuciones)</summary>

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

</details>

### Demostración (`dotnet run -- --demo`)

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
