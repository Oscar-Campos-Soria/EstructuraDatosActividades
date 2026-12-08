# Documento comparativo: memoria estática vs. memoria dinámica

**Materia:** Estructura de Datos · **Unidad 3:** Estructuras lineales · **Tarea 3.2**\
**Plataforma de pruebas:** Fedora Linux 44 x86-64 · .NET 10.0.11 · C# · GC de estación de trabajo (*workstation*), compilación Release

---

## 1. Propósito y alcance

Este documento compara dos maneras de dar memoria a una estructura lineal (pila, cola, lista):

| Enfoque | Representación en C# | Ejemplos del repositorio |
|---|---|---|
| **Estático** | Arreglo `T[]` de **capacidad fija**, contiguo, administrado con índices (`top`, `front`, `rear`) | `PilaEstatica<T>`, `ColaSimpleEstatica<T>`, `ColaCircularEstatica<T>` (Tarea 3.1) |
| **Dinámico** | **Nodos** (`class`) en el *Heap* administrado, unidos por **referencias** | `ListaDoblementeEnlazada<T>` (propia), `LinkedList<T>` (.NET), `ColaPrioridadVuelos` y `PilaBitacoraOperaciones` (Tarea 3.3) |

El análisis cubre complejidad temporal y espacial (Big-O), desperdicio de capacidad frente a sobrecarga de referencias, localidad de caché y presión sobre el *Garbage Collector* (GC). Las afirmaciones cuantitativas se respaldan con mediciones reales tomadas en esta máquina con el modo `--benchmark` del proyecto (sección 8).

> **Nota sobre `List<T>`, `Stack<T>` y `Queue<T>` de .NET.** Aunque crecen "dinámicamente", internamente son **arreglos contiguos** que se reemplazan por uno del doble de tamaño cuando se llenan (crecimiento geométrico). Por eso, en cuanto a memoria, se comportan como un **híbrido**: tienen la localidad del arreglo, pero conservan capacidad sobrante. Solo `LinkedList<T>` es una estructura enlazada de verdad.

---

## 2. Modelo de memoria de .NET relevante

### 2.1 Pila de ejecución (*stack*) vs. Heap administrado

- **Variables locales de tipo valor** (`int`, `double`, `struct`) y **las referencias** viven en la pila de ejecución del hilo o en registros; se liberan solas al terminar el método.
- **Todo objeto de tipo referencia** (`class`, arreglos, `string`) vive en el **Heap administrado**. Ahí lo reserva el *allocator* del CLR y lo libera el GC cuando ya nadie lo referencia.
- **Un arreglo `T[]` siempre es un objeto del Heap.** Lo que lo hace "estático" no es dónde vive, sino que su **tamaño no cambia** después de crearse y sus elementos son **contiguos**.

### 2.2 Distribución de un objeto en memoria (x64)

Todo objeto del Heap de .NET de 64 bits empieza con una sobrecarga fija:

```text
             ┌──────────────────────────┐
  -8 bytes   │ Object header (sync blk) │  8 B  ← bloqueo, hash code
  ref → 0    │ MethodTable*             │  8 B  ← tipo del objeto (necesario para el GC)
  +8         │ campos de instancia ...  │  n B  (alineados a 8 B)
             └──────────────────────────┘
  Tamaño mínimo de un objeto: 24 B
```

**Arreglo `int[N]`**: 8 (cabecera) + 8 (MethodTable) + 8 (longitud y relleno) + 4·N.
Medido: `new int[100_000]` → **400 024 B** = 400 000 + **24 B de sobrecarga total**. La sobrecarga se paga **una vez**.

**Nodo `NodoDoble<int>`** (Tarea 3.2):

```text
  ┌──────────────────────────┬──────┐
  │ Object header            │  8 B │
  │ MethodTable*             │  8 B │  16 B de sobrecarga de objeto
  ├──────────────────────────┼──────┤
  │ Siguiente (referencia)   │  8 B │
  │ Anterior  (referencia)   │  8 B │  16 B de enlaces
  │ Dato (int) + relleno     │  8 B │   4 B útiles + 4 B de alineación
  └──────────────────────────┴──────┘
  Total = 40 B por elemento      (medido: 4 000 048 B / 100 000 = 40,00 B)
```

