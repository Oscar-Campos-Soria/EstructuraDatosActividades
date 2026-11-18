# Tarea 2.3 — Casos Recursivos y Análisis de Profundidad de Llamada

**Generación y resolución de laberintos con backtracking recursivo** · .NET 10 · C# · Spectre.Console · Linux (Fedora)

Aplicación TUI que:

1. **Genera** laberintos perfectos N×M con el algoritmo *Recursive Backtracker* (DFS aleatorizado, semilla reproducible).
2. **Resuelve** el laberinto con *backtracking* recursivo desde la entrada `(1,1)` hasta la salida `(N-2, M-2)`.
3. **Instrumenta** cada llamada recursiva: profundidad del Call Stack, invocaciones, retrocesos, tiempo, memoria de heap y tamaño real de cada marco de pila.
4. **Analiza** el comportamiento conforme crece el problema (tabla, gráficas de barras, regresión log-log y umbral de `StackOverflowException`).
5. **Anima** en vivo la recursión: avance (push), retroceso (pop) y desenrollado de la ruta solución.

---

## Índice

- [Requisitos](#requisitos)
- [Uso](#uso)
- [Arquitectura](#arquitectura)
- [El algoritmo de generación](#el-algoritmo-de-generación-recursive-backtracker)
- [El algoritmo de resolución (backtracking)](#el-algoritmo-de-resolución-backtracking)
- [Telemetría y medición](#telemetría-y-medición)
- [Complejidad Big-O](#complejidad-big-o)
- [Profundidad de pila y riesgo de StackOverflowException](#profundidad-de-pila-y-riesgo-de-stackoverflowexception)
- [Resultados de referencia](#resultados-de-referencia)
- [Validación](#validación)

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 |
| Spectre.Console | 0.57.2 (`dotnet add package Spectre.Console`) |
| Terminal | UTF-8 con color de 24 bits / 256 colores; ancho ≥ 80 columnas (≥ 100 recomendado para la animación) |

## Uso

```bash
dotnet build                          # Debug
dotnet build -c Release               # Release (recomendado para medir)

dotnet run                            # Menú interactivo
dotnet run -c Release -- --analisis   # Estudio multi-profundidad directo (+ CSV)
dotnet run -c Release -- --demo       # Animación 15x15 + estudio completo (no interactivo, para video)
dotnet run -c Release -- --estres 1001 1001 42   # Prueba de estrés no interactiva: N [M] [semilla]
dotnet run -- --ayuda
```

### Menú interactivo

| Opción | Descripción |
|---|---|
| 1. Resolver y animar | Elige tamaño (15×15, 21×21, 31×31 o personalizado ≤ 41), velocidad (5/25/80 ms o personalizada) y semilla (0 = aleatoria). |
| 2. Estudio de profundidades | Ejecuta `AnalizadorProfundidad` sobre 11, 21, 31, 51, 71 y 91 con 5 semillas × 5 repeticiones. |
| 3. Prueba de estrés | Dimensiones arbitrarias hasta 2001×2001 y semilla. Dimensiona la pila antes de recursar. |
| 4. Salir | — |

El modo `--analisis` exporta además `resultados/analisis_profundidad.csv` (cultura invariante) para graficar en el reporte PDF.

### Leyenda visual

Cada celda ocupa **dos columnas** de terminal para que el laberinto se vea cuadrado.

| Símbolo | Significado |
|---|---|
| `██` gris azulado | Muro |
| `  ` | Pasillo sin explorar |
| `▒▒` naranja | Ruta activa: celdas cuyo marco sigue vivo en el Call Stack |
| `··` amarillo tenue | Celda descartada por backtracking (callejón sin salida) |
| `██` verde brillante | Ruta solución final |
| `██` azul / rojo | Cabeza de la recursión: avance (push) / retroceso (pop) |
| `EE` / `SS` | Entrada / Salida |

---

## Arquitectura

```
Tarea2_3_LaberintoBacktracking/
├── Program.cs                         # Punto de entrada y parseo de flags
├── Core/                              # Dominio y algoritmos (sin dependencia de UI)
│   ├── Celda.cs                       # enum : byte  { Muro, Libre, RutaActiva, Descartada, Solucion }
│   ├── Laberinto.cs                   # Cuadrícula plana fila-mayor, entrada/salida, clonación
│   ├── EventoPaso.cs                  # Evento (Avance/Retroceso/Solucion) para el observador
│   ├── GeneradorLaberinto.cs          # Recursive Backtracker (DFS aleatorizado)
│   ├── SolucionadorBacktracking.cs    # Backtracking recursivo con casos base documentados
│   └── EjecutorPilaAmplia.cs          # Hilo dedicado con pila de tamaño explícito
├── Metricas/
│   ├── TelemetriaRecursion.cs         # Profundidad, llamadas, retrocesos, Stopwatch, GC, sonda de pila
│   └── AnalizadorProfundidad.cs       # Estudio multi-tamaño, regresión log-log, umbrales, CSV
└── UI/                                # Spectre.Console
    ├── RenderizadorLaberinto.cs       # Laberinto → Markup (agrupa corridas por estilo)
    ├── AnimadorLaberinto.cs           # LiveDisplay en tiempo real
    ├── VistaTelemetria.cs             # Tabla Generador vs. Solucionador
    ├── VistaAnalisis.cs               # Tablas, BarCharts, umbrales y diagnóstico automático
    ├── PruebaEstres.cs                # Estrés con pila dimensionada + tabla de riesgo
    └── MenuPrincipal.cs               # Menú, --demo
```

**Principios de diseño**

- `Core` no conoce la UI: el solucionador expone un `Action<EventoPaso>?` opcional (patrón observador). Sin observador no hay ningún costo adicional.
- La telemetría **pausa** reloj y contador de asignaciones mientras corre el observador; el render nunca contamina las métricas.
- Cero asignaciones en el heap durante la recursión: la cuadrícula es un `Celda[]` plano de bytes y el generador baraja direcciones con `stackalloc`. Todo el espacio auxiliar vive en la pila, lo que hace la medición de profundidad directamente interpretable.
- Las ejecuciones grandes corren en `EjecutorPilaAmplia` (hilo con pila de 256 MiB o calculada), porque en .NET una `StackOverflowException` **no se puede capturar**.

### Configuración del proyecto

```xml
<TieredCompilation>false</TieredCompilation>   <!-- JIT único y totalmente optimizado: mediciones estables -->
<TieredPGO>false</TieredPGO>
<AllowUnsafeBlocks>true</AllowUnsafeBlocks>    <!-- sonda &local para medir el tamaño real del marco -->
```

Con *Tiered Compilation* activada, un método se compila primero en Tier-0 (sin optimizar), luego puede pasar por OSR y finalmente re-JIT a Tier-1; las primeras mediciones serían mucho más lentas y ruidosas. Desactivarla obliga a una única compilación optimizada, que además se realiza en un **calentamiento** previo fuera del cronómetro.

---

## El algoritmo de generación (Recursive Backtracker)

La cuadrícula inicia llena de muros. Las celdas de coordenadas impares son **nodos**; las pares son muros o conexiones. Partiendo de `(1,1)`:

```text
Tallar(f, c):
    marcar (f,c) como pasillo
    para cada dirección d en orden aleatorio (Fisher–Yates con Random(semilla)):
        (vf, vc) ← (f, c) + 2·d
        si (vf, vc) está dentro del borde y sigue siendo muro:      ← CASO RECURSIVO
            derribar el muro intermedio (f, c) + d
            Tallar(vf, vc)
    # CASO BASE: ningún vecino sin visitar → el bucle termina y se retorna (backtrack)
```

- **Caso base:** el nodo no tiene vecinos a distancia 2 sin visitar; la función retorna y el DFS retrocede.
- **Caso recursivo:** existe un vecino sin visitar; se talla la conexión y se recursa. Cada llamada reduce en uno los nodos sin visitar ⇒ terminación garantizada.
- El resultado es un **árbol de expansión** (laberinto perfecto): existe exactamente un camino entre cualquier par de celdas.
- `Random(semilla)` es determinista: la misma semilla reproduce exactamente el mismo laberinto.

## El algoritmo de resolución (Backtracking)

Orden de exploración fijo: **Abajo → Derecha → Arriba → Izquierda**.

```text
Explorar(f, c):
    CASO BASE 1 (Éxito):   (f,c) == salida            → marcar Solucion, retornar true
    CASO BASE 2 (Poda):    fuera de límites, muro o ya visitada → retornar false
    CASO RECURSIVO:
        marcar (f,c) como RutaActiva                  (decisión tentativa: push)
        para d en [Abajo, Derecha, Arriba, Izquierda]:
            si Explorar((f,c)+d):                     (subproblema)
                marcar (f,c) como Solucion            (desenrollado exitoso)
                retornar true
        marcar (f,c) como Descartada                  (BACKTRACK: deshacer la decisión)
        retornar false                                (pop: el padre prueba otra dirección)
```

Los tres casos están documentados con bloques de comentario en `Core/SolucionadorBacktracking.cs`.

Estados de una celda durante la ejecución:

```text
Libre ──push──▶ RutaActiva ──hijo devuelve true──▶ Solucion
                     │
                     └──todas las ramas fallan──▶ Descartada (backtrack)
```

Una celda `Descartada` no vuelve a explorarse (caso base 2): en un laberinto perfecto no puede formar parte de la ruta, y esto garantiza tiempo lineal.

---

## Telemetría y medición

`Metricas/TelemetriaRecursion.cs`

| Métrica | Cómo se obtiene |
|---|---|
| `ProfundidadActual` | `++` en `Entrar()`, `--` en `Salir()` (en cada `return`) |
| `ProfundidadMaximaAlcanzada` | Máximo de `ProfundidadActual` (pico de marcos simultáneos) |
| `TotalLlamadasRecursivas` | Todas las invocaciones, incluidas las podadas por el caso base 2 |
| `TotalRetrocesos` | Celdas marcadas `Descartada` (callejones sin salida) |
| `LongitudRutaSolucion` | Celdas confirmadas durante el desenrollado exitoso |
| `Ticks` / `TiempoMicrosegundos` | `Stopwatch` (en Linux: 1 tick = 1 ns) |
| `MemoriaAsignadaBytes` | Δ `GC.GetAllocatedBytesForCurrentThread()` menos lo asignado durante pausas |
| `BytesPorMarcoMedido` | \|&sonda(prof. 1) − &sonda(prof. 2)\|: tamaño real del marco nativo generado por el JIT |
| `EstimacionPilaBytes` | `ProfundidadMaximaAlcanzada × BytesPorMarco` |

**Medición del marco de pila.** Cada invocación de `Explorar`/`Tallar` toma la dirección de una variable local (`byte sonda; &sonda`). La pila crece hacia direcciones menores, así que la distancia entre la sonda del nivel 1 y la del nivel 2 es exactamente un marco del método recursivo (argumentos, locales, registros salvados y dirección de retorno). En x64 con .NET 10 se midieron **144 B** (solucionador) y **128 B** (generador).

**Protocolo del estudio (`AnalizadorProfundidad`).**

1. Calentamiento JIT (3 laberintos 21×21) fuera de la medición.
2. Para cada tamaño (11, 21, 31, 51, 71, 91) y cada semilla (7, 42, 1337, 2024, 31415): generar, resolver 5 veces y conservar el **mejor** tiempo (filtra interrupciones del SO).
3. Promediar las 5 semillas por tamaño.
4. Regresión lineal de `ln(métrica)` sobre `ln(V)` → exponente empírico (≈ 1 ⇒ lineal).
5. Calcular umbrales de desbordamiento para pilas de 1 MiB, 1.5 MiB, `ulimit -s` (leído de `/proc/self/limits`) y 256 MiB.

---

## Complejidad Big-O

Sea **V** el número de celdas transitables (≈ N·M/2) y **C = ((N−1)/2)·((M−1)/2)** el número de nodos del generador (V = 2C − 1 en un laberinto perfecto).

| Algoritmo | Tiempo | Pila (peor caso) | Heap auxiliar |
|---|---|---|---|
| Generador (Recursive Backtracker) | Θ(C) = Θ(N·M) | O(C) | O(1) (`stackalloc`) |
| Solucionador (backtracking) | O(V) = O(N·M) | O(V) | O(1) |
| Cuadrícula | — | — | Θ(N·M) bytes |

**Tiempo del solucionador.** Cada celda pasa de `Libre` a otro estado **una sola vez**; solo en ese momento genera ≤ 4 llamadas hijas. Las demás llamadas terminan en O(1) en el caso base 2. Total de invocaciones ≤ 4V + 1 ⇒ **O(V)**. En función del lado de un laberinto cuadrado, O(N²).

**Pila.** La profundidad es la longitud del camino DFS activo. En un árbol, el peor caso es un pasillo serpenteante que apila ~V marcos ⇒ **O(V)**. Aunque se exploren 4 direcciones, no hay explosión exponencial (como en el backtracking general 4^L) porque las celdas visitadas nunca se desmarcan a `Libre`.

---

## Profundidad de pila y riesgo de StackOverflowException

```text
profundidad_límite = tamaño_de_pila / bytes_por_marco
solucionador:  V ≈ N²/2        ⇒ N_crítico ≈ √(2 · profundidad_límite)
generador:     C = ((N−1)/2)²  ⇒ N_crítico ≈ 2·√(profundidad_límite) + 1
```

| Pila | Prof. límite solucionador (144 B) | N crítico (peor caso) | Prof. límite generador (128 B) | N crítico generador |
|---|---:|---:|---:|---:|
| 1 MiB (Windows) | 7 281 | 121×121 | 8 192 | 183×183 |
| 1.5 MiB (hilo secundario .NET Linux) | 10 922 | 149×149 | 12 288 | 223×223 |
| 8 MiB (hilo principal, `ulimit -s`) | 58 254 | 343×343 | 65 536 | 513×513 |
| 256 MiB (hilo dedicado) | 1 864 135 | 1 931×1 931 | 2 097 152 | 2 899×2 899 |

Son cotas de **peor caso**: un laberinto real suele usar solo 35–70 % de V. Aun así, la prueba de estrés `1001×1001` alcanzó **108 297 marcos (14.9 MiB)** en el solucionador: desbordaría la pila de 8 MiB del hilo principal. Esta aplicación la ejecuta sin problema porque `PruebaEstres` calcula la pila de peor caso antes de recursar y crea un hilo con el doble de ese tamaño.

**Mitigaciones:** hilo con pila amplia (usado aquí), versión iterativa con `Stack<T>` explícita en el heap, o limitar el tamaño de entrada.

---

## Resultados de referencia

Fedora 44, x64, .NET 10.0, Release, `TieredCompilation=false` (`dotnet run -c Release -- --analisis`):

| Tamaño | V | Llamadas | Llam./V | Prof. máx | Prof./V | Retrocesos | Ruta | Tiempo (µs) | Heap | Pila est. | Prof. gen. |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 11×11 | 49 | 72 | 1.47 | 34 | 0.69 | 1 | 34 | 1.6 | 0 B | 4.8 KiB | 21 |
| 21×21 | 199 | 223 | 1.12 | 99 | 0.50 | 3 | 99 | 4.7 | 0 B | 13.9 KiB | 69 |
| 31×31 | 449 | 366 | 0.81 | 158 | 0.35 | 6 | 158 | 7.9 | 0 B | 22.2 KiB | 144 |
| 51×51 | 1 249 | 1 698 | 1.36 | 571 | 0.46 | 92 | 571 | 37.0 | 0 B | 80.2 KiB | 350 |
| 71×71 | 2 449 | 3 282 | 1.34 | 1 046 | 0.43 | 200 | 1 046 | 71.5 | 0 B | 147.1 KiB | 593 |
| 91×91 | 4 049 | 4 579 | 1.13 | 1 479 | 0.37 | 263 | 1 479 | 98.6 | 0 B | 208.0 KiB | 1 022 |

Exponentes empíricos contra V: llamadas ≈ 0.99, tiempo ≈ 0.98 (R² ≈ 0.99), profundidad ≈ 0.89 ⇒ **comportamiento lineal, O(V)**. Los tiempos varían según la máquina; los conteos son deterministas para las mismas semillas.

> La profundidad máxima coincide con la longitud de la ruta en estas semillas: con el orden Abajo→Derecha la exploración se orienta hacia la esquina de salida, y el pico de la pila se alcanza al llegar al destino.

---

## Validación

```bash
dotnet build -c Debug     # 0 Advertencia(s), 0 Errores
dotnet build -c Release   # 0 Advertencia(s), 0 Errores
dotnet run -c Release -- --analisis
dotnet run -c Release -- --demo
dotnet run -c Release -- --estres 2001 1501 9   # 191 549 marcos (26.3 MiB) sin desbordar
```
