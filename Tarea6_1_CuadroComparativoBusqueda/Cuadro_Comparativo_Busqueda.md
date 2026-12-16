<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 6: <b>Métodos de Búsqueda</b></p>
<h1>Tarea 6.1 — Cuadro comparativo analítico de métodos de búsqueda</h1>
<p class="sub">Búsqueda secuencial · Búsqueda binaria · Funciones hash y resolución de colisiones</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · Graphviz · matplotlib · pandoc · WeasyPrint</td></tr>
<tr><td>Fecha</td><td>8 de diciembre de 2026</td></tr>
</table>
</div>

# Cuadro comparativo analítico de métodos de búsqueda

## Índice

1. [Conceptos base](#1-conceptos-base)
2. [Cuadro comparativo analítico](#2-cuadro-comparativo-analítico)
3. [Búsqueda secuencial](#3-búsqueda-secuencial)
4. [Búsqueda binaria](#4-búsqueda-binaria)
5. [Búsqueda por funciones hash](#5-búsqueda-por-funciones-hash)
6. [Análisis crítico de escenarios de uso](#6-análisis-crítico-de-escenarios-de-uso)
7. [Conclusiones](#7-conclusiones)
8. [Referencias](#8-referencias)

---

## 1. Conceptos base

**Buscar** es determinar si una **clave** x está en una colección de n registros y, si está, en qué posición. Hay dos resultados posibles, con costos muy distintos:

- **Búsqueda exitosa:** la clave existe. Su costo depende de dónde está la clave.
- **Búsqueda fallida:** la clave no existe. Normalmente es el peor caso, porque hay que **demostrar la ausencia** descartando todas las posiciones posibles.

| Criterio | Significado |
|---|---|
| **Comparaciones de clave** | Métrica clásica de costo: cuántas veces se compara x con una clave almacenada |
| **Sondas** (*probes*) | Posiciones de memoria examinadas; en tablas hash, celdas o nodos visitados |
| **Prerrequisitos** | Orden previo de los datos o estructura auxiliar (tabla, función hash) |
| **Espacio** | Memoria además de los datos |
| **Eficiencia en caché** | Si los accesos son contiguos (aprovechan las líneas de 64 B y el *prefetcher*) o dispersos (un fallo de caché por acceso) |
| **Consultas de rango / orden** | Si la estructura permite "todas las claves entre a y b", el mínimo o el sucesor. Las tablas hash **no** lo permiten |

**Cotas inferiores:**

- **Arreglo sin orden.** Cualquier algoritmo debe examinar los n elementos para concluir que x no está, así que la búsqueda fallida cuesta **Ω(n)**.
- **Arreglo ordenado, solo comparaciones.** Un árbol de decisión binario con n + 1 resultados posibles tiene altura ≥ ⌈log₂(n + 1)⌉. Ningún método basado en comparaciones supera **Ω(log n)**, y la búsqueda binaria es óptima.
- **Hashing.** No compara para "navegar": **calcula** la posición a partir de la clave. Por eso puede lograr O(1) esperado, a cambio de memoria extra y de perder el orden.


<div class="carta-h">

## 2. Cuadro comparativo analítico

| Método | Prerrequisitos (orden / estructura) | Mejor Ω | Promedio Θ exitosa | Promedio Θ fallida | Peor O | Espacio extra | Colisiones | Eficiencia en caché | Rango / orden |
|---|---|:--:|:--:|:--:|:--:|---|---|---|:--:|
| **Secuencial estándar** | Ninguno: arreglo o lista en cualquier orden | Ω(1) | (n + 1)/2 | n | O(n) | O(1) | No aplica | **Excelente**: acceso contiguo, el *prefetcher* anticipa | No |
| **Secuencial con centinela** | Una posición libre al final (a[n] ← x) | Ω(1) | (n + 1)/2 | n + 1 | O(n) | O(1) (1 celda) | No aplica | Excelente; elimina la comparación `i < n` del ciclo | No |
| **Secuencial con corte anticipado** | Arreglo **ordenado** | Ω(1) | (n + 1)/2 | ≈ (n + 1)/2 | O(n) | O(1) | No aplica | Excelente | Parcial |
| **Binaria iterativa** | Arreglo **ordenado** con acceso aleatorio O(1); ordenar cuesta Θ(n log n) | Ω(1) | ≈ log₂ n − 1 | ≈ log₂ n | O(log n) | **O(1)** | No aplica | Regular: saltos de n/2, n/4…; los niveles superiores quedan en caché, los inferiores fallan | **Sí** |
| **Binaria recursiva** | Igual | Ω(1) | ≈ log₂ n − 1 | ≈ log₂ n | O(log n) | O(log n) de pila | No aplica | Regular | Sí |
| **lower_bound / upper_bound** | Arreglo ordenado (admite duplicados) | Θ(log n) | ⌈log₂(n + 1)⌉ | ⌈log₂(n + 1)⌉ | O(log n) | O(1) | No aplica | Regular | **Sí**: rango = ub − lb |
| **Hash · encadenamiento separado** | Función hash + arreglo de m cubetas con listas | Ω(1) | 1 + α/2 | α (1 + α con el acceso a la cubeta) | O(n): todo en una cubeta | O(n + m) (nodo + referencia por clave) | Lista en la cubeta; α puede ser > 1 | Mala: persecución de punteros (nodos dispersos en el *heap*) | No |
| **Hash · sondeo lineal** | Función hash + m celdas, α < 1 (≤ 0.5–0.7 recomendado), lápidas al borrar | Ω(1) | ½(1 + 1/(1−α)) | ½(1 + 1/(1−α)²) | O(n) | O(m), sin punteros | Celda siguiente; **agrupamiento primario** | **La mejor**: las sondas caen en la misma línea de caché | No |
| **Hash · sondeo cuadrático** | m primo y α ≤ 0.5 para garantizar celda libre | Ω(1) | ≈ 1 − α/2 + ln(1/(1−α)) | ≈ 1/(1−α) − α + ln(1/(1−α)) | O(n) | O(m) | Saltos i²; **agrupamiento secundario** | Buena en las primeras sondas | No |
| **Hash · doble dispersión** | Dos funciones; h₂(k) ≠ 0 y coprima con m (m primo) | Ω(1) | (1/α)·ln(1/(1−α)) | 1/(1−α) | O(n) | O(m) | Paso propio h₂(k): sin agrupamiento | Regular: cada sonda es un acceso aleatorio | No |

**Notas.**

- α = n/m es el factor de carga.
- Las fórmulas de direccionamiento abierto suponen hashing uniforme; la del sondeo lineal es el análisis exacto de Knuth.
- En la binaria, los primeros niveles siempre caen en las mismas posiciones (n/2, n/4…), que permanecen en caché entre búsquedas. Los últimos niveles tocan posiciones distintas en cada consulta y provocan fallos de caché.

</div>

---

## 3. Búsqueda secuencial

Recorre los elementos uno por uno. Es el único método que **no exige nada** de los datos.

```text
Estándar(a[0..n−1], x):                Centinela(a[0..n], x):          OrdenadaConCorte(a ordenado, x):
  para i ← 0 hasta n − 1:                a[n] ← x       // centinela      para i ← 0 hasta n − 1:
     si a[i] = x: devolver i             i ← 0                               si a[i] ≥ x:
  devolver −1                            mientras a[i] ≠ x: i ← i + 1           devolver (a[i] = x ? i : −1)
                                         devolver (i < n ? i : −1)        devolver −1
```

| Variante | Comparaciones por iteración | Exitosa (promedio) | Fallida | Ventaja |
|---|---|---|---|---|
| Estándar | 2: control `i < n` + clave | (n + 1)/2 de clave | n de clave + n + 1 de control | Ningún requisito |
| Centinela | **1**: solo la clave | (n + 1)/2 | n + 1 de clave + **1** de control | Reduce a la mitad las comparaciones del ciclo interno (Knuth, algoritmo Q) |
| Corte anticipado | 1–2 | (n + 1)/2 | ≈ (n + 1)/2 | Las fallidas se detienen en el primer elemento mayor |

El **centinela** garantiza que el ciclo termina sin preguntar si se acabó el arreglo, porque la clave siempre se encontrará, a más tardar en la posición extra. Al final, una sola comparación (`i < n`) distingue entre el hallazgo real y el centinela.

En hardware antiguo esta optimización ahorraba casi la mitad del tiempo. En CPU modernas el predictor de saltos acierta siempre la condición `i < n`, así que la ganancia práctica es menor. La Tarea 6.2 la mide empíricamente.

**Probabilidades no uniformes.** Si algunas claves se consultan mucho más que otras, conviene colocarlas al frente: ordenar por frecuencia, *move-to-front* o *transpose*. Así el costo esperado baja de (n + 1)/2 hacia O(1) para las consultas frecuentes.

---

## 4. Búsqueda binaria

Con el arreglo **ordenado**, se compara x con el elemento central y se descarta la mitad donde no puede estar. Tras k iteraciones quedan ≈ n/2ᵏ candidatos, así que el número de iteraciones es ⌊log₂ n⌋ + 1 como máximo.

<div class="figura">
<img src="diagramas/binaria_vs_secuencial.svg" alt="Binaria frente a secuencial" width="100%">
<p class="pie">Figura 1. Reducción del espacio de búsqueda para x = 58 en 16 elementos. La secuencial descarta un elemento por comparación (13 comparaciones); la binaria descarta la mitad (4 iteraciones). Generado ejecutando ambos algoritmos.</p>
</div>

```text
BinariaIterativa(a ordenado, x):              BinariaRecursiva(a, x, bajo, alto):
  bajo ← 0;  alto ← n − 1                       si bajo > alto: devolver −1          // caso base
  mientras bajo ≤ alto:                         medio ← bajo + (alto − bajo) / 2
     medio ← bajo + (alto − bajo) / 2           si a[medio] = x: devolver medio
     si a[medio] = x: devolver medio            si a[medio] < x: devolver BinariaRecursiva(a, x, medio + 1, alto)
     si a[medio] < x: bajo ← medio + 1          devolver BinariaRecursiva(a, x, bajo, medio − 1)
     si no:           alto ← medio − 1
  devolver −1
```

**Iterativa frente a recursiva.** Hacen el mismo número de comparaciones. La recursiva usa O(log n) de pila: unos 17 marcos con n = 100 000, sin riesgo de desbordamiento, pero con el costo de las llamadas. La iterativa usa O(1) y es la preferida en la práctica.

**Punto medio seguro.** La forma ingenua `medio = (bajo + alto) / 2` **desborda** un entero de 32 bits cuando bajo + alto > 2³¹ − 1, es decir, en arreglos de más de ~1 073 millones de elementos. El resultado es un índice negativo y una excepción o un acceso inválido. Este error estuvo cerca de nueve años en `java.util.Arrays.binarySearch` (Bloch, 2006). La forma correcta es `bajo + (alto − bajo) / 2`, porque alto − bajo nunca desborda.

**Límites inferior y superior.** Con claves duplicadas, "¿existe x?" no basta:

- `lower_bound(x)`: primer índice con a[i] ≥ x.
- `upper_bound(x)`: primer índice con a[i] > x.

Con ellos:

- las ocurrencias de x son `upper_bound(x) − lower_bound(x)`;
- el número de claves en el rango [a, b] es `upper_bound(b) − lower_bound(a)`, en O(log n).

Esto es algo que una tabla hash **no puede** hacer.

**Costo amortizado de ordenar.** Si los datos llegan desordenados, la binaria exige ordenarlos antes, con un costo Θ(n log n). Con K búsquedas, en el modelo de comparaciones:

```text
Secuencial:        K · n/2               (exitosas)
Ordenar + binaria: c · n·log₂ n + K · log₂ n
Punto de equilibrio: K* ≈ c · n·log₂ n / (n/2 − log₂ n) ≈ 2c · log₂ n
```

Con n = 100 000 y c ≈ 1.4 (introsort), K* ≈ 2 · 1.4 · 17 ≈ **47 búsquedas**. A partir de unas decenas de consultas, ordenar una vez y usar la binaria es más barato. Para **una sola consulta** sobre datos desordenados, la secuencial gana: ordenar ya cuesta más que recorrer el arreglo. La Tarea 6.2 mide este punto de equilibrio en tiempo real.

---

## 5. Búsqueda por funciones hash

Una **función de dispersión** h convierte la clave en un índice 0..m−1 de una tabla. Si h reparte bien las claves, cada búsqueda examina en promedio un número **constante** de posiciones, sin importar n.

### 5.1 Funciones de dispersión

| Método | Fórmula | Ejemplo (k = 123 456, m = 97) | Comentario |
|---|---|---|---|
| **División modular** | h(k) = k mod m | 123 456 mod 97 = **72** | Rápida. Con **m primo** (y lejos de potencias de 2) usa todos los bits de k. Con m = 2ᵖ solo usa los p bits bajos y las claves con patrón colisionan |
| **Multiplicación** (Knuth) | h(k) = ⌊m · (k·A mod 1)⌋, A = (√5 − 1)/2 ≈ 0.618034 | k·A = 76 300.00412… → frac 0.00412 → ⌊97 · 0.00412⌋ = **0** | m puede ser cualquiera (incluso 2ᵖ). Se implementa con aritmética entera: (k · ⌊A·2³²⌋ mod 2³²) · m ≫ 32 |
| **Plegamiento** (*folding*) | Partir k en grupos de dígitos y sumarlos, mod m | 123 + 456 = 579 → 579 mod 97 = **94** | Útil para claves largas (números de cuenta, teléfonos); todas sus partes influyen |
| **Mitad del cuadrado** (*mid-square*) | Elevar k al cuadrado y tomar los dígitos o bits centrales | 123 456² = 15 241 383 936 → dígitos centrales 1383 → mod 97 = **25** | Los bits centrales dependen de todos los bits de k |
| **Polinómico** (cadenas) | h(s) = s₀·Bⁿ⁻¹ + s₁·Bⁿ⁻² + … + sₙ₋₁ (mod 2ʷ), B = 31 | h("abc") = 97·31² + 98·31 + 99 = **96 354** | Método de Horner; el orden importa ("ab" ≠ "ba"). Es el `hashCode` de `String` en Java |

<div class="figura">
<img src="diagramas/calidad_dispersion.svg" alt="Calidad de las funciones de dispersión" width="100%">
<p class="pie">Figura 2. 5 000 claves con patrón (múltiplos de 64). Con división y m = 1024 = 2¹⁰ solo se usan 16 cubetas (cadena máxima de 313). Con m = 1031 primo o con el método de multiplicación, el reparto es casi uniforme (máximo de 5 a 8).</p>
</div>

### 5.2 Factor de carga y redimensionamiento (*rehashing*)

El **factor de carga** α = n/m mide qué tan llena está la tabla, y todos los costos esperados dependen de él (sección 5.4).

Para mantener α acotado, al rebasar un umbral (por ejemplo, α > 0.75) se crea una tabla de **≈ 2m** celdas (el siguiente primo) y se **reinsertan** todas las claves. Las posiciones cambian porque dependen de m. Esa operación cuesta Θ(n), pero como la capacidad se duplica, ocurre cada vez con menos frecuencia: el costo **amortizado** por inserción sigue siendo O(1), por el mismo argumento que `List<T>.Add`.

En direccionamiento abierto, las **lápidas** también cuentan para el umbral, y el *rehashing* las elimina.

### 5.3 Mecanismos de resolución de colisiones

Una **colisión** ocurre cuando dos claves distintas obtienen el mismo índice. Por el principio del palomar son inevitables. Con m = 365 y solo 23 claves, la probabilidad de al menos una colisión ya supera el 50 % (paradoja del cumpleaños).

<div class="figura">
<img src="diagramas/colisiones_hash.svg" alt="Resolución de colisiones" width="92%">
<p class="pie">Figura 3. Las mismas 8 claves en m = 11 con las tres estrategias. En el sondeo lineal se forma un bloque contiguo de 8 celdas (agrupamiento primario). En la doble dispersión cada clave salta con su propio paso.</p>
</div>

**Encadenamiento separado (*separate chaining*).** Cada cubeta apunta a una **lista enlazada** (o a un arreglo dinámico o "cubeta") con todas las claves que caen en ella.

- Insertar es O(1): se agrega al inicio de la lista.
- Buscar recorre la cadena: 1 + α/2 comparaciones si existe y α si no.
- Ventajas: α puede ser mayor que 1, el rendimiento se degrada suavemente y borrar es trivial (quitar el nodo).
- Desventajas: un nodo por clave (memoria y presión sobre el GC) y la persecución de punteros, que es poco amigable con la caché.

**Direccionamiento abierto (*open addressing*).** Todas las claves viven en el propio arreglo (α < 1). Ante una colisión se prueba la secuencia h(k, 0), h(k, 1), h(k, 2)… hasta encontrar la clave o una celda vacía.

| Sondeo | h(k, i) | Problema |
|---|---|---|
| **Lineal** | (h(k) + i) mod m | **Agrupamiento primario:** las celdas ocupadas forman bloques contiguos. Toda clave que cae en un bloque lo recorre hasta el final y, al insertarse, lo alarga. Un bloque de longitud L "atrae" a las claves con probabilidad (L + 1)/m |
| **Cuadrático** | (h(k) + c₁·i + c₂·i²) mod m | Rompe los bloques, pero las claves con **el mismo** h(k) siguen la misma secuencia: **agrupamiento secundario**. Con m primo y α ≤ 0.5 se garantiza encontrar celda libre |
| **Doble dispersión** | (h₁(k) + i·h₂(k)) mod m, con h₂(k) = 1 + (k mod (m − 1)) | Cada clave tiene **su propio paso**: dos claves solo comparten secuencia si coinciden en h₁ **y** en h₂. Es lo más cercano al hashing uniforme ideal. Con m primo, todo paso de 1 a m − 1 recorre las m celdas |

**Eliminación en direccionamiento abierto.** No se puede marcar la celda como "vacía", porque cortaría la secuencia de sondeo de las claves insertadas después, que pasaron por ella. Se marca como **borrada (lápida)**:

- la búsqueda **continúa** al ver una lápida;
- la inserción **puede reutilizarla**.

Por eso cada celda tiene tres estados: `Vacía`, `Ocupada` y `Borrada`.

### 5.4 Número esperado de sondas en función de α

<div class="figura">
<img src="diagramas/curva_sondas_alfa.svg" alt="Curva de sondas vs alfa" width="100%">
<p class="pie">Figura 4. Sondas o comparaciones esperadas para α ∈ [0, 0.95]. El encadenamiento crece linealmente; el direccionamiento abierto explota cuando α → 1, sobre todo el sondeo lineal en búsquedas fallidas.</p>
</div>

| α | Encad. exitosa 1 + α/2 | Encad. fallida α | Lineal exitosa | Lineal fallida | Doble exitosa | Doble fallida |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 0.25 | 1.125 | 0.25 | 1.17 | 1.39 | 1.15 | 1.33 |
| 0.50 | 1.25 | 0.50 | 1.50 | 2.50 | 1.39 | 2.00 |
| 0.75 | 1.375 | 0.75 | 2.50 | 8.50 | 1.85 | 4.00 |
| 0.90 | 1.45 | 0.90 | 5.50 | **50.50** | 2.56 | 10.00 |
| 0.95 | 1.475 | 0.95 | 10.50 | **200.50** | 3.15 | 20.00 |

De aquí salen las reglas prácticas de diseño:

- Direccionamiento abierto: α ≤ 0.5 con sondeo lineal, y hasta ~0.7–0.8 con doble dispersión.
- Encadenamiento: hasta ~1.

---

## 6. Análisis crítico de escenarios de uso

| Escenario | Método recomendado | Justificación |
|---|---|---|
| Conjunto pequeño (n ≲ 50–100) | **Secuencial** | La constante domina: un recorrido contiguo de pocos elementos es más rápido que calcular un hash o saltar en una binaria. .NET lo hace en `Array.IndexOf` |
| **Una sola consulta** (o muy pocas) sobre datos desordenados | **Secuencial** | Ordenar cuesta Θ(n log n) y construir una tabla, Θ(n): más que un solo recorrido de n/2 en promedio |
| Datos que llegan como flujo o lista enlazada (sin acceso aleatorio) | **Secuencial** | La binaria necesita acceso aleatorio O(1) |
| Datos **estáticos y ordenados**, muchas consultas | **Binaria** | Θ(log n) con **O(1) de memoria extra**: 17 comparaciones para 100 000 elementos y ni un byte adicional |
| **Consultas de rango**, mínimo/máximo, sucesor, "los k más cercanos" | **Binaria** (`lower_bound`/`upper_bound`) o árbol balanceado | La tabla hash destruye el orden: no puede responder "claves entre a y b" sin revisar todo |
| Memoria muy limitada (sistemas embebidos, índices en ROM) | **Binaria** | La tabla hash necesita m > n celdas, o nodos con punteros |
| **Búsquedas puntuales O(1) muy frecuentes** (diccionarios, conjuntos, tablas de símbolos) | **Tabla hash** | Costo esperado constante e independiente de n. Es la base de `Dictionary<TKey,TValue>`, `HashSet<T>`, los `dict` de Python y los *HashMap* de Java |
| **Cachés** (memoización, cachés web y de DNS, LRU) | **Tabla hash** (+ lista doble para LRU) | El acceso por clave debe ser O(1); el orden no importa |
| Detección de duplicados, conteo de frecuencias, *joins* en bases de datos | **Tabla hash** (*hash join*) | Una pasada O(n) en lugar de ordenar, que es O(n log n) |
| Tabla hash con alto rendimiento de caché y pocas eliminaciones | **Direccionamiento abierto**, idealmente con sondeo lineal (α ≤ 0.5) | Las sondas consecutivas comparten línea de caché. Las tablas modernas son de direccionamiento abierto: Python (sondeo perturbado), Rust y Go ≥ 1.24 (*SwissTable*, sondeo por grupos) |
| Tabla hash con α alto o variable, o con muchas eliminaciones | **Encadenamiento separado** o **doble dispersión** | El encadenamiento se degrada suavemente y borra sin lápidas; la doble dispersión tolera α ≈ 0.8 sin agrupamiento |
| Claves controladas por un adversario (servidores web) | Hash con **semilla aleatoria** (SipHash) o árbol balanceado | Un atacante que conoce h puede forzar todas las claves a una cubeta: O(n) por operación, una denegación de servicio |

**Observaciones finales:**

- La búsqueda secuencial, aunque "lenta", es la más robusta: no requiere nada y aprovecha la caché al máximo.
- La binaria intercambia un costo inicial de ordenamiento por consultas logarítmicas **y conserva el orden**.
- El hashing logra O(1) esperado a cambio de memoria, de una buena función de dispersión, de controlar α y de renunciar al orden.

---

## 7. Conclusiones

1. La búsqueda secuencial es Θ(n) y no exige nada. El **centinela** elimina la comparación de control del ciclo interno sin cambiar el orden de crecimiento.
2. La búsqueda binaria alcanza la cota inferior Ω(log n) de los métodos comparativos. Exige datos **ordenados** (costo amortizable tras unas ~2·log₂ n consultas), un **punto medio sin desbordamiento** y, con `lower_bound`/`upper_bound`, responde consultas de rango.
3. Las tablas hash rompen la cota Ω(log n) porque **calculan** la posición en lugar de compararla. Su costo esperado depende solo del **factor de carga α**, no de n.
4. La función de dispersión importa: con división y m potencia de 2, un patrón en las claves produce cadenas de 313 elementos; con m primo o con el método de multiplicación, el reparto es uniforme.
5. Entre las estrategias de colisión:
   - el **encadenamiento** es el más estable ante α alto (1 + α/2);
   - el **sondeo lineal** es el más rápido en caché, pero sufre agrupamiento primario (50.5 sondas fallidas con α = 0.9);
   - la **doble dispersión** se acerca al hashing uniforme ideal (10 sondas con α = 0.9).
6. Ningún método domina en todos los escenarios. La elección depende del número de consultas, de si los datos cambian, de la memoria disponible y de si se necesitan consultas de rango.

La Tarea 6.2 implementa estos métodos y contrasta empíricamente cada una de las fórmulas de este cuadro.

---

## 8. Referencias

- Knuth, D. E. *The Art of Computer Programming, Vol. 3: Sorting and Searching*, 2.ª ed., Addison-Wesley, 1998. Secs. 6.1 (secuencial, algoritmo Q con centinela), 6.2.1 (binaria), 6.4 (hashing: análisis del sondeo lineal y de la doble dispersión).
- Cormen, T. H., Leiserson, C. E., Rivest, R. L. y Stein, C. *Introduction to Algorithms*, 4.ª ed., MIT Press, 2022. Cap. 11 (*Hash Tables*), Teoremas 11.1, 11.2, 11.6 y 11.8.
- Sedgewick, R. y Wayne, K. *Algorithms*, 4.ª ed., Addison-Wesley, 2011. Secs. 3.1 (búsqueda binaria, *rank*) y 3.4 (*separate chaining* y *linear probing*).
- Bloch, J. "Extra, Extra – Read All About It: Nearly All Binary Searches and Mergesorts are Broken", *Google Research Blog*, 2006.
- Weiss, M. A. *Data Structures and Algorithm Analysis in C++*, 4.ª ed., Pearson, 2014. Cap. 5 (*Hashing*: sondeo cuadrático y doble dispersión).
- Microsoft Learn. Documentación de `Array.BinarySearch`, `Dictionary<TKey,TValue>` y `HashSet<T>`. <https://learn.microsoft.com/dotnet/api/>