**`LinkedListNode<int>`** de .NET agrega una referencia `list` (al contenedor, para validar operaciones), así que ocupa **48 B** (medido: 48,00 B por elemento).

Es decir, para guardar **4 bytes útiles** la lista doble propia gasta **40 B (10×)** y `LinkedList<int>` **48 B (12×)**. La sobrecarga se paga **por cada elemento**.

---

## 3. Complejidad temporal (Big-O)

*n* = número de elementos almacenados; *C* = capacidad del arreglo.

| Operación | Arreglo estático `T[]` | Pila/Cola estática | `List<T>` (arreglo dinámico) | Lista simple (cabeza + cola) | Lista doble (`ListaDoblementeEnlazada`) |
|---|---|---|---|---|---|
| Acceso por índice *i* | **O(1)** (dirección = base + i·tamaño) | n/a | **O(1)** | O(i) | O(min(i, n−i)) |
| Búsqueda por valor | O(n) | O(n) | O(n) | O(n) | O(n) |
| Insertar al inicio | O(n) (desplazar) | — | O(n) | **O(1)** | **O(1)** |
| Insertar al final | O(1) si hay espacio | Push/Enqueue **O(1)** | **O(1) amortizado**, O(n) al crecer | **O(1)** | **O(1)** |
| Insertar en posición *i* | O(n − i) desplazar | — | O(n − i) | O(i) para localizar + O(1) enlazar | O(min(i, n−i)) + **O(1)** |
| Eliminar al inicio | O(n) (desplazar) | Pop/Dequeue **O(1)** | O(n) | **O(1)** | **O(1)** |
| Eliminar al final | O(1) | — | O(1) | O(n) (no hay `Anterior`) | **O(1)** |
| Eliminar un nodo ya localizado | — | — | — | O(n) (hace falta el previo) | **O(1)** |
| Crecer más allá de la capacidad | **Imposible → Overflow** | **Overflow** | O(n) copia, amortizado O(1) | No aplica: sin límite | No aplica: sin límite |

Observaciones:

1. **Las pilas y colas estáticas no pierden nada en tiempo**: con índices y aritmética modular, `Push`, `Pop`, `Enqueue`, `Dequeue` y `Peek` son O(1), igual que en las versiones enlazadas. Lo que cambia es el **límite de capacidad** y el **comportamiento de la memoria**.
2. La gran ventaja algorítmica de la lista **doble** es eliminar o insertar junto a un **nodo ya localizado** en O(1). Esto es lo que aprovecha `LinkedList<T>.Remove(node)` en la demo de la *playlist*.
3. El acceso aleatorio por índice es la gran ventaja del arreglo: la dirección se **calcula**, no se **recorre**.

---

## 4. Complejidad espacial y desperdicio

### 4.1 Fórmulas

Sean *s* = tamaño del dato, *p* = tamaño de una referencia (8 B), *h* = sobrecarga por objeto (16 B) y *a* = relleno de alineación.

```text
  Estático:   M_est(n) = h_arr + C · s                       → Θ(C), sin importar n
  Dinámico:   M_din(n) = h_lista + n · (h + 2p + s + a)      → Θ(n)
  Arreglo dinámico (List<T>): h + cap · s, con  n ≤ cap < 2n → entre 1× y 2× del dato útil
```

### 4.2 Desperdicio por capacidad fija subutilizada (estático)

El arreglo reserva *C* casillas desde el inicio. Si solo se usan *n*, el desperdicio es **(C − n) · s**.
Medido: capacidad 100 000 y 10 000 usados (10 %) → **360 000 B reservados sin uso (90 %)**.

