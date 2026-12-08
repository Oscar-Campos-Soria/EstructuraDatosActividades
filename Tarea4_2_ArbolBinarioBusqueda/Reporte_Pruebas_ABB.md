<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 4: <b>Estructuras No Lineales</b></p>
<h1>Tarea 4.2 — Árbol Binario de Búsqueda: reporte de implementación y pruebas</h1>
<p class="sub">Implementación desde cero con nodos dinámicos en C# / .NET 10<br>Inserción · Búsqueda · Eliminación (3 casos) · Recorridos · Suite automatizada</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · .NET SDK 10.0.400 · C# 14</td></tr>
<tr><td>Fecha</td><td>7 de diciembre de 2026</td></tr>
</table>
</div>

# Reporte de pruebas: Árbol Binario de Búsqueda

## Índice

1. [Objetivo y alcance](#1-objetivo-y-alcance)
2. [Diseño: nodos dinámicos y propiedad de orden](#2-diseño-nodos-dinámicos-y-propiedad-de-orden)
3. [Diagrama de clases](#3-diagrama-de-clases)
4. [Algoritmos](#4-algoritmos)
5. [Análisis de complejidad](#5-análisis-de-complejidad)
6. [Estrategia de pruebas](#6-estrategia-de-pruebas)
7. [Salida real de la suite de pruebas](#7-salida-real-de-la-suite-de-pruebas)
8. [Sesión interactiva](#8-sesión-interactiva)
9. [Conclusiones](#9-conclusiones)

---

## 1. Objetivo y alcance

El objetivo es implementar **desde cero**, con memoria dinámica (nodos en el *Heap* enlazados por referencias), un **Árbol Binario de Búsqueda** genérico en C#, y verificar su correcto funcionamiento con una **suite de pruebas automatizadas**.

**Restricción cumplida:** no se usan `SortedSet<T>` ni `SortedDictionary<TKey,TValue>`. Las únicas colecciones de .NET empleadas son *auxiliares*:

- `List<T>`, para devolver el resultado de un recorrido;
- `Queue<T>` y `Stack<T>`, para los recorridos iterativos por niveles y la verificación de integridad;
- `HashSet<T>`, solo como **oráculo de referencia** en la prueba de estrés.

| Requisito | Implementación |
|---|---|
| `NodoABB<T>` con `Dato`, `Izquierdo`, `Derecho`, `T : IComparable<T>` | `Estructuras/NodoABB.cs` |
| Inserción manteniendo el orden, con duplicados controlados | `Insertar` iterativo; devuelve `ResultadoInsercion` (rechaza duplicados) |
| Búsqueda con ruta y conteo de comparaciones | `Buscar` → `ResultadoBusqueda<T>` (`Nodo`, `Ruta`, `Comparaciones`, `Nivel`) y `Contiene` |
| Eliminación con los **3 casos** | `Eliminar(dato, estrategia)` → `ResultadoEliminacion<T>` (`Caso`, `Reemplazo`) |
| Sucesor **o** predecesor inorden | `EstrategiaReemplazo.SucesorInorden` / `PredecesorInorden` |
| Preorden, Inorden, Postorden | Recursivos; además `PorNiveles` (BFS) |
| Impresión jerárquica ASCII, altura y cantidad de nodos | `DibujarJerarquico`, `DibujarVertical`, `Altura`, `ContarNodos`, `ContarHojas` |
| Menú interactivo y suite automatizada | `UI/MenuPrincipal.cs` y `UI/PruebasABB.cs` (24 pruebas) |

---

## 2. Diseño: nodos dinámicos y propiedad de orden

Cada `NodoABB<T>` es un objeto independiente en el *Heap* administrado de .NET. El árbol solo guarda la referencia `Raiz` y un contador `Count`. Los nodos se crean con `new` al insertar y se vuelven inalcanzables (el GC los recolecta) al eliminarlos.

```text
   ArbolBinarioBusqueda<int>                Heap administrado
   ┌──────────────────────┐          ┌──────────────┐
   │ Raiz  ●──────────────┼────────▶ │ Dato = 50    │
   │ Count = 10           │          │ Izq ●  Der ● │
   └──────────────────────┘          └──┼────────┼──┘
                                        ▼        ▼
                              ┌──────────────┐ ┌──────────────┐
                              │ Dato = 30    │ │ Dato = 70    │
                              │ Izq ●  Der ● │ │ Izq ●  Der ● │   …
                              └──────────────┘ └──────────────┘
```

**Invariante (propiedad ABB):** para todo nodo *x*, cada dato del subárbol izquierdo es **menor** que `x.Dato` y cada dato del subárbol derecho es **mayor**. No basta con comparar cada nodo con su padre: hay que respetar los límites heredados de **todos** los ancestros. Por eso `VerificarPropiedadABB()` propaga un intervalo (mín, máx) en cada descenso y además compara el número de nodos alcanzables con `Count`. Las pruebas invocan este método después de **cada** modificación.

**Duplicados.** El árbol se comporta como un **conjunto**: `Insertar` de un valor existente devuelve `Insertado = false`, informa en qué nivel ya estaba el valor y **no modifica** la estructura. Se eligió esta política porque mantiene el invariante estricto (`<` y `>`) y simplifica la eliminación.

**Iterativo frente a recursivo.** `Insertar`, `Buscar`, `Eliminar`, `Altura` y la verificación son **iterativos**. Un ABB degenerado de altura 999 (prueba P-22) no arriesga un `StackOverflowException`. Los recorridos en profundidad se dejaron **recursivos** porque reflejan directamente su definición matemática.

---

## 3. Diagrama de clases

<div class="figura">
<img src="diagramas/clases_abb.svg" alt="Diagrama de clases de la Tarea 4.2" width="100%">
<p class="pie">Figura 1. Diagrama de clases UML (generado con Graphviz). En azul, el dominio; en blanco, los objetos de resultado; en gris, las enumeraciones; en verde, la interfaz de consola.</p>
</div>

```text
Tarea4_2_ArbolBinarioBusqueda/
├── Program.cs                     # menú | --pruebas | --ayuda
├── Estructuras/
│   ├── NodoABB.cs                 # Dato, Izquierdo, Derecho, EsHoja, Grado
│   ├── ArbolBinarioBusqueda.cs    # Insertar, Buscar, Eliminar, recorridos, métricas, dibujo
│   └── Resultados.cs              # ResultadoInsercion/Busqueda/Eliminacion, CasoEliminacion, EstrategiaReemplazo
├── UI/
│   ├── Consola.cs · Vistas.cs · MenuPrincipal.cs · PruebasABB.cs
└── diagramas/                     # .dot + .svg (clases, árbol de ejemplo, 3 casos de eliminación)
```

---

## 4. Algoritmos

### 4.1 Inserción

```text
Insertar(x):
    si Raiz = null:  Raiz ← nuevo Nodo(x);  devolver (insertado, nivel 0)
    actual ← Raiz
    repetir:
        c ← x.CompareTo(actual.Dato)
        si c = 0:  devolver (DUPLICADO, sin cambios)
        si c < 0:
            si actual.Izquierdo = null:  actual.Izquierdo ← nuevo Nodo(x);  devolver
            actual ← actual.Izquierdo
        si no:
            si actual.Derecho = null:    actual.Derecho ← nuevo Nodo(x);    devolver
            actual ← actual.Derecho
```

El nodo nuevo **siempre** queda como hoja. La forma del árbol depende del **orden de llegada** de los datos.

<div class="figura">
<img src="diagramas/abb_ejemplo.svg" alt="ABB de ejemplo" width="75%">
<p class="pie">Figura 2. ABB construido con la secuencia 50 30 70 20 40 60 80 35 45 65. Hojas en naranja.</p>
</div>

### 4.2 Búsqueda

En cada nodo se compara una vez y se **descarta un subárbol completo**. La ruta recorrida y el número de comparaciones se devuelven para fines didácticos. Por ejemplo, `Buscar(45)` recorre 50 → 30 → 40 → 45 con **4 comparaciones**. Una búsqueda fallida termina al encontrar una referencia `null`: `Buscar(55)` recorre 50 → 70 → 60 → null con **3 comparaciones**.

### 4.3 Eliminación: los tres casos

```text
Eliminar(x, estrategia):
    localizar nodo z con z.Dato = x y su padre p           // si no existe: NoEncontrado
    CASO 1  z es hoja:            ReemplazarEnPadre(p, z, null)
    CASO 2  z tiene un solo hijo h: ReemplazarEnPadre(p, z, h)          // el hijo "sube"
    CASO 3  z tiene dos hijos:
        si estrategia = Sucesor:   s ← mínimo de z.Derecho     (s no tiene hijo izquierdo)
        si no:                     s ← máximo de z.Izquierdo   (s no tiene hijo derecho)
        z.Dato ← s.Dato                                     // copiar la clave
        eliminar s de su posición original                  // se reduce al caso 1 o 2
    Count ← Count − 1
```

`ReemplazarEnPadre` actualiza `Raiz` si `p = null`. Así se eliminan correctamente las raíces (pruebas P-18, P-19 y P-21).

<div class="figura">
<img src="diagramas/caso1_hoja.svg" alt="Caso 1: hoja" width="78%">
<p class="pie">Figura 3. Caso 1: eliminar una hoja (20). Solo cambia una referencia del padre.</p>
</div>

<div class="figura">
<img src="diagramas/caso2_un_hijo.svg" alt="Caso 2: un hijo" width="78%">
<p class="pie">Figura 4. Caso 2: eliminar un nodo con un solo hijo (60). Su hijo 65 ocupa su lugar.</p>
</div>

<div class="figura">
<img src="diagramas/caso3_dos_hijos.svg" alt="Caso 3: dos hijos" width="78%">
<p class="pie">Figura 5. Caso 3: eliminar un nodo con dos hijos (30). Se copia el sucesor inorden 35 y se elimina el 35 original.</p>
</div>

**¿Por qué el sucesor inorden conserva el orden?** El sucesor *s* es el menor valor mayor que *z*. Al ponerlo en el lugar de *z*:

- todo el subárbol izquierdo sigue siendo menor, porque era menor que *z* < *s*;
- todo el resto del subárbol derecho sigue siendo mayor, porque *s* era su mínimo.

El razonamiento es simétrico para el predecesor. Además, *s* tiene a lo más un hijo (el sucesor no puede tener hijo izquierdo), así que su eliminación es un caso 1 o 2. Se implementan las dos variantes de posición del sucesor: **no adyacente** (P-13: el 35 es nieto) y **hijo derecho directo** (P-18: el 65 es hijo de la raíz).

### 4.4 Recorridos en profundidad

| Recorrido | Orden | Resultado en el árbol de ejemplo | Uso típico |
|---|---|---|---|
| Preorden | Raíz → Izq → Der | 50 30 20 40 35 45 70 60 65 80 | Copiar o serializar el árbol (reinsertarlo en este orden reproduce la misma forma) |
| **Inorden** | Izq → Raíz → Der | **20 30 35 40 45 50 60 65 70 80** | **Listar ordenado** (propiedad del ABB) |
| Postorden | Izq → Der → Raíz | 20 35 45 40 30 65 60 80 70 50 | Liberar nodos, evaluar expresiones |
| Por niveles | BFS con cola | 50 30 70 20 40 60 80 35 45 65 | Dibujo por niveles, altura |

**Inorden produce el orden ascendente.** Por inducción sobre la altura: el inorden visita primero todo el subárbol izquierdo (menores, ya ordenados por hipótesis), después la raíz y al final todo el subárbol derecho (mayores, ordenados). Las pruebas P-05 y P-06 lo comprueban contra `Array.Sort`, y la P-23 sobre más de 900 claves aleatorias.

### 4.5 Visualización

- `DibujarJerarquico()` usa el estilo de `tree`: `├──` y `└──`, con `(I)` y `(D)` para cada lado y `∅` para un hijo ausente.
- `DibujarVertical()` coloca cada nodo en la columna que le corresponde por su **posición inorden**. La proyección horizontal del dibujo es, por tanto, la secuencia ordenada. Las ramas se trazan con `┌ ─ ┴ ┐ ┘ └`.

---

## 5. Análisis de complejidad

*n* = número de nodos; *h* = altura (en aristas).

| Operación | Mejor caso | Caso promedio (inserciones aleatorias) | Peor caso (degenerado) | Espacio auxiliar |
|---|---|---|---|---|
| `Insertar` | O(1) (raíz) | O(log n) | O(n) | O(1) (iterativo) |
| `Buscar` / `Contiene` | O(1) | O(log n) | O(n) | O(h) para la ruta |
| `Eliminar` (3 casos) | O(1) | O(log n) | O(n) | O(1) |
| `Minimo` / `Maximo` | O(1) | O(log n) | O(n) | O(1) |
| Pre/In/Postorden | Θ(n) | Θ(n) | Θ(n) | O(h) (pila de recursión) |
| `PorNiveles`, `Altura`, `ContarNodos` | Θ(n) | Θ(n) | Θ(n) | O(ancho máximo) |
| `VerificarPropiedadABB` | Θ(n) | Θ(n) | Θ(n) | O(h) |

La prueba **P-22** mide la diferencia entre ambos extremos. Con 1 000 claves insertadas **en orden**, el árbol degenera en una lista: altura 999, y buscar la clave 1000 cuesta **1 000 comparaciones**. Con las mismas claves insertadas por **medianas**, la altura es 9 = ⌊log₂ 1000⌋ y la misma búsqueda cuesta **10 comparaciones**. Por eso existen los árboles autobalanceados (AVL, Rojo-Negro) vistos en la Tarea 4.1. En la prueba de estrés aleatoria (P-23), con 934 nodos finales, la altura fue **19**. Está muy lejos del peor caso (933) y es del orden logarítmico esperado: para un ABB construido con inserciones aleatorias, la altura esperada es ≈ 4.31·ln n ≈ 29 y la profundidad promedio de un nodo es ≈ 2·ln n ≈ 14 (Devroye, 1986).

---

## 6. Estrategia de pruebas

La suite (`dotnet run -- --pruebas`) contiene **24 pruebas en 5 grupos**. Cada prueba imprime su escenario y la salida obtenida, y termina en **PASA** o **FALLA**. El proceso devuelve el código 0 solo si todas pasan.

| Grupo | Pruebas | Qué verifica |
|---|---|---|
| A · Árbol vacío | P-01 | Count = 0, altura −1, recorridos vacíos, Buscar/Eliminar sin excepción, `Minimo()` lanza `InvalidOperationException` |
| B · Inserción y recorridos | P-02 … P-09 | 10 inserciones; duplicado rechazado; preorden, inorden (= `Array.Sort`), postorden y por niveles exactos; altura, hojas, mínimo y máximo |
| C · Búsqueda | P-10 … P-12 | Búsqueda exitosa y fallida con **ruta y comparaciones exactas**; búsqueda de la raíz; `Contiene` |
| D · Eliminación | P-13 … P-21 | **Los 3 casos**, incluidas las variantes izquierda/derecha del caso 2, sucesor adyacente y no adyacente, eliminación de la raíz, **predecesor**, valor inexistente y vaciado total con verificación de integridad en cada paso |
| E · Volumen | P-22 … P-24 | Degeneración frente a balance (1 000 claves); **20 000 operaciones aleatorias** contrastadas con `HashSet<int>` como oráculo; genéricos con `string` |

**Resumen de los casos de eliminación probados:**

| ID | Valor | Caso | Reemplazo | Inorden resultante | Integridad |
|---|---|---|---|---|:---:|
| P-13 | 30 | 3 · dos hijos (sucesor no adyacente) | 35 | 20 35 40 45 50 60 65 70 80 | ✔ |
| P-14 | 20 | 1 · hoja | — | 35 40 45 50 60 65 70 80 | ✔ |
| P-15 | 60 | 2 · un hijo derecho | 65 | 35 40 45 50 65 70 80 | ✔ |
| P-16 | 80 | 1 · hoja | — | 35 40 45 50 65 70 | ✔ |
| P-17 | 70 | 2 · un hijo izquierdo | 65 | 35 40 45 50 65 | ✔ |
| P-18 | 50 (raíz) | 3 · dos hijos (sucesor = hijo derecho) | 65 | 35 40 45 65 | ✔ |
| P-19 | 50 (raíz) | 3 · dos hijos con **predecesor** | 45 | 20 30 35 40 45 60 65 70 80 | ✔ |
| P-20 | 99 | No encontrado | — | sin cambios | ✔ |
| P-21 | raíz × 9 | Todos, sucesivamente | — | árbol vacío | ✔ |

---

## 7. Salida real de la suite de pruebas

`dotnet run -- --pruebas` en Fedora Linux 44 x86-64, .NET 10.0.11:

```text
════════════════════════════════════════════════════════════
  SUITE DE PRUEBAS AUTOMATIZADAS · ArbolBinarioBusqueda<T>
════════════════════════════════════════════════════════════

── Grupo A · Árbol vacío (casos límite) ────────────────────

[P-01] Árbol vacío: Count = 0, Altura = -1, recorridos vacíos, Buscar/Eliminar fallan sin excepción, Minimo() lanza
   Resultado: Count = 0, Altura = -1, Buscar(5) = False, Eliminar(5) = NoEncontrado, Minimo() lanza InvalidOperationException = True
  ✔ PASA

── Grupo B · Inserción y recorridos ────────────────────────
  Insertando en orden: 50 30 70 20 40 60 80 35 45 65
    Insertar(50) → nivel 0, raíz, 0 comparación(es)
    Insertar(30) → nivel 1, hijo izquierdo de 50, 1 comparación(es)
    Insertar(70) → nivel 1, hijo derecho de 50, 1 comparación(es)
    Insertar(20) → nivel 2, hijo izquierdo de 30, 2 comparación(es)
    Insertar(40) → nivel 2, hijo derecho de 30, 2 comparación(es)
    Insertar(60) → nivel 2, hijo izquierdo de 70, 2 comparación(es)
    Insertar(80) → nivel 2, hijo derecho de 70, 2 comparación(es)
    Insertar(35) → nivel 3, hijo izquierdo de 40, 3 comparación(es)
    Insertar(45) → nivel 3, hijo derecho de 40, 3 comparación(es)
    Insertar(65) → nivel 3, hijo derecho de 60, 3 comparación(es)

                    50
        ┌───────────┴────────┐
        30                   70
     ┌──┴─────┐        ┌─────┴──┐
     20       40       60       80
           ┌──┴──┐     └──┐
           35    45       65

    50  (raíz)
    ├── 30 (I)
    │   ├── 20 (I)
    │   └── 40 (D)
    │       ├── 35 (I)
    │       └── 45 (D)
    └── 70 (D)
        ├── 60 (I)
        │   ├── ∅ (I)
        │   └── 65 (D)
        └── 80 (D)

[P-02] Inserción de 10 valores: Count = 10 y propiedad ABB válida
   Resultado: Count = 10, integridad = True
  ✔ PASA

[P-03] Duplicado controlado: Insertar(40) se rechaza y el árbol no cambia
   Resultado: Insertado = False (encontrado en nivel 2 tras 3 comparaciones), Count = 10
  ✔ PASA

[P-04] Preorden (Raíz-Izq-Der): esperado [50 30 20 40 35 45 70 60 65 80]
   Resultado: obtenido [50 30 20 40 35 45 70 60 65 80]
  ✔ PASA

[P-05] Inorden (Izq-Raíz-Der) = datos en orden ascendente: esperado [20 30 35 40 45 50 60 65 70 80]
   Resultado: obtenido [20 30 35 40 45 50 60 65 70 80]
  ✔ PASA

[P-06] Inorden coincide con Array.Sort() de la entrada
   Resultado: Array.Sort = 20 30 35 40 45 50 60 65 70 80
  ✔ PASA

[P-07] Postorden (Izq-Der-Raíz): esperado [20 35 45 40 30 65 60 80 70 50]
   Resultado: obtenido [20 35 45 40 30 65 60 80 70 50]
  ✔ PASA

[P-08] Por niveles (BFS): esperado [50 30 70 20 40 60 80 35 45 65]
   Resultado: obtenido [50 30 70 20 40 60 80 35 45 65]
  ✔ PASA

[P-09] Métricas: altura 3, 10 nodos, 5 hojas (20 35 45 65 80), mínimo 20, máximo 80
   Resultado: Altura = 3, nodos = 10, hojas = 5, min = 20, max = 80
  ✔ PASA

── Grupo C · Búsqueda (ruta y comparaciones) ───────────────

[P-10] Búsqueda exitosa de 45: ruta 50 → 30 → 40 → 45, 4 comparaciones, nivel 3
   Resultado: Encontrado = True, ruta = 50 → 30 → 40 → 45, comparaciones = 4, nivel = 3
  ✔ PASA

[P-11] Búsqueda fallida de 55: se detiene en una referencia null tras 50 → 70 → 60
   Resultado: Encontrado = False, ruta = 50 → 70 → 60 → null, comparaciones = 3
  ✔ PASA

[P-12] Búsqueda de la raíz: 1 comparación; Contiene(80) = true, Contiene(-1) = false
   Resultado: comparaciones = 1, nivel = 0, Contiene(80) = True, Contiene(-1) = False
  ✔ PASA

── Grupo D · Eliminación: los 3 casos clásicos ─────────────

[P-13] Caso 3 (dos hijos, sucesor no adyacente): eliminar 30 → sucesor inorden 35 = mín(subárbol der.)
   Resultado: Caso 3 · dos hijos, reemplazo = 35; inorden = 20 35 40 45 50 60 65 70 80; integridad = True
  ✔ PASA
                 50
        ┌────────┴────────┐
        35                70
     ┌──┴──┐        ┌─────┴──┐
     20    40       60       80
           └──┐     └──┐
              45       65

[P-14] Caso 1 (hoja): eliminar 20
   Resultado: Caso 1 · nodo hoja; inorden = 35 40 45 50 60 65 70 80; integridad = True
  ✔ PASA
              50
     ┌────────┴────────┐
     35                70
     └──┐        ┌─────┴──┐
        40       60       80
        └──┐     └──┐
           45       65

[P-15] Caso 2 (un hijo derecho): eliminar 60 → 65 sube como hijo izquierdo de 70
   Resultado: Caso 2 · un solo hijo (derecho), reemplazo = 65; inorden = 35 40 45 50 65 70 80; integridad = True
  ✔ PASA
              50
     ┌────────┴─────┐
     35             70
     └──┐        ┌──┴──┐
        40       65    80
        └──┐
           45

[P-16] Caso 1 (hoja): eliminar 80, que deja a 70 con un solo hijo
   Resultado: Caso 1 · nodo hoja; inorden = 35 40 45 50 65 70; integridad = True
  ✔ PASA
              50
     ┌────────┴─────┐
     35             70
     └──┐        ┌──┘
        40       65
        └──┐
           45

[P-17] Caso 2 (un hijo izquierdo): eliminar 70 → 65 sube como hijo derecho de 50
   Resultado: Caso 2 · un solo hijo (izquierdo), reemplazo = 65; inorden = 35 40 45 50 65; integridad = True
  ✔ PASA
              50
     ┌────────┴──┐
     35          65
     └──┐
        40
        └──┐
           45

[P-18] Caso 3 (dos hijos, RAÍZ; el sucesor es el hijo derecho directo): eliminar 50 → 65
   Resultado: Caso 3 · dos hijos, reemplazo = 65; inorden = 35 40 45 65; integridad = True
  ✔ PASA
              65
     ┌────────┘
     35
     └──┐
        40
        └──┐
           45

[P-19] Caso 3 con PREDECESOR inorden (árbol original): eliminar 50 → 45 = máx(subárbol izq.)
   Resultado: Caso 3 · dos hijos, reemplazo = 45; inorden = 20 30 35 40 45 60 65 70 80; integridad = True
  ✔ PASA
                 45
        ┌────────┴────────┐
        30                70
     ┌──┴─────┐     ┌─────┴──┐
     20       40    60       80
           ┌──┘     └──┐
           35          65

[P-20] Eliminar un valor inexistente (99): NoEncontrado, el árbol no cambia
   Resultado: Caso = NoEncontrado, comparaciones = 3, Count = 9
  ✔ PASA

[P-21] Vaciar eliminando la raíz repetidamente: integridad tras cada paso; Raiz = null, Count = 0
   Resultado: 9 eliminaciones de raíz, integridad en todos los pasos = True, Count = 0
  ✔ PASA

── Grupo E · Volumen, degeneración y genéricos ─────────────

[P-22] 1 000 claves ordenadas → árbol degenerado (lista): altura 999; insertadas por medianas → altura 9
   Resultado: Altura degenerado = 999, balanceado = 9; Buscar(1000): 1000 vs 10 comparaciones
  ✔ PASA

[P-23] Estrés aleatorio: 20 000 operaciones (semilla 2026) contrastadas con HashSet<int>; integridad cada 1 000
   Resultado: 6,580 inserciones, 6,822 eliminaciones, 6,598 búsquedas; Count final = 934, altura = 19, inorden = referencia ordenada → True
  ✔ PASA

[P-24] Genéricos: ArbolBinarioBusqueda<string> ordena alfabéticamente (IComparable<string>): esperado [acuña monclova monterrey parras saltillo torreón zacatecas]
   Resultado: obtenido [acuña monclova monterrey parras saltillo torreón zacatecas]
  ✔ PASA

  ✔ RESULTADO: 24/24 pruebas aprobadas.
$ echo $?
0
```

---

## 8. Sesión interactiva

Se alimentó el menú por *pipe* con la siguiente secuencia:

1. Cargar el árbol de ejemplo.
2. Buscar 45 (existe) y 55 (no existe).
3. Insertar `25 40 90 x`: incluye un duplicado y una entrada inválida.
4. Eliminar 40 (dos hijos, con sucesor), 20 (un hijo) y la raíz 50 (con predecesor).
5. Mostrar los recorridos, las estadísticas y el dibujo.

```bash
printf '7\n2\n45\n2\n55\n1\n25 40 90 x\n3\n40\n1\n3\n20\n1\n3\n50\n2\n4\n6\n5\n0\n' | dotnet run
```

Salida real (se omiten las líneas de opciones del menú):

```text
(Se omiten las líneas de opciones del menú.)
═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 0 · altura: -1
═════════════════════════════════════════════════════════════════
Opción: 7
  ✔ Árbol de ejemplo cargado (10 nodos).
                    50
        ┌───────────┴────────┐
        30                   70
     ┌──┴─────┐        ┌─────┴──┐
     20       40       60       80
           ┌──┴──┐     └──┐
           35    45       65

    50  (raíz)
    ├── 30 (I)
    │   ├── 20 (I)
    │   └── 40 (D)
    │       ├── 35 (I)
    │       └── 45 (D)
    └── 70 (D)
        ├── 60 (I)
        │   ├── ∅ (I)
        │   └── 65 (D)
        └── 80 (D)

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 2
Valor a buscar: 45
  ✔ 45 encontrado en el nivel 3. Ruta: 50 → 30 → 40 → 45. Comparaciones: 4.

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 2
Valor a buscar: 55
  ✘ 55 no existe. Ruta: 50 → 70 → 60 → null. Comparaciones: 3.

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 1
Valores enteros: 25 40 90 x
  ✔ Insertar(25) → nivel 3, hijo derecho de 20, 3 comparación(es)
  ✘ Insertar(40) → duplicado (ya existe en el nivel 2); no se modifica el árbol.
  ✔ Insertar(90) → nivel 3, hijo derecho de 80, 3 comparación(es)
  ✘ 'x' no es un entero; se omite.
                       50
           ┌───────────┴────────┐
           30                   70
     ┌─────┴─────┐        ┌─────┴──┐
     20          40       60       80
     └──┐     ┌──┴──┐     └──┐     └──┐
        25    35    45       65       90

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 12 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 3
Valor a eliminar: 40
Si tiene dos hijos usar (1 = sucesor inorden, 2 = predecesor inorden): 1
  ✔ Eliminado 40: Caso 3 · dos hijos → se reemplazó por su sucesor inorden 45. Integridad: OK
                    50
           ┌────────┴────────┐
           30                70
     ┌─────┴─────┐     ┌─────┴──┐
     20          45    60       80
     └──┐     ┌──┘     └──┐     └──┐
        25    35          65       90

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 11 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 3
Valor a eliminar: 20
Si tiene dos hijos usar (1 = sucesor inorden, 2 = predecesor inorden): 1
  ✔ Eliminado 20: Caso 2 · un solo hijo (derecho) → su único hijo 25 ocupó su lugar. Integridad: OK
                 50
        ┌────────┴────────┐
        30                70
     ┌──┴─────┐     ┌─────┴──┐
     25       45    60       80
           ┌──┘     └──┐     └──┐
           35          65       90

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
Opción: 3
Valor a eliminar: 50
Si tiene dos hijos usar (1 = sucesor inorden, 2 = predecesor inorden): 2
  ✔ Eliminado 50: Caso 3 · dos hijos → se reemplazó por su predecesor inorden 45. Integridad: OK
              45
        ┌─────┴────────┐
        30             70
     ┌──┴──┐     ┌─────┴──┐
     25    35    60       80
                 └──┐     └──┐
                    65       90

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
Opción: 4
  Preorden  (R-I-D): 45 30 25 35 70 60 65 80 90
  Inorden   (I-R-D): 25 30 35 45 60 65 70 80 90   ← ascendente
  Postorden (I-D-R): 25 35 30 65 60 90 80 70 45
  Por niveles (BFS): 45 30 70 25 35 60 80 65 90

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
Opción: 6
  Nodos (Count) = 9   Nodos contados = 9   Hojas = 4   Internos = 5
  Altura = 3 (en aristas; niveles = 4)   Mínimo = 25   Máximo = 90
  Altura mínima posible para n = 9: ⌊log2 n⌋ = 3   ·   máxima (degenerado): n − 1 = 8
  Propiedad ABB verificada: OK

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
Opción: 5
              45
        ┌─────┴────────┐
        30             70
     ┌──┴──┐     ┌─────┴──┐
     25    35    60       80
                 └──┐     └──┐
                    65       90

    45  (raíz)
    ├── 30 (I)
    │   ├── 25 (I)
    │   └── 35 (D)
    └── 70 (D)
        ├── 60 (I)
        │   ├── ∅ (I)
        │   └── 65 (D)
        └── 80 (D)
            ├── ∅ (I)
            └── 90 (D)

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
Opción: 0
Fin del programa.
```

---

## 9. Conclusiones

1. El ABB se implementó completamente con **nodos dinámicos y referencias**, sin colecciones ordenadas de .NET. Su invariante de orden se verifica de forma independiente (límites heredados + conteo) después de cada operación.
2. La **eliminación** es la operación más delicada. Los 3 casos, sus variantes (hijo izquierdo o derecho, sucesor adyacente o no, raíz) y las dos estrategias (sucesor y predecesor) quedaron cubiertos por pruebas explícitas.
3. El recorrido **inorden** devuelve los datos ordenados: se comprobó contra `Array.Sort` y contra una referencia de 934 claves aleatorias.
4. El costo de las operaciones depende de la **altura**, no de *n*: el mismo conjunto de 1 000 claves exige 1 000 o 10 comparaciones según el orden de inserción. Esto motiva los árboles balanceados (AVL, Rojo-Negro).
5. La prueba de estrés con un **oráculo** (`HashSet<int>`) y 20 000 operaciones aleatorias da una alta confianza en la corrección general, más allá de los casos diseñados a mano.

**Resultado: 24/24 pruebas aprobadas; compilación con 0 advertencias y 0 errores (`TreatWarningsAsErrors`).**
