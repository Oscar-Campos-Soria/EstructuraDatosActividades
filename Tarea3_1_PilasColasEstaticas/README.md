# Tarea 3.1 — Pilas y Colas Estáticas

**Implementación estática de Pila, Cola Simple y Cola Circular desde cero** · .NET 10 · C# · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 3:** Estructuras lineales

Aplicación de consola que implementa tres estructuras lineales **sobre arreglos `T[]` de capacidad fija**. No usa `System.Collections.Generic` (`List<T>`, `Stack<T>`, `Queue<T>`) ni `ArrayList`; los índices `top`, `front`, `rear` y `count` se administran manualmente. Incluye:

1. **Menú interactivo** para operar cada estructura paso a paso, con el arreglo interno dibujado después de cada operación.
2. **Demostración automática** de los casos límite: *Overflow*, *Underflow* y la diferencia práctica entre la cola simple y la circular al **llenar → vaciar parcialmente → volver a insertar**.

---

## Índice

- [Requisitos](#requisitos)
- [Uso](#uso)
- [Arquitectura](#arquitectura)
- [Diseño de las estructuras](#diseño-de-las-estructuras)
- [Complejidad](#complejidad)
- [Casos límite cubiertos](#casos-límite-cubiertos)
- [Verificación de la restricción (sin colecciones)](#verificación-de-la-restricción-sin-colecciones)
- [Evidencia de pruebas (salida real)](#evidencia-de-pruebas-salida-real)

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | Ninguno |
| Terminal | UTF-8 (GNOME Terminal, Ptyxis, Konsole…) |

## Uso

```bash
cd Tarea3_1_PilasColasEstaticas
dotnet build                 # 0 Advertencia(s), 0 Errores (TreatWarningsAsErrors = true)
dotnet run                   # Menú interactivo
dotnet run -- --demo         # Demostración automática de casos límite (no interactiva)
dotnet run -- --ayuda
```

El menú funciona también con la entrada redirigida, lo que permite pruebas reproducibles. Por ejemplo:

```bash
printf '1\n3\n2\n1\n5\n1\n7\n1\n9\n1\n11\n3\n2\n4\n0\n0\n' | dotnet run
```

### Menú interactivo

| Opción | Descripción |
|---|---|
| 1. Pila estática | Pide la capacidad (1-20) y abre el submenú `Push / Pop / Peek / IsEmpty-IsFull / Ver arreglo`. |
| 2. Cola simple estática | Igual, con `Enqueue / Dequeue`. Muestra las casillas desperdiciadas (`✗`). |
| 3. Cola circular estática | Igual, con aritmética modular y el **orden lógico de salida**. |
| 4. Demostración automática | Ejecuta el mismo guion que `--demo`. |
| 0. Salir | — |

### Leyenda de la visualización

```text
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │     ← posiciones del arreglo T[]
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  6  │  7  │  8  │  4  │  5  │     ← · = libre, ✗ = liberada pero inutilizable (cola simple)
   Puntero                ▲     ▲              ← posición de los índices
                          R     F                 top / F = front / R = rear / F/R = ambos
```

---

## Arquitectura

```text
Tarea3_1_PilasColasEstaticas/
├── Program.cs                      # Punto de entrada: menú | --demo | --ayuda
├── Tarea3_1_PilasColasEstaticas.csproj   # ImplicitUsings = disable, TreatWarningsAsErrors = true
├── Estructuras/                    # Lógica pura (sin dependencias de UI)
│   ├── PilaEstatica.cs             # LIFO sobre T[]: top
│   ├── ColaSimpleEstatica.cs       # FIFO lineal sobre T[]: front, rear
│   ├── ColaCircularEstatica.cs     # FIFO modular sobre T[]: front, rear, count
│   ├── Excepciones.cs              # DesbordamientoException (Overflow), SubdesbordamientoException (Underflow)
│   └── RenderizadorArreglo.cs      # Dibuja el arreglo interno y los punteros (solo arreglos + StringBuilder)
└── UI/
    ├── Consola.cs                  # Colores, lectura validada, eco con entrada redirigida, EOF seguro
    ├── AdaptadorEstructura.cs      # Unifica las 3 estructuras para un único submenú (delegados)
    ├── MenuInteractivo.cs          # Menú principal y submenús
    └── DemoAutomatica.cs           # Guion determinista de casos límite
```

**Decisiones de diseño**

- **Excepciones propias** para Overflow y Underflow. Ambas derivan de `InvalidOperationException`, igual que las colecciones de .NET, y su mensaje explica el estado de los índices.
- Al extraer se escribe `default!` en la casilla liberada. Así el arreglo no conserva referencias a objetos ya extraídos, que de otro modo el GC no podría recolectar (*loitering*).
- Cada estructura expone `ObtenerEstado()` (cadena) e `ImprimirEstado()` (consola). Esto separa la representación de la salida y permite reutilizarla en la demo.

---

## Diseño de las estructuras

### `PilaEstatica<T>` (LIFO)

| Miembro | Implementación |
|---|---|
| Estado inicial | `top = -1` |
| `Push(x)` | Si `top == capacidad - 1` → **Overflow**; si no, `top++` y `elementos[top] = x` |
| `Pop()` | Si `top == -1` → **Underflow**; si no, devuelve `elementos[top]`, limpia la casilla y hace `top--` |
| `Peek()` | `elementos[top]` (Underflow si está vacía) |
| `IsEmpty()` / `IsFull()` | `top == -1` / `top == capacidad - 1` |
| `ImprimirEstado()` | Arreglo completo + posición de `top` + `count`, `IsEmpty` e `IsFull` |

### `ColaSimpleEstatica<T>` (FIFO lineal)

| Miembro | Implementación |
|---|---|
| Estado inicial | `front = 0`, `rear = -1` |
| `Enqueue(x)` | Si `rear == capacidad - 1` → **Overflow**; si no, `rear++` y `elementos[rear] = x` |
| `Dequeue()` | Si `front > rear` → **Underflow**; si no, devuelve `elementos[front]` y hace `front++` |
| `IsEmpty()` / `IsFull()` | `front > rear` / `rear == capacidad - 1` |
| `CasillasDesperdiciadas` | `front`: casillas liberadas a las que la cola lineal **nunca** vuelve |

Los punteros **solo avanzan**. Cuando `rear` llega al final, la cola rechaza inserciones aunque haya casillas libres al inicio: es la **falsa saturación**. En la demo, la cola termina con `front = 5 > rear = 4`, es decir, **vacía y llena al mismo tiempo**, e inutilizable.

### `ColaCircularEstatica<T>` (FIFO modular)

| Miembro | Implementación |
|---|---|
| Estado inicial | `front = 0`, `rear = capacidad - 1`, `count = 0` |
| `Enqueue(x)` | Si `count == capacidad` → **Overflow**; si no, `rear = (rear + 1) % capacidad`, escribe el valor y hace `count++` |
| `Dequeue()` | Si `count == 0` → **Underflow**; si no, lee `elementos[front]`, `front = (front + 1) % capacidad` y `count--` |
| `IsEmpty()` / `IsFull()` | `count == 0` / `count == capacidad` |

Se usa un contador `count` porque, sin él, `front == (rear + 1) % capacidad` se cumple tanto con la cola **vacía** como con la cola **llena**. La alternativa clásica, sacrificar una casilla, desperdiciaría espacio.

---

## Complejidad

| Operación | Pila | Cola simple | Cola circular |
|---|---|---|---|
| Insertar (`Push` / `Enqueue`) | O(1) | O(1) | O(1) |
| Extraer (`Pop` / `Dequeue`) | O(1) | O(1) | O(1) |
| `Peek`, `IsEmpty`, `IsFull` | O(1) | O(1) | O(1) |
| `ImprimirEstado` | O(C) | O(C) | O(C) |
| Espacio | Θ(C) | Θ(C) | Θ(C) |
| Inserciones totales en su vida útil | Ilimitadas | **≤ C** (luego inutilizable) | Ilimitadas (≤ C simultáneas) |

*C* = capacidad del arreglo. El espacio se reserva completo al construir la estructura, sin importar cuántos elementos se usen.

---

## Casos límite cubiertos

| Caso | Dónde se prueba | Resultado |
|---|---|---|
| Underflow: `Pop` y `Peek` sobre pila vacía | Demo 1 e interactivo | `SubdesbordamientoException`, capturada y mostrada |
| Overflow: `Push` sobre pila llena | Demo 1 e interactivo | `DesbordamientoException` (`top = capacidad - 1`) |
| LIFO: el último en entrar sale primero | Demo 1 | `Pop` → 40, luego 30 |
| Underflow en colas recién creadas | Demo 2 | Mensajes con `front > rear` / `count = 0` |
| Overflow real (ambas colas llenas) | Demo 2, paso 1 | Ambas rechazan `Enqueue(6)` |
| **Falsa saturación** de la cola simple | Demo 2, paso 3 | Rechaza 6, 7 y 8 con 3 casillas libres |
| Reutilización circular (`rear = (4 + 1) % 5 = 0`) | Demo 2, paso 3 | Acepta 6, 7 y 8 en `[0]`, `[1]` y `[2]` |
| Orden FIFO correcto tras dar la vuelta | Demo 2, paso 4 | Salida `4 5 6 7 8` |
| Cola simple "vacía y llena" a la vez | Demo 2, paso 4 | `IsEmpty = True`, `IsFull = True` |
| Entradas inválidas en el menú | Interactivo | Mensaje y nueva solicitud del dato |

---

## Verificación de la restricción (sin colecciones)

El `.csproj` desactiva `ImplicitUsings`, así que `System.Collections.Generic` **no se importa de forma implícita**. Cada archivo declara solo `using System;` y `System.Text`. Comprobación:

```bash
grep -rnE "System\.Collections|List<|Stack<|Queue<|ArrayList" --include=*.cs .
# (sin resultados)
```

---

## Evidencia de pruebas (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea3_1_PilasColasEstaticas -> ./Tarea3_1_PilasColasEstaticas/bin/Debug/net10.0/Tarea3_1_PilasColasEstaticas.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Demostración automática (`dotnet run -- --demo`)

```text
════════════════════════════════════════════════════════════
  DEMO 1 · PilaEstatica<int> con capacidad 4
════════════════════════════════════════════════════════════
  PilaEstatica<Int32>  capacidad = 4  count = 0  top = -1  IsEmpty = True  IsFull = False
   Índice  │ [0] │ [1] │ [2] │ [3] │
           ├─────┼─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │  ·  │
   Puntero

   (top = -1: puntero antes de la casilla [0])

── Caso límite: Underflow (Pop y Peek sobre pila vacía) ────
> Pop()
  ✘ [UNDERFLOW] Stack Underflow: no se puede desapilar, top = -1 (pila vacía).
> Peek()
  ✘ [UNDERFLOW] Stack Underflow: no hay cima que consultar, top = -1 (pila vacía).

── Llenado: Push(10), Push(20), Push(30), Push(40) ─────────
> Push(10)
> Push(20)
> Push(30)
> Push(40)
  PilaEstatica<Int32>  capacidad = 4  count = 4  top = 3  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │
           ├─────┼─────┼─────┼─────┤
   Dato    │ 10  │ 20  │ 30  │ 40  │
   Puntero                      ▲
                               top
   Cima (Peek) = 40

── Caso límite: Overflow (Push sobre pila llena) ───────────
> Push(50)
  ✘ [OVERFLOW] Stack Overflow: no se puede apilar '50', top = 3 = capacidad - 1 (3).
  PilaEstatica<Int32>  capacidad = 4  count = 4  top = 3  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │
           ├─────┼─────┼─────┼─────┤
   Dato    │ 10  │ 20  │ 30  │ 40  │
   Puntero                      ▲
                               top
   Cima (Peek) = 40

── LIFO: Pop() x2 devuelve primero el último insertado ─────
> Pop()
  ✔ Pop() → 40
> Pop()
  ✔ Pop() → 30
> Peek()
  ✔ Peek() → 20
> Push(60)
  PilaEstatica<Int32>  capacidad = 4  count = 3  top = 2  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │ [3] │
           ├─────┼─────┼─────┼─────┤
   Dato    │ 10  │ 20  │ 60  │  ·  │
   Puntero                ▲
                         top
   Cima (Peek) = 60

════════════════════════════════════════════════════════════
  DEMO 2 · Cola simple vs. cola circular (capacidad 5)
════════════════════════════════════════════════════════════

── Caso límite: Underflow en ambas colas recién creadas ────
> simple.Dequeue()
  ✘ [UNDERFLOW] Queue Underflow: no hay elementos que desencolar (front = 0 > rear = -1).
> circular.Peek()
  ✘ [UNDERFLOW] Queue Underflow: no hay frente que consultar (count = 0).

── Paso 1 · LLENAR: Enqueue(1..5) en ambas colas ───────────
  ✔ Se encolaron 1, 2, 3, 4, 5 en ambas.
  ColaSimpleEstatica<Int32>  capacidad = 5  count = 5  front = 0  rear = 4  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  1  │  2  │  3  │  4  │  5  │
   Puntero    ▲                       ▲
              F                       R
   F = front, R = rear, ✗ = casilla desperdiciada (0)
  ColaCircularEstatica<Int32>  capacidad = 5  count = 5  front = 0  rear = 4  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  1  │  2  │  3  │  4  │  5  │
   Puntero    ▲                       ▲
              F                       R
   Orden de salida: 1[0] → 2[1] → 3[2] → 4[3] → 5[4]

── Caso límite: Overflow real (ambas llenas) ───────────────
> simple.Enqueue(6)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '6', rear = 4 = capacidad - 1.
> circular.Enqueue(6)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '6', count = capacidad = 5 (todas las casillas ocupadas).

── Paso 2 · VACIAR PARCIALMENTE: Dequeue() x3 en ambas ─────
  ✔ simple.Dequeue() → 1    circular.Dequeue() → 1
  ✔ simple.Dequeue() → 2    circular.Dequeue() → 2
  ✔ simple.Dequeue() → 3    circular.Dequeue() → 3
  ColaSimpleEstatica<Int32>  capacidad = 5  count = 2  front = 3  rear = 4  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ✗  │  ✗  │  ✗  │  4  │  5  │
   Puntero                      ▲     ▲
                                F     R
   F = front, R = rear, ✗ = casilla desperdiciada (3)
  ColaCircularEstatica<Int32>  capacidad = 5  count = 2  front = 3  rear = 4  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │  4  │  5  │
   Puntero                      ▲     ▲
                                F     R
   Orden de salida: 4[3] → 5[4]
  ℹ Ambas tienen 2 elementos y 3 casillas libres... pero no se comportan igual:

── Paso 3 · VOLVER A INSERTAR: Enqueue(6), Enqueue(7), Enqueue(8) ───
> simple.Enqueue(6)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '6', rear = 4 = capacidad - 1. Hay 3 casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación).
> circular.Enqueue(6)
> simple.Enqueue(7)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '7', rear = 4 = capacidad - 1. Hay 3 casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación).
> circular.Enqueue(7)
> simple.Enqueue(8)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '8', rear = 4 = capacidad - 1. Hay 3 casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación).
> circular.Enqueue(8)
  ColaSimpleEstatica<Int32>  capacidad = 5  count = 2  front = 3  rear = 4  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ✗  │  ✗  │  ✗  │  4  │  5  │
   Puntero                      ▲     ▲
                                F     R
   F = front, R = rear, ✗ = casilla desperdiciada (3)
  ℹ Cola simple: 3 casillas libres desperdiciadas; rear no puede retroceder (falsa saturación).
  ColaCircularEstatica<Int32>  capacidad = 5  count = 5  front = 3  rear = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  6  │  7  │  8  │  4  │  5  │
   Puntero                ▲     ▲
                          R     F
   Orden de salida: 4[3] → 5[4] → 6[0] → 7[1] → 8[2]
  ℹ Cola circular: rear = (4 + 1) % 5 = 0 → reutilizó las casillas [0], [1], [2].

── Caso límite: Overflow real en la circular (count = capacidad) ───
> circular.Enqueue(9)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '9', count = capacidad = 5 (todas las casillas ocupadas).

── Paso 4 · VACIAR TOTALMENTE y provocar Underflow ─────────
  simple   : 4 5 
  circular : 4 5 6 7 8 
> simple.Dequeue()
  ✘ [UNDERFLOW] Queue Underflow: no hay elementos que desencolar (front = 5 > rear = 4).
> circular.Dequeue()
  ✘ [UNDERFLOW] Queue Underflow: no hay elementos que desencolar (count = 0).
  ColaSimpleEstatica<Int32>  capacidad = 5  count = 0  front = 5  rear = 4  IsEmpty = True  IsFull = True
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ✗  │  ✗  │  ✗  │  ✗  │  ✗  │
   Puntero                            ▲
                                      R
   F = front, R = rear, ✗ = casilla desperdiciada (5)   (front = 5 ya salió del arreglo)
> simple.Enqueue(10)
  ✘ [OVERFLOW] Queue Overflow: no se puede encolar '10', rear = 4 = capacidad - 1. Hay 5 casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación).
  ℹ La cola simple quedó vacía Y llena a la vez (front = 5 > rear = 4, rear = capacidad - 1): inutilizable.
  ColaCircularEstatica<Int32>  capacidad = 5  count = 0  front = 3  rear = 2  IsEmpty = True  IsFull = False
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │  ·  │  ·  │
   Puntero                ▲     ▲
                          R     F
   Orden de salida: (vacía)
> circular.Enqueue(10)
  ColaCircularEstatica<Int32>  capacidad = 5  count = 1  front = 3  rear = 3  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │ [3] │ [4] │
           ├─────┼─────┼─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │ 10  │  ·  │
   Puntero                      ▲
                               F/R
   Orden de salida: 10[3]

════════════════════════════════════════════════════════════
  RESUMEN
════════════════════════════════════════════════════════════
  ┌──────────────────────────┬──────────────────────────┬──────────────────────────┐
  │ Aspecto                  │ Cola simple (lineal)     │ Cola circular (modular)  │
  ├──────────────────────────┼──────────────────────────┼──────────────────────────┤
  │ Avance de punteros       │ i + 1 (solo crece)       │ (i + 1) % capacidad      │
  │ Condición de lleno       │ rear == capacidad - 1    │ count == capacidad       │
  │ Reutiliza casillas       │ No (falsa saturación)    │ Sí                       │
  │ Enqueue / Dequeue / Peek │ O(1) / O(1) / O(1)       │ O(1) / O(1) / O(1)       │
  │ Inserciones totales (ej.)│ 5 (luego inutilizable)   │ ilimitadas (≤ 5 a la vez)│
  └──────────────────────────┴──────────────────────────┴──────────────────────────┘
```

### Sesión interactiva (entrada redirigida)

Guion: pila de capacidad 3 (Pop vacío → Underflow, Push 5/7/9, Push 11 → Overflow, Peek, Pop, IsEmpty/IsFull); después, cola simple de capacidad 3 (Enqueue 1/2/3, Dequeue, Enqueue 4 → falsa saturación).

```bash
printf '1\n3\n2\n1\n5\n1\n7\n1\n9\n1\n11\n3\n2\n4\n0\n2\n3\n1\n1\n1\n2\n1\n3\n2\n1\n4\n0\n0\n' | dotnet run
```

<details>
<summary>Ver salida completa</summary>

```text
════════════════════════════════════════════════════════════════════════
  TAREA 3.1 · PILAS Y COLAS ESTÁTICAS (arreglos T[] de capacidad fija)
════════════════════════════════════════════════════════════════════════
  1. Pila estática           (Push / Pop / Peek)
  2. Cola simple estática    (Enqueue / Dequeue lineal)
  3. Cola circular estática  (Enqueue / Dequeue modular)
  4. Demostración automática de casos límite (Overflow, Underflow, Simple vs Circular)
  0. Salir
Opción: 1
Capacidad del arreglo (1-20): 3

  PilaEstatica<Int32>  capacidad = 3  count = 0  top = -1  IsEmpty = True  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │
   Puntero

   (top = -1: puntero antes de la casilla [0])

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 2
  ✘ Stack Underflow: no se puede desapilar, top = -1 (pila vacía).
  PilaEstatica<Int32>  capacidad = 3  count = 0  top = -1  IsEmpty = True  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │
   Puntero

   (top = -1: puntero antes de la casilla [0])

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 5
  ✔ Push(5) correcto.
  PilaEstatica<Int32>  capacidad = 3  count = 1  top = 0  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  ·  │  ·  │
   Puntero    ▲
             top
   Cima (Peek) = 5

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 7
  ✔ Push(7) correcto.
  PilaEstatica<Int32>  capacidad = 3  count = 2  top = 1  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  ·  │
   Puntero          ▲
                   top
   Cima (Peek) = 7

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 9
  ✔ Push(9) correcto.
  PilaEstatica<Int32>  capacidad = 3  count = 3  top = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  9  │
   Puntero                ▲
                         top
   Cima (Peek) = 9

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 11
  ✘ Stack Overflow: no se puede apilar '11', top = 2 = capacidad - 1 (2).
  PilaEstatica<Int32>  capacidad = 3  count = 3  top = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  9  │
   Puntero                ▲
                         top
   Cima (Peek) = 9

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 3
  ✔ Peek() → 9
  PilaEstatica<Int32>  capacidad = 3  count = 3  top = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  9  │
   Puntero                ▲
                         top
   Cima (Peek) = 9

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 2
  ✔ Pop() → 9
  PilaEstatica<Int32>  capacidad = 3  count = 2  top = 1  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  ·  │
   Puntero          ▲
                   top
   Cima (Peek) = 7

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 4
  ✔ IsEmpty() = False   IsFull() = False
  PilaEstatica<Int32>  capacidad = 3  count = 2  top = 1  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  5  │  7  │  ·  │
   Puntero          ▲
                   top
   Cima (Peek) = 7

── Pila estática (LIFO) ────────────────────────────────────
  1. Push   2. Pop   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 0

════════════════════════════════════════════════════════════════════════
  TAREA 3.1 · PILAS Y COLAS ESTÁTICAS (arreglos T[] de capacidad fija)
════════════════════════════════════════════════════════════════════════
  1. Pila estática           (Push / Pop / Peek)
  2. Cola simple estática    (Enqueue / Dequeue lineal)
  3. Cola circular estática  (Enqueue / Dequeue modular)
  4. Demostración automática de casos límite (Overflow, Underflow, Simple vs Circular)
  0. Salir
Opción: 2
Capacidad del arreglo (1-20): 3

  ColaSimpleEstatica<Int32>  capacidad = 3  count = 0  front = 0  rear = -1  IsEmpty = True  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  ·  │  ·  │  ·  │
   Puntero    ▲
              F
   F = front, R = rear, ✗ = casilla desperdiciada (0)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 1
  ✔ Enqueue(1) correcto.
  ColaSimpleEstatica<Int32>  capacidad = 3  count = 1  front = 0  rear = 0  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  1  │  ·  │  ·  │
   Puntero    ▲
             F/R
   F = front, R = rear, ✗ = casilla desperdiciada (0)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 2
  ✔ Enqueue(2) correcto.
  ColaSimpleEstatica<Int32>  capacidad = 3  count = 2  front = 0  rear = 1  IsEmpty = False  IsFull = False
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  1  │  2  │  ·  │
   Puntero    ▲     ▲
              F     R
   F = front, R = rear, ✗ = casilla desperdiciada (0)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 3
  ✔ Enqueue(3) correcto.
  ColaSimpleEstatica<Int32>  capacidad = 3  count = 3  front = 0  rear = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  1  │  2  │  3  │
   Puntero    ▲           ▲
              F           R
   F = front, R = rear, ✗ = casilla desperdiciada (0)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 2
  ✔ Dequeue() → 1
  ColaSimpleEstatica<Int32>  capacidad = 3  count = 2  front = 1  rear = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  ✗  │  2  │  3  │
   Puntero          ▲     ▲
                    F     R
   F = front, R = rear, ✗ = casilla desperdiciada (1)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 1
Valor entero a insertar: 4
  ✘ Queue Overflow: no se puede encolar '4', rear = 2 = capacidad - 1. Hay 1 casilla(s) libre(s) al inicio que NO se pueden reutilizar (falsa saturación).
  ColaSimpleEstatica<Int32>  capacidad = 3  count = 2  front = 1  rear = 2  IsEmpty = False  IsFull = True
   Índice  │ [0] │ [1] │ [2] │
           ├─────┼─────┼─────┤
   Dato    │  ✗  │  2  │  3  │
   Puntero          ▲     ▲
                    F     R
   F = front, R = rear, ✗ = casilla desperdiciada (1)

── Cola simple estática (FIFO lineal) ──────────────────────
  1. Enqueue   2. Dequeue   3. Peek   4. IsEmpty / IsFull   5. Ver arreglo   0. Volver
Operación: 0

════════════════════════════════════════════════════════════════════════
  TAREA 3.1 · PILAS Y COLAS ESTÁTICAS (arreglos T[] de capacidad fija)
════════════════════════════════════════════════════════════════════════
  1. Pila estática           (Push / Pop / Peek)
  2. Cola simple estática    (Enqueue / Dequeue lineal)
  3. Cola circular estática  (Enqueue / Dequeue modular)
  4. Demostración automática de casos límite (Overflow, Underflow, Simple vs Circular)
  0. Salir
Opción: 0
Fin del programa.
```

</details>