Además, la **cola simple lineal** (Tarea 3.1) agrega una forma propia de desperdicio. Las casillas anteriores a `front` ya se liberaron, pero no se pueden volver a usar (**falsa saturación**). En la demo, la cola queda con `front = 5`, `rear = 4`: vacía **y** llena al mismo tiempo. La **cola circular** elimina este problema con `(i + 1) % C`, sin cambiar la complejidad.

### 4.3 Sobrecarga por referencias (dinámico)

La lista no desperdicia capacidad, pero cada elemento paga `h + 2p + a = 36 B` adicionales a sus 4 B útiles (para `int`).

### 4.4 Punto de equilibrio

Igualando ambos consumos (despreciando cabeceras únicas):

```text
  C · s = n · (s + h + 2p + a)   ⇒   n / C = s / (s + h + 2p + a) = 4 / 40 = 10 %
```

**Si la ocupación esperada del arreglo es menor que ~10 %, la lista doble de `int` consume menos memoria; si es mayor, el arreglo gana.** La medición lo confirma: un `int[100 000]` ocupado al 10 % (400 024 B) cuesta prácticamente lo mismo que una lista con 10 000 nodos (≈ 400 000 B).

Con datos más grandes, la sobrecarga relativa del nodo baja. Por ejemplo, con un `struct` de 64 B el umbral es 64 / 96 ≈ 67 %, y la lista se vuelve competitiva con ocupaciones moderadas.

---

## 5. Localidad de caché (*CPU cache locality*)

La CPU no lee bytes sueltos de la RAM. Lee **líneas de caché de 64 B**, y un acceso a RAM cuesta del orden de **cien veces** más que un acierto en L1.

- **Arreglo contiguo.** Un `int[]` mete **16 elementos por línea**. El recorrido es secuencial y el *hardware prefetcher* detecta el patrón y trae las siguientes líneas antes de que se pidan. El JIT puede además eliminar comprobaciones de límites y usar instrucciones vectoriales (SIMD).
- **Lista enlazada.** Cada paso necesita leer `nodo.Siguiente` **antes** de saber a dónde ir. Es una cadena de **dependencias de carga**, así que el procesador no puede adelantar trabajo. Con 40 B por nodo, en cada línea de 64 B caben 1,6 elementos en lugar de 16.
- **Nodos dispersos.** Si los nodos se crearon en distintos momentos o el GC los reacomodó, nodos vecinos en la lista pueden estar en páginas distintas. Entonces cada paso puede ser un **fallo de caché y de TLB**.

**Medición (recorrido de 1 000 000 de `int`, mejor de 7 corridas, Release):**

| Estructura | Tiempo | ns/elemento | Relativo |
|---|---:|---:|---:|
| `int[]` contiguo | 0,762 ms | 0,76 | **1,0×** |
| Lista propia (nodos asignados en orden) | 8,143 ms | 8,14 | 10,7× |
| `LinkedList<int>` (nodos asignados en orden) | 9,534 ms | 9,53 | 12,5× |
| Lista propia (nodos enlazados en orden aleatorio) | 221,696 ms | 221,70 | **291,1×** |

Las cuatro estructuras tienen el **mismo Big-O (Θ(n))** para recorrer. Aun así, la diferencia real es de **10× a 290×**: la notación asintótica oculta la constante que impone la jerarquía de memoria. El caso "en orden" es favorable para la lista porque el *allocator* de .NET (*bump pointer*) coloca nodos consecutivos en direcciones consecutivas. Una lista que ha sufrido muchas inserciones y eliminaciones se parece más al caso aleatorio.

---

## 6. Presión sobre el Garbage Collector

El GC de .NET es **generacional** (gen0, gen1, gen2) y **compactador**. Además, todo objeto de 85 000 B o más va al **Large Object Heap (LOH)**, que se colecta junto con gen2 y por defecto no se compacta. El costo de una colección es proporcional, sobre todo, a los **objetos vivos y las referencias que debe marcar**.

