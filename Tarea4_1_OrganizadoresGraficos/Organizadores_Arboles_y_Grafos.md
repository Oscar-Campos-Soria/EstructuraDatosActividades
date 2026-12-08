<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 4: <b>Estructuras No Lineales</b></p>
<h1>Tarea 4.1 — Organizadores gráficos de Árboles y Grafos</h1>
<p class="sub">Cuadro sinóptico de árboles · Mapa conceptual de grafos<br>Diagramas vectoriales generados con Graphviz (SVG)</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · Graphviz · pandoc · WeasyPrint</td></tr>
<tr><td>Fecha</td><td>7 de diciembre de 2026</td></tr>
</table>
</div>

# Organizadores gráficos de Árboles y Grafos

## Índice

1. [Introducción: de lo lineal a lo no lineal](#1-introducción-de-lo-lineal-a-lo-no-lineal)
2. [Organizador 1 · Cuadro sinóptico de árboles](#2-organizador-1--cuadro-sinóptico-de-árboles)
3. [Organizador 2 · Mapa conceptual de grafos](#3-organizador-2--mapa-conceptual-de-grafos)
4. [Relación entre árboles y grafos](#4-relación-entre-árboles-y-grafos)
5. [Conclusiones](#5-conclusiones)
6. [Referencias](#6-referencias)

Anexo: [Organizadores a página completa](#anexo-organizadores-a-página-completa)

---

## 1. Introducción: de lo lineal a lo no lineal

En la Unidad 3 cada elemento de una pila, cola o lista tenía **a lo más un sucesor**. Las **estructuras no lineales** eliminan esa restricción: un elemento puede relacionarse con **varios**. Hay dos familias:

| | Árbol | Grafo |
|---|---|---|
| Relación que modela | **Jerárquica** (uno a muchos) | **En red** (muchos a muchos) |
| Antecesores de un nodo | Exactamente uno (salvo la raíz, que no tiene) | Cualquier número |
| Ciclos | Nunca | Pueden existir |
| Caminos entre dos nodos | Exactamente uno | Cero, uno o muchos |
| Número de aristas | n − 1 | De 0 a V(V − 1)/2 (no dirigido) |
| Ejemplos | Directorios, índices, expresiones | Carreteras, redes de datos, redes sociales |

Un árbol es, formalmente, un **grafo conexo y acíclico**. Por eso ambos organizadores comparten vocabulario (nodo o vértice, arista, camino, grado). Los dos organizadores de este documento se construyeron como **diagramas vectoriales** (SVG generado con Graphviz a partir de código DOT versionado en `diagramas/`). Esto garantiza nitidez a cualquier nivel de zoom, tanto en el PDF como en GitHub.

---

## 2. Organizador 1 · Cuadro sinóptico de árboles

### 2.1 Cómo leerlo

El cuadro sinóptico se lee **de izquierda a derecha**. La llave principal parte del concepto **ÁRBOL**, se abre en la **clasificación** (seis familias) y cada familia se subdivide en sus variantes. Los recuadros punteados indican **aplicaciones reales**. El código de color se mantiene en todo el documento:

- **Azul:** árboles generales y binarios (forma).
- **Verde:** árboles de búsqueda y balanceados (orden).
- **Naranja:** árboles multicamino (memoria secundaria).
- **Morado:** heaps (prioridad).

<div class="figura">
<img src="diagramas/org1_arboles_clasificacion.svg" alt="Cuadro sinóptico: clasificación de árboles y aplicaciones" width="100%">
<p class="pie">Figura 1. Cuadro sinóptico de la clasificación de árboles y sus aplicaciones (versión a página completa en el anexo).</p>
</div>

### 2.2 Clasificación explicada

**Árbol general (n-ario).** Cada nodo puede tener cualquier cantidad de hijos. Es la forma natural de representar jerarquías del mundo real:

- el árbol de directorios de Linux (`/` → `home` → `campos` → …);
- el DOM de una página web;
- el **árbol de sintaxis abstracta (AST)** que construye el compilador de C# (Roslyn) al analizar un programa.

Suele implementarse como "hijo izquierdo – hermano derecho" para reutilizar nodos binarios.

**Árbol binario.** Cada nodo tiene a lo más dos hijos, distinguidos como izquierdo y derecho. Cuatro formas importan por sus propiedades:

| Forma | Condición | Consecuencia |
|---|---|---|
| **Lleno** (estricto) | Todo nodo tiene 0 o 2 hijos | hojas = internos + 1 (árboles de expresión, Huffman) |
| **Completo** | Todos los niveles llenos salvo el último, que se llena de izquierda a derecha | Se guarda en un arreglo **sin punteros**: es la forma del heap |
| **Perfecto** | Lleno y con todas las hojas al mismo nivel | n = 2^(h+1) − 1: la altura mínima posible |
| **Degenerado** | Cada nodo tiene un solo hijo | Equivale a una lista enlazada: h = n − 1 |

**Árbol Binario de Búsqueda (ABB).** Añade un **invariante de orden**: en todo subárbol, los datos de la izquierda son menores que la raíz y los de la derecha, mayores. Así, buscar, insertar y eliminar cuestan O(h). Esto equivale a O(log n) si el árbol está balanceado, pero O(n) si degenera (por ejemplo, al insertar datos ya ordenados). Además, el recorrido **inorden** devuelve los datos ordenados. Se implementa completo en la **Tarea 4.2**.

**Árboles balanceados.** Corrigen la degeneración del ABB con **rotaciones** después de cada inserción o eliminación, y garantizan h = O(log n):

- **AVL:** exige que el **factor de equilibrio** de cada nodo esté en {−1, 0, 1}. Está más estrictamente balanceado (h ≤ 1.44 log₂ n), así que favorece las búsquedas.
- **Rojo-Negro:** usa reglas de color. Es menos estricto (h ≤ 2 log₂(n+1)), pero hace menos rotaciones por actualización, lo que lo vuelve preferido en bibliotecas estándar: `std::map` de C++, `TreeMap` de Java y `SortedDictionary<TKey,TValue>` de .NET. El planificador CFS de Linux también lo usa.

**Árboles multicamino (B, B+, B\*).** Cuando los datos viven en **disco**, lo caro es cada acceso a un bloque, no cada comparación. Un nodo de árbol B guarda **cientos de claves** en un bloque, así que la altura es mínima (con orden 500, tres niveles bastan para unos 125 millones de claves).

- **B+:** guarda los datos solo en las hojas y las enlaza entre sí, lo que hace eficientes las consultas por rango (`WHERE fecha BETWEEN …`). Es la estructura de los índices de MySQL/InnoDB, PostgreSQL y SQL Server.
- **B\*:** retrasa las divisiones redistribuyendo claves con los hermanos, lo que mantiene los nodos al menos 2/3 llenos.

**Heap (montículo).** Es un árbol binario **completo** con orden **vertical** (padre ≥ hijos en un max-heap), no horizontal como el ABB. No sirve para buscar un valor arbitrario. En cambio, ofrece el máximo (o mínimo) en O(1) y lo extrae en O(log n). Es la implementación estándar de las **colas de prioridad**, como `PriorityQueue<TElement,TPriority>` de .NET, y es la base de Heapsort y de las versiones eficientes de Dijkstra y Prim.

### 2.3 Terminología técnica

La Figura 2 ilustra cada término sobre un mismo árbol general. Al lado se muestra un árbol binario con sus **factores de equilibrio**.

<div class="figura">
<img src="diagramas/org1_arboles_terminologia.svg" alt="Terminología de árboles sobre un ejemplo" width="100%">
<p class="pie">Figura 2. Terminología: raíz (azul oscuro), nodos internos (azul claro), hojas (verde), subárbol (recuadro naranja) y factor de equilibrio.</p>
</div>

Precisiones importantes:

- **Nivel y profundidad** se miden desde la **raíz hacia abajo**: profundidad(A) = 0. **Altura** se mide desde el **nodo hacia la hoja más lejana**: altura(K) = 0. La altura del árbol es la altura de su raíz; en el ejemplo, 3. Algunos textos cuentan **nodos** en lugar de aristas, lo que suma 1 a la altura. En este trabajo, como en la Tarea 4.2, se cuentan **aristas**, y un árbol vacío tiene altura −1.
- **Grado** es el número de hijos de un nodo. El grado del árbol es el máximo grado de sus nodos. Un árbol binario es un árbol de grado ≤ 2.
- **Factor de equilibrio:** FE(x) = h(subárbol derecho) − h(subárbol izquierdo). En el ejemplo, FE(50) = h(70) − h(30) = 0 − 1 = −1. Como todos los FE están en {−1, 0, 1}, el árbol cumple la condición AVL. Si alguno llegara a ±2, haría falta una rotación.

---

## 3. Organizador 2 · Mapa conceptual de grafos

El mapa conceptual se divide en tres láminas enlazadas: **tipos** (qué es un grafo y cómo se clasifica), **representación** (cómo se guarda en memoria) y **algoritmos** (qué problemas resuelve). Las flechas llevan **frases de enlace** ("se clasifica por", "según", "se aplica en"), así que cada rama se lee como una proposición. Por ejemplo: *"Un DAG es un caso especial de grafo dirigido y admite orden topológico"*.

### 3.1 Tipos de grafos

<div class="figura">
<img src="diagramas/org2_grafos_tipos.svg" alt="Mapa conceptual: tipos de grafos" width="100%">
<p class="pie">Figura 3. Mapa conceptual de los tipos de grafos según cinco criterios independientes.</p>
</div>

Los cinco criterios son **independientes**: un mismo grafo se describe con una etiqueta de cada uno. Por ejemplo, la red carretera de la Tarea 4.3 es **no dirigida, ponderada, cíclica, conexa y dispersa** (densidad 0.356). El historial de *commits* de Git es un **DAG** no ponderado. Los criterios de **densidad** y **orientación** determinan directamente la representación más conveniente (sección 3.2) y los algoritmos aplicables (sección 3.3).

### 3.2 Representación computacional

<div class="figura">
<img src="diagramas/org2_grafos_representacion.svg" alt="Matriz de adyacencia, lista de adyacencia y matriz de incidencia" width="100%">
<p class="pie">Figura 4. Un mismo grafo de 4 vértices y 5 aristas en sus tres representaciones, con la comparación de complejidades.</p>
</div>

La elección es un compromiso **espacio–tiempo**:

- **Matriz de adyacencia:** reserva V² celdas aunque casi todas estén vacías, pero responde "¿están conectados u y v?" en **O(1)**. Para una red vial de un millón de intersecciones necesitaría 10¹² celdas (terabytes), así que es inviable. Para 10 ciudades es trivial y además facilita Floyd–Warshall.
- **Lista de adyacencia:** guarda solo las aristas que existen. Ocupa **O(V + E)** y permite recorrer los vecinos de un vértice en O(grado). Por eso es la representación por defecto en grafos dispersos y en BFS, DFS y Dijkstra. La Tarea 4.3 la usa como estructura primaria y genera la matriz equivalente bajo demanda.
- **Matriz de incidencia:** relaciona vértices con aristas (V × E). Es menos eficiente para consultas de adyacencia, pero natural cuando las **aristas** son entidades propias, como en flujo en redes, circuitos eléctricos (leyes de Kirchhoff) e hipergrafos.

### 3.3 Algoritmos y casos de uso

<div class="figura">
<img src="diagramas/org2_grafos_algoritmos.svg" alt="Algoritmos sobre grafos y casos de uso" width="100%">
<p class="pie">Figura 5. Familias de algoritmos (recorridos, caminos mínimos y árbol de expansión mínima) con sus aplicaciones reales.</p>
</div>

| Algoritmo | Problema | Estructura auxiliar | Complejidad | Restricción |
|---|---|---|---|---|
| BFS | Recorrido por niveles; camino mínimo **sin pesos** | Cola | O(V + E) | — |
| DFS | Recorrido en profundidad; ciclos, orden topológico, componentes | Pila / recursión | O(V + E) | — |
| Dijkstra | Caminos mínimos desde **una fuente** | Arreglo o heap | O(V²) o O((V + E) log V) | Pesos **≥ 0** |
| Floyd–Warshall | Caminos mínimos entre **todos los pares** | Matriz V × V | O(V³) | Sin ciclos negativos |
| Kruskal | Árbol de expansión mínima | Aristas ordenadas + Union-Find | O(E log E) | No dirigido |
| Prim | Árbol de expansión mínima | Heap | O(E log V) | No dirigido, conexo |

Relación con la vida real:

- Cuando un navegador GPS calcula una ruta, ejecuta una variante de **Dijkstra** (A\*, con heurística).
- Los routers de Internet con OSPF calculan su tabla de reenvío con **Dijkstra** sobre la topología de enlaces.
- Las compañías eléctricas y de telecomunicaciones planean el tendido de cable con **árboles de expansión mínima**.
- `dotnet restore` resuelve el orden de las dependencias NuGet con un **orden topológico** (DFS sobre un DAG).

---

## 4. Relación entre árboles y grafos

```text
                         GRAFO  G = (V, E)
                               │
              ┌────────────────┴───────────────────┐
              │ restricción: conexo y SIN ciclos   │
              ▼                                    │
        ÁRBOL LIBRE  ── se elige una raíz ──▶ ÁRBOL CON RAÍZ
        (n − 1 aristas)                            │
              ▲                       ┌────────────┼──────────────┐
              │                       ▼            ▼              ▼
   árbol de expansión de un      Árbol general  Árbol binario  Multicamino (B, B+, B*)
   grafo conexo (BFS, DFS,                          │
   Kruskal, Prim, Dijkstra)              ┌──────────┼───────────┐
                                         ▼          ▼           ▼
                                        ABB  ─▶ AVL / Rojo-Negro   Heap
```

Varios algoritmos de grafos **producen árboles**:

- BFS y DFS generan un **árbol de recorrido**.
- Kruskal y Prim generan el **árbol de expansión mínima**.
- Dijkstra genera el **árbol de caminos mínimos**: los predecesores `pred[v]` forman un árbol con raíz en el origen (ver la Tarea 4.3).

A su vez, varias estructuras de árbol (el heap, el árbol B) son las que hacen **eficientes** esos algoritmos. Las dos familias se complementan.

---

## 5. Conclusiones

1. Los árboles modelan **jerarquías**: un solo camino entre nodos, n − 1 aristas y operaciones cuyo costo depende de la **altura**. Toda la evolución ABB → AVL/Rojo-Negro → B/B+ busca **mantener la altura pequeña**: logarítmica en memoria y casi constante en disco.
2. La **terminología** (nivel, profundidad, altura, grado, factor de equilibrio) no es solo vocabulario: es la base de los análisis de complejidad. "Buscar en un ABB cuesta O(h)" solo tiene sentido si la altura está bien definida.
3. Los grafos modelan **redes**. Antes de elegir representación o algoritmo hay que **clasificarlos** (dirigido, ponderado, acíclico, conexo, denso o disperso): un grafo disperso pide lista de adyacencia; pesos no negativos permiten Dijkstra; un DAG admite orden topológico.
4. La **representación** determina la complejidad real: el mismo BFS cuesta O(V + E) con lista y O(V²) con matriz.
5. Generar los organizadores como **código DOT → SVG** los hace reproducibles, versionables con Git y nítidos a cualquier escala.

---

## 6. Referencias

- Cormen, T. H., Leiserson, C. E., Rivest, R. L. y Stein, C. *Introduction to Algorithms*, 4.ª ed., MIT Press, 2022. Caps. 12–13 (ABB y Rojo-Negro), 18 (Árboles B), 6 (Heaps), 20–23 (grafos, BFS/DFS, MST, caminos mínimos).
- Weiss, M. A. *Data Structures and Algorithm Analysis in C++*, 4.ª ed., Pearson, 2014. Cap. 4 (AVL) y cap. 9 (grafos).
- Adelson-Velsky, G. y Landis, E. "An algorithm for the organization of information", *Soviet Mathematics Doklady*, 3, 1962.
- Bayer, R. y McCreight, E. "Organization and Maintenance of Large Ordered Indexes", *Acta Informatica*, 1(3), 1972.
- Dijkstra, E. W. "A note on two problems in connexion with graphs", *Numerische Mathematik*, 1, 1959.
- Microsoft Learn. Documentación de `PriorityQueue<TElement,TPriority>` y `SortedDictionary<TKey,TValue>`. <https://learn.microsoft.com/dotnet/api/>
- Graphviz. *The DOT Language*. <https://graphviz.org/doc/info/lang.html>

---

## Anexo: organizadores a página completa

Las páginas siguientes reproducen cada lámina en **formato doble carta (11 × 17 in)**, adecuado para imprimir o proyectar. Como son vectoriales, admiten ampliación sin pérdida de calidad.

<div class="hoja-v">
<h3>Organizador 1 · Cuadro sinóptico de árboles (clasificación y aplicaciones)</h3>
<img src="diagramas/org1_arboles_clasificacion.svg" alt="Organizador 1 a página completa">
</div>

<div class="hoja-h">
<h3>Organizador 1 (cont.) · Terminología técnica</h3>
<img src="diagramas/org1_arboles_terminologia.svg" alt="Terminología a página completa">
</div>

<div class="hoja-h">
<h3>Organizador 2 · Mapa conceptual de grafos: tipos</h3>
<img src="diagramas/org2_grafos_tipos.svg" alt="Tipos de grafos a página completa">
</div>

<div class="hoja-h">
<h3>Organizador 2 (cont.) · Representación computacional</h3>
<img src="diagramas/org2_grafos_representacion.svg" alt="Representaciones a página completa">
</div>

<div class="hoja-h">
<h3>Organizador 2 (cont.) · Algoritmos y casos de uso</h3>
<img src="diagramas/org2_grafos_algoritmos.svg" alt="Algoritmos a página completa">
</div>
