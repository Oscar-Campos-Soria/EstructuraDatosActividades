<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 5: <b>Métodos de Ordenamiento</b></p>
<h1>Tarea 5.1 — Cuadro comparativo de métodos de ordenamiento internos y externos</h1>
<p class="sub">Burbuja · Quicksort · ShellSort · Radix Sort<br>Intercalación · Mezcla Directa · Mezcla Natural</p>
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

# Cuadro comparativo de métodos de ordenamiento

## Índice

1. [Conceptos base](#1-conceptos-base)
2. [Cuadro comparativo general](#2-cuadro-comparativo-general)
3. [Métodos de ordenamiento interno](#3-métodos-de-ordenamiento-interno)
4. [Métodos de ordenamiento externo](#4-métodos-de-ordenamiento-externo)
5. [Discusión crítica: ¿cuándo usar cada método?](#5-discusión-crítica-cuándo-usar-cada-método)
6. [Conclusiones](#6-conclusiones)
7. [Referencias](#7-referencias)

---

## 1. Conceptos base

**Ordenar** es reorganizar n registros para que sus claves queden en orden (aquí, ascendente: a₀ ≤ a₁ ≤ … ≤ aₙ₋₁). Antes de comparar los métodos conviene fijar los criterios con que se evalúan.

| Criterio | Significado | Por qué importa |
|---|---|---|
| **Interno / externo** | Interno: todos los datos caben en RAM (arreglo con acceso aleatorio O(1)). Externo: los datos están en almacenamiento secundario y se procesan por bloques | En un ordenamiento externo el costo dominante deja de ser comparar y pasa a ser **leer y escribir bloques de disco**, de 10³ a 10⁵ veces más lento que la RAM |
| **Complejidad temporal** | Ω (cota inferior / mejor caso), Θ (caso promedio o ajustado), O (cota superior / peor caso), en función de n | Predice cómo escala el tiempo |
| **Complejidad espacial** | Memoria **auxiliar** además de la entrada. *In situ* (*in-place*) significa O(1) u O(log n) | Decide si el método es viable con RAM limitada |
| **Estabilidad** | Un método es estable si conserva el orden relativo de los registros con **claves iguales** | Necesaria para ordenar por varias claves en pasadas sucesivas (por apellido y luego por ciudad) y para Radix LSD |
| **Adaptatividad** | El método trabaja menos si la entrada ya está parcialmente ordenada | Los datos reales suelen estar casi ordenados (bitácoras, series de tiempo) |
| **Acceso requerido** | **Aleatorio** (saltar a cualquier posición) o **secuencial** (leer en orden, como una cinta) | Los métodos externos deben ser secuenciales: el acceso aleatorio a disco es prohibitivo |

**Cota inferior de los métodos comparativos.** Un algoritmo que solo compara claves puede verse como un árbol de decisión binario con al menos n! hojas, una por cada permutación posible. Su altura, que es el número de comparaciones en el peor caso, es al menos log₂(n!) ≈ n·log₂ n − 1.44·n. Por lo tanto **ningún ordenamiento por comparaciones puede ser mejor que Ω(n log n)** en el peor caso. Radix Sort no compara claves, así que esta cota no le aplica y puede alcanzar tiempo lineal en n.

---

<div class="carta-h">

## 2. Cuadro comparativo general

| # | Método | Tipo | Paradigma / estrategia | Mejor Ω | Promedio Θ | Peor O | Memoria auxiliar | Estable | Acceso |
|:--:|---|---|---|:--:|:--:|:--:|---|---|---|
| 1 | **Burbuja** (optimizada con bandera) | Interno | Intercambio de adyacentes; cada pasada "hunde" el máximo | **Ω(n)** con datos ordenados (una pasada sin intercambios) | Θ(n²) | O(n²) | **O(1)**, *in situ* | **Sí**: solo intercambia si a[j] > a[j+1], nunca claves iguales | Secuencial (adyacentes) |
| 2 | **Quicksort** | Interno | Divide y vencerás: partición alrededor de un pivote (Lomuto, Hoare, mediana de tres) | Ω(n log n) | Θ(n log n), ≈ 1.39·n·log₂ n comparaciones | **O(n²)** si el pivote es siempre un extremo | O(log n) de pila (recursión sobre la parte menor); O(n) sin esa precaución | **No**: la partición mueve elementos a saltos | **Aleatorio** |
| 3 | **ShellSort** | Interno | Inserción con brechas decrecientes (h-ordenamiento) | Ω(n log n) | Depende de las brechas: Shell Θ(n^1.5), Knuth ≈ Θ(n^1.25), Ciura ≈ n^1.2 (empírico) | Shell O(n²); Knuth O(n^1.5); Pratt O(n log² n) | **O(1)**, *in situ* | **No**: las brechas mueven claves iguales a saltos | Aleatorio (a distancia h) |
| 4 | **Radix Sort** (LSD / MSD) | Interno | Distribución **no comparativa** por dígitos en b cubetas (counting sort estable por dígito) | Ω(d·(n + b)) | Θ(d·(n + b)) | O(d·(n + b)); lineal en n si d y b son constantes | O(n + b) (arreglo de salida + contadores) | **Sí** (LSD): cada pasada es estable, condición necesaria para la corrección | Secuencial por pasada + escritura dispersa en cubetas |
| 5 | **Intercalación** (merge de 2 o k archivos) | Externo | Mezcla de secuencias **ya ordenadas** | Ω(n) (comparaciones: min(n₁, n₂)) | Θ(n); k-vías con montículo: Θ(n log k) | O(n), ≤ n − 1 comparaciones con 2 archivos | O(k) registros + k búferes en RAM | **Sí**, si en un empate se toma del archivo anterior | **Secuencial** puro |
| 6 | **Mezcla Directa** (*straight merge*) | Externo | Partición en bloques de longitud 1, 2, 4, …, 2ᵏ en F₁ y F₂, y fusión de vuelta en F | Θ(n log n): **no aprovecha** el orden previo | Θ(n log n) | O(n log n); ⌈log₂ n⌉ pasadas | O(1) en RAM + búferes; n registros extra en disco (F₁ + F₂) | **Sí**: el bloque i de F₁ precede al bloque i de F₂ | **Secuencial** (3 archivos) |
| 7 | **Mezcla Natural** (*natural merge*) | Externo | Como la directa, pero distribuye y fusiona las **rachas (runs)** naturales | **Ω(n)**: una sola racha, solo una lectura | Θ(n log r), con r ≈ n/2 rachas en datos aleatorios | O(n log n) (orden inverso: r = n) | O(1) en RAM + búferes; n extra en disco | **No en general**: dos rachas que se "sueldan" en un mismo archivo pueden adelantar claves iguales | **Secuencial** (3 archivos) |

**Notas.** d = número de dígitos de la clave (por ejemplo, 4 bytes para un `int` de 32 bits en base b = 256). r = número de rachas no decrecientes de la entrada. k = número de archivos que se intercalan. En los métodos externos el costo relevante es el número de **pasadas** sobre el archivo: cada pasada de mezcla lee y escribe los n registros dos veces (distribución + fusión).

</div>

### 2.1 Comparación de comportamiento práctico

| Método | Comparaciones (aprox.) | Movimientos (aprox.) | Adaptativo | *In situ* | Ventaja clave | Debilidad clave |
|---|---|---|:--:|:--:|---|---|
| Burbuja | ≈ n²/2 | ≈ n²/4 intercambios en promedio (≈ 3n²/4 asignaciones) | Sí (bandera) | Sí | Simplicidad; detecta en O(n) que ya está ordenado | Cuadrático: inviable para n ≥ 10⁴ |
| Quicksort | ≈ 1.39·n·log₂ n (≈ 1.19 con mediana de tres) | ≈ 0.23·n·log₂ n intercambios (Hoare) | No | Sí | El más rápido en la práctica entre los comparativos (localidad de caché, pocos movimientos) | Peor caso O(n²); no estable |
| ShellSort | ≈ n^1.2 (Ciura) | similar a las comparaciones | Parcial | Sí | Código muy corto, sin recursión, buen rendimiento hasta ~10⁶ | Sin análisis exacto para las mejores secuencias; no estable |
| Radix LSD | **0** | d·n escrituras | No | No | Lineal para claves de longitud fija; muy rápido con enteros | Requiere claves "digitables"; O(n) de memoria extra |
| Intercalación | ≤ n₁ + n₂ − 1 | n escrituras | — | — | Un solo recorrido secuencial; base de todo ordenamiento externo | Requiere entradas ya ordenadas |
| Mezcla Directa | ≤ n·⌈log₂ n⌉ | 2n·⌈log₂ n⌉ escrituras | **No** | No | Comportamiento totalmente predecible | Hace todas las pasadas aunque los datos ya estén ordenados |
| Mezcla Natural | ≤ n·⌈log₂ r⌉ + detección de rachas | 2n·⌈log₂ r⌉ escrituras | **Sí** | No | Muy rápido con datos casi ordenados | Contabilidad de rachas; no estable en general |

---

## 3. Métodos de ordenamiento interno

### 3.1 Burbuja (*Bubble Sort*) y su variante optimizada

Recorre el arreglo comparando pares **adyacentes** e intercambia los que están en desorden. Al final de cada pasada, el mayor elemento no colocado "burbujea" hasta su posición definitiva.

```text
BurbujaOptimizada(a[0..n−1]):
    límite ← n − 1
    mientras límite > 0:
        últimoIntercambio ← 0                         // funciona como bandera de corte
        para j ← 0 hasta límite − 1:
            si a[j] > a[j+1]:  intercambiar(a[j], a[j+1]);  últimoIntercambio ← j
        límite ← últimoIntercambio                    // si no hubo intercambios ⇒ 0 ⇒ termina
```

Optimizaciones:

1. **Bandera de corte.** Si una pasada no intercambia nada, el arreglo ya está ordenado. Esto lleva el mejor caso de Θ(n²) a **Ω(n)**.
2. **Frontera del último intercambio.** Todo lo que está después de la posición del último intercambio ya es definitivo, así que la siguiente pasada se detiene ahí.

La variante **sacudida** (*cocktail shaker*) alterna el sentido de las pasadas y corrige rápido las "tortugas": elementos pequeños cerca del final, que la burbuja normal mueve una sola posición por pasada.

<div class="figura">
<img src="diagramas/burbuja_pasadas.svg" alt="Pasadas de burbuja" width="85%">
<p class="pie">Figura 1. Burbuja optimizada sobre [5 1 4 2 8 3]. En verde, las posiciones definitivas. La cuarta pasada no intercambia nada y la bandera detiene el algoritmo.</p>
</div>

### 3.2 Quicksort y la selección de pivote

Quicksort (Hoare, 1962) elige un **pivote**, **particiona** el arreglo en "≤ pivote" y "≥ pivote" y se aplica recursivamente a cada parte. Todo el trabajo está en la partición, que es Θ(n) por nivel. Si las particiones son equilibradas hay log₂ n niveles, de ahí Θ(n log n).

**Esquemas de partición:**

| Esquema | Funcionamiento | Intercambios | Duplicados | Observación |
|---|---|---|---|---|
| **Lomuto** | Un índice i delimita la zona "< pivote" mientras j recorre; el pivote (a[hi]) se coloca al final | ≈ n/2 por partición | Malo: con todas las claves iguales degenera a O(n²) | Más fácil de programar y de demostrar |
| **Hoare** | Dos índices avanzan desde los extremos y se intercambian cuando ambos encuentran un elemento "del lado equivocado" | ≈ n/6 por partición (≈ 3 veces menos que Lomuto) | Bueno: los iguales se reparten entre ambos lados | La versión clásica y la que usa este proyecto |
| **3 vías (Dijkstra)** | Divide en < , = , > pivote | — | Óptimo: los iguales no se vuelven a procesar | Recomendable con muchas claves repetidas |

**Selección del pivote y prevención del peor caso:**

- **Primer o último elemento.** Con datos ya ordenados o inversos, el pivote es siempre el mínimo o el máximo. Las particiones quedan de tamaño n − 1 y 0, el tiempo es Θ(n²) y la recursión alcanza profundidad n. Con n = 100 000 esto produce `StackOverflowException`.
- **Mediana de tres** (a[lo], a[medio], a[hi]). En datos ordenados o inversos el pivote es exactamente la mediana. Además reduce las comparaciones promedio de 1.39·n·log₂ n a ≈ 1.19·n·log₂ n. Existen entradas adversarias ("*median-of-3 killer*") que aún provocan O(n²).
- **Pivote aleatorio.** Hace que el peor caso sea improbable para cualquier entrada: la esperanza es Θ(n log n).
- **Introsort** (Musser, 1997). Quicksort que cambia a Heapsort si la recursión supera 2·⌊log₂ n⌋ niveles. Garantiza **O(n log n) en el peor caso**. Es lo que usan `std::sort` de C++ y `Array.Sort` de .NET.
- **Recursión sobre la parte menor** (o pila explícita con la mayor apilada). Acota la profundidad a ⌈log₂ n⌉ **incluso en el peor caso**.
- **Corte a inserción** para subarreglos pequeños (≈ 16 elementos). Reduce la sobrecarga de llamadas.

<div class="figura">
<img src="diagramas/quicksort_particion.svg" alt="Partición de Quicksort" width="100%">
<p class="pie">Figura 2. Árbol de llamadas de Quicksort con mediana de tres y partición de Hoare. En cada nodo, la parte azul es ≤ pivote y la naranja ≥ pivote. Los estados se calcularon ejecutando el algoritmo.</p>
</div>

### 3.3 ShellSort y las secuencias de brechas

ShellSort (Shell, 1959) generaliza la inserción. Para una brecha h, ordena por inserción cada subsecuencia de elementos separados h posiciones (h-ordenamiento). Las brechas grandes mueven rápido los elementos que están lejos de su lugar. La última brecha, h = 1, es una inserción normal sobre un arreglo **casi ordenado**, donde la inserción es casi lineal.

Un arreglo que se h-ordena después de estar k-ordenado **sigue k-ordenado**. Por eso cada pasada aprovecha el trabajo de las anteriores.

| Secuencia | Brechas | Peor caso | Comentario |
|---|---|---|---|
| Shell (1959) | ⌊n/2⌋, ⌊n/4⌋, …, 1 | **Θ(n²)** | Las brechas pares no mezclan posiciones pares con impares hasta h = 1 |
| Hibbard (1963) | 2ᵏ − 1: 1, 3, 7, 15, … | O(n^1.5) | Primera secuencia con cota subcuadrática |
| **Knuth** (1973) | (3ᵏ − 1)/2: 1, 4, 13, 40, 121, … (h ← 3h + 1, hasta n/3) | O(n^1.5) | Fácil de generar; buen rendimiento |
| Pratt (1971) | 2ⁱ·3ʲ | **O(n log² n)** | La mejor cota teórica, pero tiene demasiadas brechas para ser rápida en la práctica |
| **Ciura** (2001) | 1, 4, 10, 23, 57, 132, 301, 701, 1750, … (después × 2.25) | desconocido | Obtenida experimentalmente; la más rápida conocida en promedio |

<div class="figura">
<img src="diagramas/shellsort_brechas.svg" alt="Brechas de ShellSort" width="88%">
<p class="pie">Figura 3. ShellSort con brechas 4 y 1. Cada color es una subsecuencia i mod 4. Tras h = 4 el arreglo queda casi ordenado y la pasada final hace pocos desplazamientos.</p>
</div>

### 3.4 Radix Sort (LSD y MSD)

Radix Sort **no compara claves**: las descompone en d **dígitos** de base b y las **distribuye** en b cubetas.

- **LSD** (*least significant digit*). Procesa del dígito menos significativo al más significativo. Cada pasada es un *counting sort* **estable**: histograma, prefijos y distribución. La estabilidad es indispensable, porque garantiza que el orden logrado por los dígitos inferiores se conserva cuando dos claves empatan en el dígito actual. Es sencillo, iterativo e ideal para claves de longitud fija (enteros, fechas).
- **MSD** (*most significant digit*). Procesa primero el dígito más significativo y se aplica recursivamente a cada cubeta. Puede terminar antes, sin mirar todos los dígitos, y sirve para cadenas de longitud variable (orden lexicográfico). A cambio necesita recursión y maneja mal las cubetas pequeñas, que suelen resolverse con inserción.

Costo: **Θ(d·(n + b))**. Con enteros de w bits y base b = 2ʳ, d = ⌈w/r⌉. Para un `int` de 32 bits en base 256 se hacen 4 pasadas de n operaciones cada una: **lineal en n**, sin la cota Ω(n log n) de los comparativos.

**Enteros negativos.** En complemento a dos, los negativos tienen el bit más alto encendido y quedarían después de los positivos. Hay dos soluciones:

- usar como clave `x XOR 2³¹` (sumar un desplazamiento de 2³¹, lo que equivale a invertir el bit de signo);
- separar negativos y positivos y procesarlos por separado.

<div class="figura">
<img src="diagramas/radix_cubetas.svg" alt="Cubetas de Radix" width="78%">
<p class="pie">Figura 4. Radix LSD en base 10: distribución estable por unidades, decenas y centenas. Tras la tercera recolección el arreglo está ordenado.</p>
</div>

---

## 4. Métodos de ordenamiento externo

Cuando el archivo es mayor que la memoria disponible (por ejemplo, 50 GB de registros con 8 GB de RAM), no se puede cargar en un arreglo. Los métodos externos:

1. leen y escriben **secuencialmente**, por bloques, con búferes pequeños;
2. usan **archivos auxiliares** (F₁, F₂, F₃, …);
3. se miden en **número de pasadas**: cada pasada transfiere el archivo completo, y el costo de E/S domina por completo al de las comparaciones.

Todos se basan en la **intercalación (mezcla)**, que solo requiere acceso secuencial.

### 4.1 Intercalación (*merge* de archivos y *multi-way merge*)

Dados dos archivos **ya ordenados**, F₁ y F₂, se produce F₃ ordenado:

```text
Intercalar(F1, F2 → F3):
    x ← leer(F1);  y ← leer(F2)
    mientras ninguno haya terminado:
        si x ≤ y:  escribir(F3, x);  x ← leer(F1)      // empate → F1: estable
        si no:     escribir(F3, y);  y ← leer(F2)
    copiar el resto del archivo que no terminó
```

- En RAM solo viven el elemento actual de cada archivo y sus búferes: **O(1)** registros.
- Hace exactamente una lectura y una escritura por registro, y a lo más n₁ + n₂ − 1 comparaciones.
- **Intercalación de k vías** (*k-way merge*): con k archivos se elige el mínimo de los k elementos actuales. Con selección lineal cuesta k − 1 comparaciones; con un **montículo de mínimos**, O(log k). Al fusionar k corridas a la vez, el número de pasadas baja de ⌈log₂ r⌉ a ⌈log_k r⌉. Esa es la técnica de los sistemas reales: **mezcla balanceada multivía** y **mezcla polifásica**. A menudo se combina con **selección por reemplazo** para generar corridas iniciales de longitud ≈ 2M, donde M es la memoria disponible.

<div class="figura">
<img src="diagramas/intercalacion.svg" alt="Intercalación" width="100%">
<p class="pie">Figura 5. Intercalación de F1 y F2: en RAM solo se comparan los elementos actuales.</p>
</div>

### 4.2 Mezcla Directa (*Straight Merge*)

Ordena un archivo completo F con dos archivos auxiliares F₁ y F₂. Cada pasada trabaja con **bloques de longitud fija k**, con k = 1, 2, 4, 8, …, 2ᵏ:

1. **Partición.** Se lee F y se escriben alternadamente bloques de k registros en F₁ y F₂.
2. **Fusión.** Se intercala el bloque i de F₁ con el bloque i de F₂. Cada par produce un bloque ordenado de 2k registros, que se escribe en F.
3. k ← 2k, y se repite hasta que k ≥ n.

Tras la pasada p, F está formado por bloques ordenados de longitud 2ᵖ. Se necesitan **⌈log₂ n⌉ pasadas siempre**, aunque el archivo ya estuviera ordenado: el método no aprovecha el orden existente. Cada pasada lee 2n y escribe 2n registros, así que la E/S total es Θ(n log n). Con n = 10⁸, son 27 pasadas sobre el archivo completo.

<div class="figura">
<img src="diagramas/mezcla_directa.svg" alt="Mezcla directa" width="80%">
<p class="pie">Figura 6. Mezcla directa con n = 10: bloques de 1, 2, 4 y 8 que se reparten en F1 y F2 y se fusionan de vuelta en F (4 pasadas).</p>
</div>

### 4.3 Mezcla Natural (*Natural Merge*)

En lugar de bloques fijos de 2ᵏ registros usa las **rachas** (*runs*): secuencias máximas no decrecientes que **ya existen** en el archivo. Una racha termina cuando el siguiente registro es menor que el anterior.

1. **Distribución.** Se copian las rachas de F alternadamente a F₁ y F₂, contándolas.
2. Si F tenía **una sola racha**, ya está ordenado y el algoritmo termina.
3. **Fusión.** Se intercala la racha i de F₁ con la racha i de F₂, y el resultado se escribe en F. El número de rachas se reduce aproximadamente a la mitad.

Con r rachas iniciales se necesitan **⌈log₂ r⌉ pasadas**:

- **Datos ordenados:** r = 1, así que basta una lectura: **Ω(n)**.
- **Datos aleatorios:** la longitud esperada de una racha es ≈ 2, así que r ≈ n/2 y se ahorra aproximadamente una pasada respecto a la mezcla directa.
- **Orden inverso:** r = n, igual que la mezcla directa.

Al distribuir, dos rachas que caen en el mismo archivo pueden **"soldarse"** si la segunda comienza con un valor mayor o igual que el último de la primera. Esto reduce el trabajo, pero rompe la estabilidad (ver el cuadro general).

<div class="figura">
<img src="diagramas/mezcla_natural.svg" alt="Mezcla natural" width="78%">
<p class="pie">Figura 7. Mezcla natural con los mismos 10 datos de la Figura 6: 6 rachas naturales y solo 3 pasadas (frente a 4 de la mezcla directa).</p>
</div>

---

## 5. Discusión crítica: ¿cuándo usar cada método?

| Escenario | Método recomendado | Justificación |
|---|---|---|
| n muy pequeño (≲ 50) o ejercicio didáctico | **Burbuja optimizada** / inserción | La constante es mínima y el código trivial; el O(n²) no se nota. Los ordenamientos profesionales usan inserción por debajo de ~16 elementos |
| Datos **casi ordenados** en RAM (pocas inversiones) | Burbuja con bandera o, mejor, inserción / **ShellSort** | Son adaptativos: con pocas inversiones su costo se acerca a O(n). Quicksort no se beneficia |
| Uso general en RAM, máxima velocidad, sin requisito de estabilidad | **Quicksort** (mediana de tres + Hoare + introsort) | El más rápido en promedio: pocos movimientos y excelente localidad de caché. Introsort elimina el peor caso |
| Se requiere **garantía** de tiempo O(n log n) | Introsort, Heapsort o Mergesort | Quicksort puro puede caer en O(n²) con entradas adversarias, un riesgo de denegación de servicio en servidores |
| Memoria muy limitada (sistemas embebidos) y sin recursión | **ShellSort** | *In situ*, O(1) de memoria, iterativo y de código corto. Rendimiento cercano a O(n log n) hasta ~10⁶ elementos |
| **Claves enteras** de longitud fija (ID, fechas, IP) y n grande | **Radix Sort LSD** | Θ(d·n) sin comparaciones; supera a Quicksort cuando n es grande y d pequeño. Requiere O(n) de memoria extra |
| Se requiere **estabilidad** (ordenar por varias claves en pasadas) | Radix LSD, Mergesort, Burbuja, inserción; Timsort en bibliotecas | Quicksort y ShellSort no son estables. En .NET, `Enumerable.OrderBy` es estable y `Array.Sort` no |
| Archivo **mayor que la RAM**, sin conocer el orden previo | **Ordenamiento externo por mezcla**: corridas iniciales ordenadas en RAM + **intercalación de k vías** | Minimiza las pasadas, que son el costo dominante (`GNU sort` y los motores de bases de datos lo hacen con archivos temporales) |
| Archivo grande **casi ordenado** (bitácoras con algunos registros fuera de lugar) | **Mezcla Natural** | Detecta las rachas largas existentes; con r rachas solo hace ⌈log₂ r⌉ pasadas, y cero fusiones si ya está ordenado |
| Archivo grande, medio secuencial (cintas) y comportamiento **predecible** | **Mezcla Directa** | Siempre ⌈log₂ n⌉ pasadas y E/S exactamente calculable de antemano; estable |
| Combinar resultados ya ordenados (por ejemplo, de varios servidores) | **Intercalación** (k vías con montículo) | Una sola pasada secuencial: es la operación "reduce" de MapReduce y la fase final de todo ordenamiento externo |

**Observaciones sobre los sistemas reales:**

- Ningún sistema moderno usa un solo método puro. Los algoritmos de biblioteca son **híbridos**:
  - *Introsort* combina Quicksort, Heapsort e inserción.
  - *Timsort* (Python, Java para objetos) combina **mezcla natural** de rachas con inserción binaria.
  - Los ordenamientos externos combinan Quicksort en RAM para las corridas con intercalación de k vías.
- Burbuja casi no tiene uso en producción. Su valor es didáctico y su variante con bandera ilustra bien la **adaptatividad**.
- La elección entre interno y externo no depende del algoritmo sino de la **relación entre n y la memoria disponible M**. Con n ≫ M, las pasadas sobre disco dominan tanto que reducir de 27 a 3 pasadas (con k = 1000 vías) importa mucho más que el algoritmo usado dentro de la RAM.

---

## 6. Conclusiones

1. Los métodos **comparativos** tienen un límite teórico de Ω(n log n). Quicksort y ShellSort se acercan a él en la práctica. Burbuja, con Θ(n²), solo es razonable para n pequeños o datos casi ordenados.
2. **Radix Sort** rompe ese límite porque no compara: es lineal en n para claves de longitud fija, a cambio de memoria extra y de requerir claves con estructura de dígitos.
3. En Quicksort, la **estrategia de pivote** decide entre O(n log n) y O(n²). La mediana de tres, la recursión sobre la parte menor y el respaldo de introsort son las prácticas que lo hacen seguro.
4. En ShellSort, la **secuencia de brechas** decide la complejidad: de Θ(n²) con la secuencia original de Shell a ≈ n^1.2 con la de Ciura.
5. En los **métodos externos** la métrica relevante es el número de **pasadas secuenciales** sobre el disco. La intercalación es su bloque fundamental. La **mezcla directa** es predecible pero ciega al orden previo. La **mezcla natural** se adapta a él y llega a Ω(n) si el archivo ya está ordenado.
6. La **estabilidad** y la **memoria auxiliar** son tan importantes como el tiempo al elegir un método. Por eso el cuadro comparativo las muestra junto a la complejidad temporal.

La Tarea 5.2 implementa los 7 métodos y contrasta empíricamente estas predicciones.

---

## 7. Referencias

- Knuth, D. E. *The Art of Computer Programming, Vol. 3: Sorting and Searching*, 2.ª ed., Addison-Wesley, 1998. Secs. 5.2.1 (Shell), 5.2.2 (Burbuja, Quicksort), 5.2.5 (Radix), 5.4 (ordenamiento externo, mezcla natural y polifásica).
- Wirth, N. *Algoritmos + Estructuras de Datos = Programas*, Ed. del Castillo, 1980. Cap. 2.3: Mezcla Directa y Mezcla Natural sobre archivos secuenciales.
- Cormen, T. H., Leiserson, C. E., Rivest, R. L. y Stein, C. *Introduction to Algorithms*, 4.ª ed., MIT Press, 2022. Caps. 7 (Quicksort), 8 (cota inferior y Radix Sort).
- Sedgewick, R. y Wayne, K. *Algorithms*, 4.ª ed., Addison-Wesley, 2011. Secs. 2.1 (ShellSort), 2.3 (Quicksort de 3 vías), 5.1 (LSD/MSD).
- Hoare, C. A. R. "Quicksort", *The Computer Journal*, 5(1), 1962, pp. 10–16.
- Shell, D. L. "A high-speed sorting procedure", *Communications of the ACM*, 2(7), 1959, pp. 30–32.
- Ciura, M. "Best Increments for the Average Case of Shellsort", *FCT 2001*, LNCS 2138, pp. 106–117.
- Musser, D. R. "Introspective Sorting and Selection Algorithms", *Software: Practice and Experience*, 27(8), 1997.
- Microsoft Learn. Documentación de `Array.Sort` (introsort, no estable) y `Enumerable.OrderBy` (estable). <https://learn.microsoft.com/dotnet/api/>