| Factor | Arreglo `int[]` | Lista enlazada de `int` |
|---|---|---|
| Objetos en el Heap | **1** | **n + 1** |
| Referencias que el GC debe seguir | **0** (el tipo `int[]` está marcado como "sin punteros", así que el GC ni siquiera revisa su contenido) | **2n** (`Siguiente`, `Anterior`) |
| Asignaciones | 1 asignación grande | n asignaciones pequeñas que agotan el presupuesto de gen0 y provocan colecciones |
| Promoción | Nace en el LOH (si ≥ 85 000 B) y no se copia | Los nodos que sobreviven se **copian** de gen0 a gen1 y de gen1 a gen2 |
| *Write barrier* | No aplica a `int` | Cada asignación `nodo.Siguiente = x` pasa por la barrera de escritura del GC (*card marking*) |
| Fragmentación | Ninguna interna | Al compactar, el GC puede alterar el orden físico de los nodos |

**Medición (1 000 000 de elementos):**

| Estructura | Objetos en el Heap | Colecciones durante la creación (gen0 / gen1 / gen2)* | `GC.Collect()` completo con todo vivo |
|---|---:|---:|---:|
| `int[]` | 1 | 0 / 0 / 0 | **0,180 ms** |
| `ListaDoblementeEnlazada<int>` | 1 000 001 | 8 / 4 / 2 | **61,599 ms** (≈ 340× más) |

\* `GC.CollectionCount(k)` también cuenta las colecciones de generaciones superiores: una colección de gen2 incrementa los tres contadores.

Para aplicaciones interactivas o de tiempo real, como la torre de control de la Tarea 3.3, esto significa **pausas** potenciales. Ahí el tamaño de la cola es pequeño (decenas de vuelos), así que la presión es insignificante. Pero con millones de elementos de larga vida, una estructura respaldada por arreglo es mucho más amable con el GC.

---

## 7. Otros criterios de diseño

| Criterio | Estático | Dinámico |
|---|---|---|
| Capacidad | Fija: hay que estimarla de antemano; Overflow si se excede | Ilimitada (hasta agotar el Heap → `OutOfMemoryException`) |
| Previsibilidad | Memoria conocida desde el arranque; ninguna asignación durante la operación | Una asignación por inserción, de latencia variable |
| Seguridad ante fallos | Overflow/Underflow explícitos y fáciles de probar | Underflow explícito; el "Overflow" se vuelve agotamiento de memoria |
| Inserción/eliminación intermedia | Costosa (desplazar elementos) | Barata si se tiene el nodo |
| Acceso aleatorio | O(1) | O(n) |
| Facilidad de implementación | Alta (índices) | Media (enlaces y casos borde: vacía, un solo nodo, extremos) |
| Serialización / interoperabilidad | Directa (bloque contiguo; `Span<T>`, E/S, SIMD) | Hay que recorrer los nodos |

---

## 8. Reproducir las mediciones

```bash
cd Tarea3_2_EstructurasDinamicas
dotnet build -c Release
dotnet run -c Release -- --benchmark
```

Salida real capturada en Fedora 44 (.NET 10.0.11, Release):

```text
── 1) Memoria asignada en el Heap para N = 100,000 enteros (Int32 = 4 B de dato útil) ───
  │ int[] (arreglo estático contiguo)   │      400,024 │        4.00 │          1.00x │
  │ ListaDoblementeEnlazada<int> propia │    4,000,048 │       40.00 │         10.00x │
  │ LinkedList<int> (.NET)              │    4,800,040 │       48.00 │         12.00x │
  │ List<int> sin capacidad inicial *   │    1,048,976 │       10.49 │          2.62x │
  * capacidad final = 131,072 (31,072 casillas sin usar)

── 2) Recorrido secuencial (suma) de N = 1,000,000 enteros · mejor de 7 corridas ───
  │ int[] contiguo                                     │      0.762 │      0.76 │     1.0x │
  │ Lista propia (nodos asignados en orden)            │      8.143 │      8.14 │    10.7x │
  │ LinkedList<int> (nodos asignados en orden)         │      9.534 │      9.53 │    12.5x │
  │ Lista propia (nodos enlazados en orden aleatorio)  │    221.696 │    221.70 │   291.1x │

── 3) Presión sobre el Garbage Collector con N = 1,000,000 elementos vivos ───
  │ int[] (1 objeto en el LOH)    │           1 │           0 / 0 / 0 │              0.180 │
  │ ListaDoblementeEnlazada<int>  │   1,000,001 │           8 / 4 / 2 │             61.599 │
```

