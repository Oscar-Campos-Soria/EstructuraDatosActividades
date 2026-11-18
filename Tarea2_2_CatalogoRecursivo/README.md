# Tarea 2.2 – Catálogo Recursivo

Aplicación TUI (Terminal User Interface) en **C# / .NET 10** con [Spectre.Console](https://spectreconsole.net/) que presenta cinco algoritmos clásicos en sus versiones **recursiva e iterativa**, genera automáticamente la **prueba de escritorio** (traza del Call Stack), anima las **Torres de Hanói** y compara el **rendimiento** de ambos enfoques.

## Requisitos

- .NET SDK 10 (`dotnet --version`)
- Terminal con soporte UTF‑8 y colores (GNOME Terminal, Konsole, Ptyxis… en Fedora)

## Ejecución

```bash
dotnet restore                 # descarga Spectre.Console
dotnet build                   # 0 errores, 0 advertencias
dotnet run                     # TUI interactiva (menú con flechas ↑/↓)
dotnet run -- --benchmark      # sólo la suite completa de benchmarking
dotnet run -- --demo           # demostración no interactiva (útil para el video)
```

> Para tiempos más representativos ejecute en modo Release: `dotnet run -c Release -- --benchmark`.

## Funcionalidades

| Función | Descripción |
|---------|-------------|
| Menú interactivo | `SelectionPrompt` navegable con flechas; entradas validadas con límites seguros. |
| Prueba de escritorio | `CallStackTracer` registra **PUSH** (entrada + parámetros + nivel), **BASE CASE** (en verde) y **POP** (valor retornado). Se muestra como árbol jerárquico y/o tabla paso a paso. |
| Torres de Hanói gráficas | Discos proporcionales con bloques `█`. Animación en vivo (retardo configurable en ms) o resumen instantáneo, con movimientos generados por el enfoque recursivo o el iterativo. Se verifica que ambas secuencias sean idénticas. |
| Benchmark | `Stopwatch` (µs y ticks): resultado de cada enfoque y su coincidencia, tiempo, llamadas recursivas, profundidad máxima del Call Stack y Big‑O temporal/espacial. |
| Suite completa | Ejecuta los 5 algoritmos con entradas representativas y muestra tablas comparativas. |

## Límites seguros

Los límites evitan `StackOverflowException`, desbordamientos de `long` y tiempos excesivos.

| Ejercicio | Entrada máxima | Prueba de escritorio | Motivo del límite |
|-----------|----------------|----------------------|-------------------|
| Factorial | n ≤ 20 | n ≤ 8 | 21! desborda `long` |
| Fibonacci | n ≤ 30 | n ≤ 6 | O(2ⁿ) llamadas |
| Torres de Hanói | 20 discos (animación ≤ 8) | ≤ 4 discos | 2ⁿ − 1 movimientos |
| Suma de arreglo | 5 000 elementos | ≤ 8 elementos | Un marco de pila por elemento |
| Búsqueda lineal | 5 000 elementos | ≤ 8 elementos | Un marco de pila por elemento |

## Arquitectura

```
Tarea2_2_CatalogoRecursivo/
├── Core/
│   ├── IEjercicioRecursivo.cs   # Contrato común + Complejidad (Big-O)
│   ├── CallStackTracer.cs       # Trazador PUSH / BASE CASE / POP
│   ├── BenchmarkResult.cs       # Métricas de una comparación
│   └── Benchmarker.cs           # Medición con Stopwatch
├── Ejercicios/
│   ├── Factorial.cs
│   ├── Fibonacci.cs
│   ├── TorresHanoi.cs           # + Movimiento y EstadoTorres
│   ├── SumaArreglo.cs
│   └── BusquedaLineal.cs
├── UI/
│   ├── AplicacionTui.cs         # Menú principal, suite y demo
│   ├── PantallasEjercicios.cs   # Flujo de cada ejercicio
│   ├── TraceRenderer.cs         # Árbol / tabla de la prueba de escritorio
│   ├── HanoiRenderer.cs         # Dibujo y animación de las torres
│   ├── BenchmarkRenderer.cs     # Tablas comparativas
│   ├── Entradas.cs              # Prompts validados
│   └── Estilos.cs               # Colores semánticos
├── Program.cs
└── README.md
```

- **Core** no depende de la UI: los algoritmos reciben un `CallStackTracer?` opcional y lo invocan con `?.`. Si es `null`, los argumentos no se evalúan y las mediciones de tiempo quedan sin instrumentación.
- **Ejercicios** implementan `IEjercicioRecursivo`. Cada método recursivo marca con comentarios el `CASO BASE` y el `CASO RECURSIVO`.
- **UI** concentra todo el código de Spectre.Console.

## Ejercicios

| Ejercicio | Caso base | Caso recursivo | Big-O recursivo (T / E) | Big-O iterativo (T / E) |
|-----------|-----------|----------------|-------------------------|-------------------------|
| Factorial | `n ≤ 1 → 1` | `n * Factorial(n − 1)` | O(n) / O(n) | O(n) / O(1) |
| Fibonacci | `n ≤ 1 → n` | `F(n − 1) + F(n − 2)` | O(2ⁿ) / O(n) | O(n) / O(1) |
| Torres de Hanói | `n = 1 →` mover disco | `Hanoi(n−1, o→aux)`, mover disco n, `Hanoi(n−1, aux→d)` | O(2ⁿ) / O(n) | O(2ⁿ) / O(1) |
| Suma de arreglo | `i = longitud → 0` | `a[i] + Suma(i + 1)` | O(n) / O(n) | O(n) / O(1) |
| Búsqueda lineal | `i = longitud → −1`; `a[i] = x → i` | `Buscar(i + 1)` | O(n) / O(n) | O(n) / O(1) |

La versión iterativa de Hanói usa la propiedad binaria del problema. En el movimiento *i* se mueve el disco `ceros_finales(i) + 1`, desde la torre `(i & (i−1)) mod 3` hacia la torre `((i | (i−1)) + 1) mod 3`.

## Notas sobre la medición

- Antes de medir se ejecuta un calentamiento.
- Cada versión se repite al menos 20 veces y durante al menos 5 ms; el resultado es el promedio.
- `TieredCompilation` está desactivado en el `.csproj`, así el JIT genera código optimizado desde la primera llamada.
- Las llamadas y la profundidad se cuentan en una ejecución aparte, sin medir tiempo.
