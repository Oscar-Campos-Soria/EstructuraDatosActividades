# Tarea 3.2 — Estructuras Dinámicas

**Lista doblemente enlazada propia + colecciones genéricas de .NET + comparativo Estático vs. Dinámico** · .NET 10 · C# · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 3:** Estructuras lineales

Este proyecto incluye:

1. **`ListaDoblementeEnlazada<T>`**, construida desde cero con `NodoDoble<T>` (`Dato`, `Siguiente`, `Anterior`). Permite insertar al inicio, al final y por posición; eliminar por valor y por posición; buscar; y recorrer hacia adelante y hacia atrás.
2. **`DemoColeccionesNativas.cs`**, con problemas prácticos resueltos con `Stack<T>`, `Queue<T>` y `LinkedList<T>`.
3. **Medición empírica** (`--benchmark`) de bytes por elemento, localidad de caché y presión del GC.
4. El **documento comparativo** [`Documento_Comparativo_Estatico_vs_Dinamico.md`](Documento_Comparativo_Estatico_vs_Dinamico.md) y su versión [`.pdf`](Documento_Comparativo_Estatico_vs_Dinamico.pdf).

---

## Índice

- [Requisitos](#requisitos)
- [Uso](#uso)
- [Arquitectura](#arquitectura)
- [ListaDoblementeEnlazada&lt;T&gt;](#listadoblementeenlazadat)
- [Colecciones nativas de .NET](#colecciones-nativas-de-net)
- [Documento comparativo y PDF](#documento-comparativo-y-pdf)
- [Evidencia de pruebas (salida real)](#evidencia-de-pruebas-salida-real)

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | Ninguno |
| Para regenerar el PDF (opcional) | `pandoc` + `weasyprint` (ver [más abajo](#documento-comparativo-y-pdf)) |

## Uso

```bash
cd Tarea3_2_EstructurasDinamicas
dotnet build                               # 0 Advertencia(s), 0 Errores
dotnet run                                 # Menú interactivo
dotnet run -- --demo                       # Lista doble (23 verificaciones) + colecciones nativas
dotnet run -c Release -- --benchmark       # Mediciones de memoria / caché / GC (usar Release)
dotnet run -- --ayuda
```

### Menú interactivo

| Opción | Descripción |
|---|---|
| 1. Lista doble · interactivo | Operaciones manuales sobre una `ListaDoblementeEnlazada<string>`. Tras cada operación se muestran la lista, ambos recorridos y la verificación de integridad. |
| 2. Lista doble · demo automática | Guion con 23 verificaciones (PASA/FALLA). |
| 3. Colecciones nativas | `Stack<T>`, `Queue<T>` y `LinkedList<T>` resolviendo problemas reales. |
| 4. Medición empírica | Igual que `--benchmark`. |

---

## Arquitectura

```text
Tarea3_2_EstructurasDinamicas/
├── Program.cs                                   # menú | --demo | --benchmark | --ayuda
├── DemoColeccionesNativas.cs                    # Stack<T>, Queue<T>, LinkedList<T>
├── Estructuras/
│   ├── NodoDoble.cs                             # Dato, Siguiente, Anterior (+ distribución en memoria documentada)
│   └── ListaDoblementeEnlazada.cs               # Implementación propia, IEnumerable<T>
├── UI/
│   ├── Consola.cs                               # E/S con colores; tolerante a pipes/EOF
│   ├── DemoListaDoble.cs                        # Demo automática con verificaciones
│   ├── MedicionMemoria.cs                       # Benchmark: memoria, caché, GC
│   └── MenuPrincipal.cs                         # Menú y submenú interactivo
├── Documento_Comparativo_Estatico_vs_Dinamico.md
└── Documento_Comparativo_Estatico_vs_Dinamico.pdf
```

---

## `ListaDoblementeEnlazada<T>`

```text
           Primero                                            Ultimo
              │                                                  │
              ▼                                                  ▼
 null ◀── ┌────────┐ ──▶ ┌────────┐ ──▶ ┌────────┐ ──▶ ┌────────┐ ──▶ null
          │ Dato A │     │ Dato B │     │ Dato C │     │ Dato D │
          └────────┘ ◀── └────────┘ ◀── └────────┘ ◀── └────────┘
              Anterior       Siguiente
```

| Método | Descripción | Complejidad |
|---|---|---|
| `InsertarAlInicio(x)` | Nuevo nodo como `Primero` | O(1) |
| `InsertarAlFinal(x)` | Nuevo nodo como `Ultimo` (se guarda la referencia a la cola) | O(1) |
| `InsertarEnPosicion(i, x)` | `i ∈ [0, Count]`; recorre desde el **extremo más cercano** | O(min(i, n−i)) |
| `EliminarPorValor(x)` | Primera ocurrencia; devuelve `bool` | O(n) |
| `EliminarEnPosicion(i)` | Devuelve el dato eliminado | O(min(i, n−i)) |
| `Buscar(x)` / `BuscarNodo(x)` / `Contiene(x)` | Índice, nodo o existencia | O(n) |
| `ObtenerEn(i)` | Acceso por índice | O(min(i, n−i)) |
| `RecorrerHaciaAdelante()` / `RecorrerHaciaAtras()` | Iteradores perezosos (`yield`) | O(n) |
| `VerificarIntegridad()` | Comprueba `x.Siguiente.Anterior == x`, extremos `null` y Count en ambos sentidos | O(n) |
| `Limpiar()` | Suelta la cadena; el GC la recolecta | O(1) |

**Casos borde manejados:** lista vacía, lista de un solo nodo (`Primero == Ultimo`), eliminación del primer o del último nodo, posiciones `0` y `Count`, e índices fuera de rango (`ArgumentOutOfRangeException`). Un nodo eliminado queda aislado (`Anterior = Siguiente = null`).

**Costo en memoria (x64):** `NodoDoble<int>` ocupa **40 B**: 16 B de cabecera de objeto, 2 × 8 B de referencias y 4 B de dato más 4 B de relleno. El benchmark lo confirma: 4 000 048 B para 100 000 nodos.

---

## Colecciones nativas de .NET

| Colección | Problema resuelto | Operaciones mostradas |
|---|---|---|
| `Stack<T>` | **Validador de paréntesis, corchetes y llaves** balanceados, con diagnóstico de la posición del error | `Push`, `TryPop`, `TryPeek` |
| `Stack<T>` | **Deshacer (Ctrl+Z)** de un editor de texto | `Push`, `Peek`, `Pop`, `Clear`, `TryPop` |
| `Queue<T>` | **Turnos de ventanilla**: atención FIFO con una llegada a mitad del proceso | `Enqueue`, `Peek`, `Contains`, `TryDequeue`; `Dequeue` sobre cola vacía → `InvalidOperationException` |
| `LinkedList<T>` | **Playlist editable**: inserciones y eliminaciones O(1) a partir de un nodo y navegación anterior/siguiente | `AddFirst`, `AddLast`, `Find`, `AddBefore`, `AddAfter`, `Remove(node)`, `RemoveLast`, `Next`, `Previous` |

> `Stack<T>` y `Queue<T>` son dinámicas, pero internamente usan un **arreglo** que se duplica al llenarse (`Queue<T>` es circular por dentro). Solo `LinkedList<T>` es una lista doblemente enlazada de nodos. El documento comparativo analiza esta diferencia.

---

## Documento comparativo y PDF

- [`Documento_Comparativo_Estatico_vs_Dinamico.md`](Documento_Comparativo_Estatico_vs_Dinamico.md) cubre: modelo de memoria de .NET (distribución de objetos y arreglos), Big-O temporal y espacial, desperdicio de capacidad frente a sobrecarga de referencias (con punto de equilibrio en ~10 % de ocupación para `int`), localidad de caché, presión sobre el GC y una guía de decisión. Todas las cifras provienen de `--benchmark`.
- [`Documento_Comparativo_Estatico_vs_Dinamico.pdf`](Documento_Comparativo_Estatico_vs_Dinamico.pdf) es la versión compilada, generada con **pandoc 3.7 → HTML5 → WeasyPrint 70**.

Para regenerar el PDF en Fedora, desde la raíz del repositorio (ver [`scripts/README.md`](../scripts/README.md)):

```bash
sudo dnf install pandoc weasyprint
scripts/md2pdf.sh Tarea3_2_EstructurasDinamicas/Documento_Comparativo_Estatico_vs_Dinamico.md
```

---

## Evidencia de pruebas (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea3_2_EstructurasDinamicas -> ./Tarea3_2_EstructurasDinamicas/bin/Debug/net10.0/Tarea3_2_EstructurasDinamicas.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores

$ dotnet build -c Release
  Tarea3_2_EstructurasDinamicas -> ./Tarea3_2_EstructurasDinamicas/bin/Release/net10.0/Tarea3_2_EstructurasDinamicas.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Demostración automática (`dotnet run -- --demo`)

<details open>
<summary>Ver salida completa</summary>

```text
══════════════════════════════════════════════════════════════════
  DEMO · ListaDoblementeEnlazada<string> (implementación propia)
══════════════════════════════════════════════════════════════════
  Lista      : null (lista vacía)
  Adelante → : 
  ← Atrás    : 
  Count = 0   Primero = null   Ultimo = null   Integridad = OK

── Inserción al final (O(1) gracias a la referencia Ultimo) ───
> InsertarAlFinal B, C, E
  Lista      : null ← [B] ⇄ [C] ⇄ [E] → null
  Adelante → : B C E
  ← Atrás    : E C B
  Count = 3   Primero = [B]   Ultimo = [E]   Integridad = OK
  ✔ esperado [B C E] en ambos sentidos

── Inserción al inicio (O(1)) ──────────────────────────────
> InsertarAlInicio A
  Lista      : null ← [A] ⇄ [B] ⇄ [C] ⇄ [E] → null
  Adelante → : A B C E
  ← Atrás    : E C B A
  Count = 4   Primero = [A]   Ultimo = [E]   Integridad = OK
  ✔ esperado [A B C E] en ambos sentidos

── Inserción por posición (recorre desde el extremo más cercano) ───
> InsertarEnPosicion(3, D)
  Lista      : null ← [A] ⇄ [B] ⇄ [C] ⇄ [D] ⇄ [E] → null
  Adelante → : A B C D E
  ← Atrás    : E D C B A
  Count = 5   Primero = [A]   Ultimo = [E]   Integridad = OK
  ✔ esperado [A B C D E] en ambos sentidos
> InsertarEnPosicion(0, Inicio)  → equivale a InsertarAlInicio
  Lista      : null ← [Inicio] ⇄ [A] ⇄ [B] ⇄ [C] ⇄ [D] ⇄ [E] → null
  Adelante → : Inicio A B C D E
  ← Atrás    : E D C B A Inicio
  Count = 6   Primero = [Inicio]   Ultimo = [E]   Integridad = OK
  ✔ esperado [Inicio A B C D E] en ambos sentidos
> InsertarEnPosicion(Count, Fin) → equivale a InsertarAlFinal
  Lista      : null ← [Inicio] ⇄ [A] ⇄ [B] ⇄ [C] ⇄ [D] ⇄ [E] ⇄ [Fin] → null
  Adelante → : Inicio A B C D E Fin
  ← Atrás    : Fin E D C B A Inicio
  Count = 7   Primero = [Inicio]   Ultimo = [Fin]   Integridad = OK
  ✔ esperado [Inicio A B C D E Fin] en ambos sentidos

── Búsqueda y acceso ───────────────────────────────────────
  ✔ Buscar("D") == 4 → 4
  ✔ Buscar("Z") == -1 (no existe) → -1
  ✔ ObtenerEn(5) == "E" → E
  ✔ Contiene("Fin") → True

── Eliminación por valor ───────────────────────────────────
  ✔ EliminarPorValor("C") (nodo intermedio) → True
> tras eliminar C
  Lista      : null ← [Inicio] ⇄ [A] ⇄ [B] ⇄ [D] ⇄ [E] ⇄ [Fin] → null
  Adelante → : Inicio A B D E Fin
  ← Atrás    : Fin E D B A Inicio
  Count = 6   Primero = [Inicio]   Ultimo = [Fin]   Integridad = OK
  ✔ esperado [Inicio A B D E Fin] en ambos sentidos
  ✔ EliminarPorValor("Inicio") (primer nodo) → True
  ✔ EliminarPorValor("Fin") (último nodo) → True
  ✔ EliminarPorValor("Z") devuelve False → False
> tras eliminar extremos
  Lista      : null ← [A] ⇄ [B] ⇄ [D] ⇄ [E] → null
  Adelante → : A B D E
  ← Atrás    : E D B A
  Count = 4   Primero = [A]   Ultimo = [E]   Integridad = OK
  ✔ esperado [A B D E] en ambos sentidos

── Eliminación por posición ────────────────────────────────
  ✔ EliminarEnPosicion(1) == "B" → B
> tras EliminarEnPosicion(1)
  Lista      : null ← [A] ⇄ [D] ⇄ [E] → null
  Adelante → : A D E
  ← Atrás    : E D A
  Count = 3   Primero = [A]   Ultimo = [E]   Integridad = OK
  ✔ esperado [A D E] en ambos sentidos

── Casos límite ────────────────────────────────────────────
  ✔ EliminarEnPosicion(10) lanza ArgumentOutOfRangeException → capturada
  ✔ InsertarEnPosicion(-1) lanza ArgumentOutOfRangeException → capturada
> vaciar con EliminarEnPosicion(0) repetido
  Lista      : null (lista vacía)
  Adelante → : 
  ← Atrás    : 
  Count = 0   Primero = null   Ultimo = null   Integridad = OK
  ✔ esperado [] en ambos sentidos
  ✔ Primero == null && Ultimo == null → True
> insertar en lista vacía (Primero == Ultimo)
  Lista      : null ← [Único] → null
  Adelante → : Único
  ← Atrás    : Único
  Count = 1   Primero = [Único]   Ultimo = [Único]   Integridad = OK
  ✔ esperado [Único] en ambos sentidos
  ✔ ReferenceEquals(Primero, Ultimo) → True

  ✔ Resultado: 23/23 verificaciones aprobadas.

════════════════════════════════════════════════════════════
  Stack<T> · LIFO
════════════════════════════════════════════════════════════

── Problema 1: validar paréntesis, corchetes y llaves balanceados ───
  ✔ "{ a * [ (b + c) - (d / e) ] }" → balanceada
  ✘ "( [ a + b ) ]" → NO balanceada: se esperaba ']' (abre en 2) pero llegó ')' en 10
  ✘ "((x + y)" → NO balanceada: '(' en la posición 0 nunca se cerró
  ✘ "f(x) = [g(x)]^2 }" → NO balanceada: '}' en la posición 16 no tiene apertura

── Problema 2: historial Deshacer (Ctrl+Z) de un editor de texto ───
  Escribir "Hola" → documento = "Hola"   (Push; Count = 1)
  Escribir " mundo" → documento = "Hola mundo"   (Push; Count = 2)
  Escribir " cruel" → documento = "Hola mundo cruel"   (Push; Count = 3)
  Escribir "!" → documento = "Hola mundo cruel!"   (Push; Count = 4)
  ℹ Peek() (estado que restauraría el próximo Deshacer) = "Hola mundo cruel"
  Deshacer → documento = "Hola mundo cruel"   (Pop; Count = 3)
  Deshacer → documento = "Hola mundo"   (Pop; Count = 2)
  ℹ Tras Clear(): TryPop() = False → no hay nada que deshacer (sin excepción).

════════════════════════════════════════════════════════════
  Queue<T> · FIFO
════════════════════════════════════════════════════════════

── Problema: turnos de atención en una ventanilla (orden de llegada) ───
  Llega T-001 Ana    → Enqueue   (en espera: 1)
  Llega T-002 Luis   → Enqueue   (en espera: 2)
  Llega T-003 Marta  → Enqueue   (en espera: 3)
  Llega T-004 Jorge  → Enqueue   (en espera: 4)
  ℹ Peek() → próximo en ser atendido: T-001 Ana
  ℹ Contains("T-003 Marta") = True  (O(n))
  [min  4] Ventanilla atiende a T-001 Ana    (Dequeue; restan 3)
  [min  8] Ventanilla atiende a T-002 Luis   (Dequeue; restan 2)
  [min  8] Llega T-005 Rosa → se forma al final (Enqueue)
  [min 12] Ventanilla atiende a T-003 Marta  (Dequeue; restan 2)
  [min 16] Ventanilla atiende a T-004 Jorge  (Dequeue; restan 1)
  [min 20] Ventanilla atiende a T-005 Rosa   (Dequeue; restan 0)
  ℹ Cola vacía: TryDequeue() = False; Dequeue() lanzaría InvalidOperationException.
  ✘ Dequeue() sobre cola vacía → InvalidOperationException: Queue empty.

════════════════════════════════════════════════════════════
  LinkedList<T> · lista doblemente enlazada nativa
════════════════════════════════════════════════════════════

── Problema: lista de reproducción (playlist) editable ─────
> AddLast B, D · AddFirst Intro · AddLast E
  null ← Intro ⇄ Canción B ⇄ Canción D ⇄ Canción E → null   (Count = 4)
> AddBefore(D, C) · AddAfter(First, A)
  null ← Intro ⇄ Canción A ⇄ Canción B ⇄ Canción C ⇄ Canción D ⇄ Canción E → null   (Count = 6)
> Remove(nodo D) · RemoveLast()
  null ← Intro ⇄ Canción A ⇄ Canción B ⇄ Canción C → null   (Count = 4)

── Reproducción: siguiente / anterior navegando por los enlaces ───
  Reproduciendo: Intro
  ▶ siguiente  → Canción A
  ▶ siguiente  → Canción B
  ◀ anterior   → Canción A
  ▶ siguiente  → Canción B
  ▶ siguiente  → Canción C
  ℹ ▶ siguiente: fin de la lista (Next == null), se mantiene "Canción C"

── Recorrido inverso (Last → Previous) ─────────────────────
  Canción C ← Canción B ← Canción A ← Intro
  ℹ Count = 4; First = Intro; Last = Canción C
```

</details>

### Medición empírica (`dotnet run -c Release -- --benchmark`)

Corrida citada en el documento comparativo (los tiempos varían ±5 % entre corridas; los bytes son deterministas):

```text
═══════════════════════════════════════════════════════════════════════════════════
  MEDICIÓN EMPÍRICA · Estático (arreglo contiguo) vs. Dinámico (nodos en el Heap)
═══════════════════════════════════════════════════════════════════════════════════
  Runtime: .NET 10.0.11  ·  Fedora Linux 44 (Forty Four) X64  ·  64 bits: True  ·  GC servidor: False

── 1) Memoria asignada en el Heap para N = 100,000 enteros (Int32 = 4 B de dato útil) ───
  ┌─────────────────────────────────────┬──────────────┬─────────────┬────────────────┐
  │ Estructura                          │ Bytes totales│ Bytes/elem. │ × dato útil    │
  ├─────────────────────────────────────┼──────────────┼─────────────┼────────────────┤
  │ int[] (arreglo estático contiguo)   │      400,024 │        4.00 │          1.00x │
  │ ListaDoblementeEnlazada<int> propia │    4,000,048 │       40.00 │         10.00x │
  │ LinkedList<int> (.NET)              │    4,800,040 │       48.00 │         12.00x │
  │ List<int> sin capacidad inicial *   │    1,048,976 │       10.49 │          2.62x │
  └─────────────────────────────────────┴──────────────┴─────────────┴────────────────┘
  ℹ * List<int> duplica su arreglo interno al llenarse: capacidad final = 131,072 (31,072 casillas sin usar) y los arreglos anteriores quedan como basura para el GC.
  ℹ Arreglo estático subutilizado: capacidad 100,000, usados 10,000 (10 %) → 360,000 B reservados sin uso (90 % de desperdicio).
  ℹ Lista enlazada con 10,000 nodos → ≈ 400,000 B: no desperdicia capacidad, pero cada nodo paga 16 B de cabecera + 16 B de referencias.

── 2) Recorrido secuencial (suma) de N = 1,000,000 enteros · mejor de 7 corridas ───
  ┌────────────────────────────────────────────────────┬────────────┬───────────┬──────────┐
  │ Estructura                                         │ Tiempo (ms)│ ns/elem.  │ vs int[] │
  ├────────────────────────────────────────────────────┼────────────┼───────────┼──────────┤
  │ int[] contiguo                                     │      0.762 │      0.76 │     1.0x │
  │ Lista propia (nodos asignados en orden)            │      8.143 │      8.14 │    10.7x │
  │ LinkedList<int> (nodos asignados en orden)         │      9.534 │      9.53 │    12.5x │
  │ Lista propia (nodos enlazados en orden aleatorio)  │    221.696 │    221.70 │   291.1x │
  └────────────────────────────────────────────────────┴────────────┴───────────┴──────────┘
  ℹ Sumas de control: 499,999,500,000 = 499,999,500,000 = 499,999,500,000 = 499,999,500,000 → coinciden.
  ℹ El arreglo se lee en líneas de caché de 64 B (16 int por línea) y el prefetcher anticipa la siguiente; cada nodo exige seguir una referencia (dependencia de carga) y, si está disperso, un fallo de caché/TLB.

── 3) Presión sobre el Garbage Collector con N = 1,000,000 elementos vivos ───
  ┌───────────────────────────────┬─────────────┬─────────────────────┬────────────────────┐
  │ Estructura                    │ Objetos     │ GC durante creación │ GC.Collect() (ms)  │
  │                               │ en el Heap  │ gen0 / gen1 / gen2  │ con todo vivo      │
  ├───────────────────────────────┼─────────────┼─────────────────────┼────────────────────┤
  │ int[] (1 objeto en el LOH)    │           1 │           0 / 0 / 0 │              0.180 │
  │ ListaDoblementeEnlazada<int>  │   1,000,001 │           8 / 4 / 2 │             61.599 │
  └───────────────────────────────┴─────────────┴─────────────────────┴────────────────────┘
  ℹ El arreglo de int no contiene referencias: el GC lo marca como un solo objeto sin recorrer su interior.
  ℹ La lista obliga al GC a marcar 1 000 001 objetos y seguir 2 referencias por nodo; además los nodos sobreviven colecciones gen0/gen1 y se copian (promueven) hasta gen2.
```

### Sesión interactiva de la lista doble (entrada redirigida)

```bash
printf '1\n2\nMartes\n1\nLunes\n3\n1\nX\n6\nX\n4\nX\n5\n7\n1\n6\nZ\n0\n0\n' | dotnet run
```

<details>
<summary>Ver salida completa</summary>

```text
════════════════════════════════════════════════════════════
  TAREA 3.2 · ESTRUCTURAS DINÁMICAS (nodos en el Heap)
════════════════════════════════════════════════════════════
  1. Lista doblemente enlazada propia · modo interactivo
  2. Lista doblemente enlazada propia · demostración automática con verificaciones
  3. Colecciones nativas de .NET: Stack<T>, Queue<T>, LinkedList<T>
  4. Medición empírica: memoria, localidad de caché y presión del GC
  0. Salir
Opción: 1

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null (lista vacía)
  Adelante → : 
  ← Atrás    : 
  Count = 0   Primero = null   Ultimo = null   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 2
Valor: Martes
  ✔ InsertarAlFinal("Martes")

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Martes] → null
  Adelante → : Martes
  ← Atrás    : Martes
  Count = 1   Primero = [Martes]   Ultimo = [Martes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 1
Valor: Lunes
  ✔ InsertarAlInicio("Lunes")

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] ⇄ [Martes] → null
  Adelante → : Lunes Martes
  ← Atrás    : Martes Lunes
  Count = 2   Primero = [Lunes]   Ultimo = [Martes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 3
Posición (0-2): 1
Valor: X
  ✔ InsertarEnPosicion(1, "X")

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] ⇄ [X] ⇄ [Martes] → null
  Adelante → : Lunes X Martes
  ← Atrás    : Martes X Lunes
  Count = 3   Primero = [Lunes]   Ultimo = [Martes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 6
Valor a buscar: X
  ✔ Buscar("X") → índice 1

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] ⇄ [X] ⇄ [Martes] → null
  Adelante → : Lunes X Martes
  ← Atrás    : Martes X Lunes
  Count = 3   Primero = [Lunes]   Ultimo = [Martes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 4
Valor a eliminar: X
  ✔ Se eliminó "X".

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] ⇄ [Martes] → null
  Adelante → : Lunes Martes
  ← Atrás    : Martes Lunes
  Count = 2   Primero = [Lunes]   Ultimo = [Martes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 5
Posición (0-1): 7
  ✘ Valor inválido. Escriba un entero entre 0 y 1.
Posición (0-1): 1
  ✔ EliminarEnPosicion(1) → "Martes"

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] → null
  Adelante → : Lunes
  ← Atrás    : Lunes
  Count = 1   Primero = [Lunes]   Ultimo = [Lunes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 6
Valor a buscar: Z
  ✘ Buscar("Z") → -1 (no encontrado)

── ListaDoblementeEnlazada<string> ─────────────────────────
  Lista      : null ← [Lunes] → null
  Adelante → : Lunes
  ← Atrás    : Lunes
  Count = 1   Primero = [Lunes]   Ultimo = [Lunes]   Integridad = OK
  1. Insertar al inicio   2. Insertar al final   3. Insertar en posición
  4. Eliminar por valor   5. Eliminar en posición 6. Buscar   0. Volver
Operación: 0

════════════════════════════════════════════════════════════
  TAREA 3.2 · ESTRUCTURAS DINÁMICAS (nodos en el Heap)
════════════════════════════════════════════════════════════
  1. Lista doblemente enlazada propia · modo interactivo
  2. Lista doblemente enlazada propia · demostración automática con verificaciones
  3. Colecciones nativas de .NET: Stack<T>, Queue<T>, LinkedList<T>
  4. Medición empírica: memoria, localidad de caché y presión del GC
  0. Salir
Opción: 0
Fin del programa.
```

</details>