Los tiempos varían según el equipo y la carga del sistema. Los bytes por elemento son deterministas para el mismo runtime y arquitectura.

---

## 9. ¿Cuándo usar cada enfoque?

| Situación | Recomendación |
|---|---|
| Tamaño máximo conocido y acotado (búferes, colas de E/S, sistemas embebidos, tiempo real) | **Pila o cola estática circular** |
| Tamaño desconocido; la mayoría de las operaciones son en los extremos | **`Stack<T>` / `Queue<T>`** (arreglo dinámico: localidad + crecimiento) |
| Muchas inserciones o eliminaciones en medio, teniendo ya el nodo (LRU, *playlist*, editor) | **Lista doblemente enlazada** |
| Acceso aleatorio por índice frecuente | **Arreglo / `List<T>`** |
| Millones de elementos de vida larga | **Arreglo** (menos presión de GC y mejor caché) |
| Ocupación esperada muy baja respecto a la capacidad máxima (< ~10 % para `int`) | **Lista enlazada** (no reserva lo que no usa) |
| Cola de prioridad pequeña que se muestra ordenada (Tarea 3.3) | **Lista enlazada ordenada**; para *n* grande, *heap* binario sobre arreglo |

---

## 10. Conclusiones

1. **Estático y dinámico no se distinguen por su Big-O en las operaciones de pila y cola**: ambos ofrecen O(1). Se distinguen por la **capacidad** (fija vs. ilimitada) y por el **costo constante** de la memoria.
2. El enfoque estático **desperdicia la capacidad no usada**; el dinámico **paga una sobrecarga por elemento** (16 B de cabecera + 8 B por referencia en .NET x64). Para `int`, el punto de equilibrio es cerca del **10 % de ocupación**.
3. La **localidad de caché** domina el rendimiento real: recorrer un arreglo fue **~11× más rápido** que una lista con nodos contiguos y **~290× más rápido** que una lista fragmentada, aunque los tres recorridos son Θ(n).
4. Las estructuras enlazadas **multiplican el trabajo del GC**: n objetos y 2n referencias que marcar, promociones entre generaciones y *write barriers*. Una colección completa con un millón de nodos vivos tardó **~340×** más que con un arreglo equivalente.
5. La elección correcta depende del **patrón de uso**. La cola circular estática es ideal si el máximo se conoce; la lista doble, si se necesita flexibilidad y modificaciones locales O(1). Las colecciones de .NET (`Stack<T>`, `Queue<T>`, `List<T>`) combinan lo mejor de ambos mundos con arreglos que crecen geométricamente.

---

## Referencias

- Microsoft Learn. *Fundamentals of garbage collection*. <https://learn.microsoft.com/dotnet/standard/garbage-collection/fundamentals>
- Microsoft Learn. *The large object heap on Windows systems* (umbral de 85 000 bytes, aplica al runtime en todas las plataformas). <https://learn.microsoft.com/dotnet/standard/garbage-collection/large-object-heap>
- Microsoft Learn. *Collections and data structures* y documentación de `LinkedList<T>`, `Stack<T>` y `Queue<T>`. <https://learn.microsoft.com/dotnet/standard/collections/>
- Cormen, T. H., Leiserson, C. E., Rivest, R. L. y Stein, C. *Introduction to Algorithms*, 4.ª ed., MIT Press, 2022, cap. 10 (*Elementary Data Structures*).
- Drepper, U. *What Every Programmer Should Know About Memory*, Red Hat, 2007.
