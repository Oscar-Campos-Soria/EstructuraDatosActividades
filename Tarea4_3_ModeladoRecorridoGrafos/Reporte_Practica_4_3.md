<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 4: <b>Estructuras No Lineales</b></p>
<h1>Práctica 4.3 — Modelado y recorrido de grafos</h1>
<p class="sub">Sistema de Optimización de Rutas de Distribución Logística<br>Grafo ponderado de 10 centros del noreste de México · Algoritmo de Dijkstra · C# / .NET 10</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · .NET SDK 10.0.400 · C# 14 · Graphviz</td></tr>
<tr><td>Fecha</td><td>7 de diciembre de 2026</td></tr>
</table>
</div>

# Reporte de la Práctica 4.3

## Índice

1. [Planteamiento del problema](#1-planteamiento-del-problema)
2. [Formulación matemática](#2-formulación-matemática)
3. [Modelado de la red](#3-modelado-de-la-red)
4. [Representaciones: lista y matriz de adyacencia](#4-representaciones-lista-y-matriz-de-adyacencia)
5. [Algoritmo de Dijkstra](#5-algoritmo-de-dijkstra)
6. [Arquitectura del software](#6-arquitectura-del-software)
7. [Traza detallada de ejecución](#7-traza-detallada-de-ejecución)
8. [Resultados de optimización](#8-resultados-de-optimización)
9. [Validación](#9-validación)
10. [Conclusiones](#10-conclusiones)
11. [Anexo A: salida completa de la demostración](#anexo-a-salida-completa-de-la-demostración)

---

## 1. Planteamiento del problema

Una empresa de distribución industrial con base en **Monclova, Coahuila** abastece a nueve centros de distribución (CEDIS) del noreste y centro-norte de México. Las ciudades fronterizas (Piedras Negras, Nuevo Laredo) son puntos de cruce de mercancía, y Monterrey, Saltillo, Torreón, Zacatecas, San Luis Potosí, Matehuala y Sabinas son destinos industriales. Cada día, el área de logística debe decidir **por qué tramos carreteros** enviar cada tractocamión para **minimizar la distancia recorrida**, y con ella el combustible, el desgaste y el tiempo de entrega.

Con 10 ciudades y 16 tramos, el número de **caminos simples** entre dos ciudades ya es demasiado grande para enumerarlos a mano con seguridad. Además, una elección "intuitiva" (ir siempre por la ciudad grande más cercana) no siempre es la óptima. Por ejemplo, de Monterrey a San Luis Potosí resulta más corto el tramo alterno por Linares que el paso obvio por Saltillo (sección 8).

**Objetivo:** modelar la red como un **grafo ponderado** y aplicar el **algoritmo de Dijkstra** para:

1. obtener la ruta óptima entre cualquier par de ciudades, con la **secuencia exacta** de tramos;
2. obtener el **árbol de caminos mínimos** desde el CEDIS de origen hacia todos los destinos;
3. mostrar la **traza paso a paso** del algoritmo, para auditar y enseñar su funcionamiento;
4. analizar la red: matriz de distancias mínimas, ciudad más céntrica y ahorros frente a rutas alternativas.

> **Nota sobre los datos.** Las distancias son **aproximaciones por carretera** redondeadas a múltiplos de 5 km, con fines académicos. Para estimar tiempos se supone una velocidad promedio de tractocamión de **80 km/h**. El modelo admite reemplazarlas por datos oficiales sin cambiar el código: basta editar `Datos/RedLogistica.cs`.

---

## 2. Formulación matemática

**Grafo.** La red es un grafo **no dirigido, ponderado, conexo y disperso**:

```text
G = (V, E, w)      |V| = 10      |E| = 16      w : E → ℝ≥0  (km)
```

con

- V = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, ZAC, SLP, MAT};
- cada arista {u, v} ∈ E representando un tramo carretero transitable en ambos sentidos.

**Densidad:**

```text
D = |E| / ( |V|·(|V| − 1) / 2 ) = 16 / 45 ≈ 0.356
```

El grafo es disperso: solo existe uno de cada tres tramos posibles.

**Camino y costo.** Un camino de *s* a *t* es una secuencia P = ⟨v₀ = s, v₁, …, vₖ = t⟩ con {vᵢ₋₁, vᵢ} ∈ E. Su costo es

```text
w(P) = Σ (i = 1 … k)  w(vᵢ₋₁, vᵢ)
```

**Problema de optimización (camino más corto de una fuente):**

```text
δ(s, t) = min { w(P) : P es un camino de s a t }        δ(s, t) = ∞ si no existe camino
```

Se busca δ(s, v) para **todo** v ∈ V, junto con un camino que la alcance.

**Condiciones de optimalidad (Bellman).** Una función *d* es la distancia mínima si y solo si d(s) = 0 y, para toda arista, d(v) ≤ d(u) + w(u, v), con igualdad en las aristas del árbol de caminos mínimos. La prueba V-12 verifica esta desigualdad sobre las 32 aristas dirigidas y los 10 orígenes.

**Por qué Dijkstra es aplicable.** Todos los pesos son **no negativos** (las distancias no pueden ser negativas). El método `AgregarArista` **rechaza** pesos negativos (prueba V-15), porque con ellos el criterio voraz de Dijkstra dejaría de ser correcto. En ese caso haría falta Bellman–Ford.

---

## 3. Modelado de la red

### 3.1 Vértices y aristas

| Índice | Clave | Ciudad | Grado |   | Tramo | km | Vía |
|---:|:---:|---|:---:|---|---|---:|---|
| 0 | MCV | Monclova | 4 | | MCV – SAB | 115 | Fed. 57 |
| 1 | SAB | Sabinas | 3 | | SAB – PNG | 130 | Fed. 57 |
| 2 | PNG | Piedras Negras | 2 | | SAB – NLD | 225 | Carr. Sabinas–Colombia |
| 3 | NLD | Nuevo Laredo | 3 | | PNG – NLD | 205 | Fed. 2 |
| 4 | MTY | Monterrey | 4 | | MCV – MTY | 195 | Fed. 53 |
| 5 | SAL | Saltillo | 5 | | MCV – SAL | 190 | Fed. 57 |
| 6 | TRC | Torreón | 3 | | MCV – TRC | 340 | Fed. 30 / 40 |
| 7 | ZAC | Zacatecas | 3 | | NLD – MTY | 225 | Fed. 85D |
| 8 | SLP | San Luis Potosí | 2 | | MTY – SAL | 85 | Fed. 40D |
| 9 | MAT | Matehuala | 3 | | SAL – TRC | 275 | Fed. 40D |
| | | | | | SAL – MAT | 260 | Fed. 57 |
| | | | | | SAL – ZAC | 370 | Fed. 54 |
| | | | | | TRC – ZAC | 390 | Fed. 49 |
| | | | | | MAT – SLP | 190 | Fed. 57 |
| | | | | | ZAC – SLP | 190 | Fed. 49 |
| | | | | | MTY – MAT | 330 | Fed. 85 / 58 / 61 vía Linares |

Σ grados = 32 = 2|E| (lema del apretón de manos) · longitud total de la red: **3 715 km**.

### 3.2 Representación visual (SVG vectorial)

<div class="figura">
<img src="diagramas/red_logistica.svg" alt="Grafo de la red logística" width="70%">
<p class="pie">Figura 1. Red logística como grafo ponderado no dirigido (disposición aproximadamente geográfica, norte arriba). Generado por el propio programa con <code>dotnet run -- --dot</code> y renderizado con Graphviz <code>neato</code>.</p>
</div>

### 3.3 Representación ASCII (la misma que imprime la consola)

```text
                             ┌────────────────────┐
                             │ PIEDRAS NEGRAS PNG │
                             └──┬──────────────┬──┘
                            130 │              │ 205
                    ┌───────────┴─┐        ┌───┴──────────────┐
                    │ SABINAS SAB ├──225───┤ NUEVO LAREDO NLD │
                    └──────┬──────┘        └────────┬─────────┘
                       115 │                        │ 225
┌─────────────┐     ┌──────┴───────┐       ┌────────┴──────┐
│ TORREÓN TRC ├─340─┤ MONCLOVA MCV ├──195──┤ MONTERREY MTY │
└──┬───────┬──┘     └──────┬───────┘       └──┬─────────┬──┘
   │       │           190 │                  │ 85      │
   │       │        ┌──────┴───────┐          │         │
   │       └──275───┤ SALTILLO SAL ├──────────┘         │ 330
   │ 390            └──┬────────┬──┘                    │
   │               370 │        │ 260                   │
┌──┴────────────┐      │    ┌───┴───────────┐           │
│ ZACATECAS ZAC ├──────┘    │ MATEHUALA MAT ├───────────┘
└──────┬────────┘           └───────┬───────┘
   190 │                            │ 190
       │    ┌─────────────────────┐ │
       └────┤ SAN LUIS POTOSÍ SLP ├─┘
            └─────────────────────┘
```

---

## 4. Representaciones: lista y matriz de adyacencia

`GrafoPonderado` usa como **estructura primaria** la **lista de adyacencia** (`List<List<Arista>>`), porque el grafo es disperso y Dijkstra recorre los vecinos de cada vértice. La **matriz de adyacencia** equivalente se construye bajo demanda con `ObtenerMatrizAdyacencia()`. La prueba V-02 verifica que ambas representen exactamente las mismas aristas.

### 4.1 Lista de adyacencia: espacio O(V + E) = 10 cabeceras + 32 entradas

| Vértice | Vecinos `[destino, km]` |
|---|---|
| 0 MCV Monclova | [SAB, 115] → [MTY, 195] → [SAL, 190] → [TRC, 340] → null |
| 1 SAB Sabinas | [MCV, 115] → [PNG, 130] → [NLD, 225] → null |
| 2 PNG Piedras Negras | [SAB, 130] → [NLD, 205] → null |
| 3 NLD Nuevo Laredo | [SAB, 225] → [PNG, 205] → [MTY, 225] → null |
| 4 MTY Monterrey | [MCV, 195] → [NLD, 225] → [SAL, 85] → [MAT, 330] → null |
| 5 SAL Saltillo | [MCV, 190] → [MTY, 85] → [TRC, 275] → [MAT, 260] → [ZAC, 370] → null |
| 6 TRC Torreón | [MCV, 340] → [SAL, 275] → [ZAC, 390] → null |
| 7 ZAC Zacatecas | [SAL, 370] → [TRC, 390] → [SLP, 190] → null |
| 8 SLP San Luis Potosí | [MAT, 190] → [ZAC, 190] → null |
| 9 MAT Matehuala | [SAL, 260] → [SLP, 190] → [MTY, 330] → null |

### 4.2 Matriz de adyacencia: espacio O(V²) = 100 celdas, solo 32 con arista (32 %)

| | MCV | SAB | PNG | NLD | MTY | SAL | TRC | ZAC | SLP | MAT |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| **MCV** | 0 | 115 | ∞ | ∞ | 195 | 190 | 340 | ∞ | ∞ | ∞ |
| **SAB** | 115 | 0 | 130 | 225 | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| **PNG** | ∞ | 130 | 0 | 205 | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| **NLD** | ∞ | 225 | 205 | 0 | 225 | ∞ | ∞ | ∞ | ∞ | ∞ |
| **MTY** | 195 | ∞ | ∞ | 225 | 0 | 85 | ∞ | ∞ | ∞ | 330 |
| **SAL** | 190 | ∞ | ∞ | ∞ | 85 | 0 | 275 | 370 | ∞ | 260 |
| **TRC** | 340 | ∞ | ∞ | ∞ | ∞ | 275 | 0 | 390 | ∞ | ∞ |
| **ZAC** | ∞ | ∞ | ∞ | ∞ | ∞ | 370 | 390 | 0 | 190 | ∞ |
| **SLP** | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | 190 | 0 | 190 |
| **MAT** | ∞ | ∞ | ∞ | ∞ | 330 | 260 | ∞ | ∞ | 190 | 0 |

La matriz es **simétrica** (grafo no dirigido). Con 10 vértices ambas representaciones son pequeñas. Para una red nacional de 2 500 localidades, la matriz necesitaría 6.25 millones de celdas, mientras que la lista solo necesitaría unas cuantas decenas de miles de entradas.

| Operación | Lista (usada) | Matriz |
|---|---|---|
| Espacio | O(V + E) = 42 | O(V²) = 100 |
| ¿Existe el tramo u–v? | O(grado(u)) ≤ 5 | O(1) |
| Recorrer vecinos de u (lo que hace Dijkstra) | **O(grado(u))** | O(V) |
| Dijkstra completo (selección lineal) | O(V² + E) | O(V²) |

---

## 5. Algoritmo de Dijkstra

### 5.1 Pseudocódigo (implementación de `AlgoritmoDijkstra.Ejecutar`)

```text
Dijkstra(G, s, destino?):
    para cada v ∈ V:  d[v] ← ∞;  pred[v] ← —;  visitado[v] ← falso
    d[s] ← 0
    repetir |V| veces:
        u ← vértice NO visitado con d[u] mínima         // selección lineal O(V); empate → menor índice
        si u no existe o d[u] = ∞:  terminar             // lo restante es inalcanzable
        visitado[u] ← verdadero                          // d[u] es DEFINITIVA
        para cada arista (u, v, w) en Lista[u]:          // RELAJACIÓN
            si no visitado[v] y d[u] + w < d[v]:
                d[v] ← d[u] + w;  pred[v] ← u
        registrar paso (u, relajaciones, copia de d[], pred[], S)   // traza
        si u = destino:  terminar (parada temprana)
    devolver d[], pred[], traza

ReconstruirRuta(t):  seguir pred[] desde t hasta s y voltear la secuencia      // O(V)
```

### 5.2 Corrección (idea de la demostración)

**Invariante:** cuando *u* se agrega al conjunto S de vértices definitivos, d[u] = δ(s, u).

Supóngase que existiera un camino más corto P hacia *u*. P sale de S por alguna arista (x, y) con y ∉ S. Como x ∈ S, la arista ya se relajó, así que d[y] ≤ d[x] + w(x,y) ≤ w(P). Los pesos son ≥ 0, así que el tramo de P después de *y* no puede reducir el costo: w(P) ≥ d[y]. Además, *u* se eligió como el mínimo, de modo que d[u] ≤ d[y] ≤ w(P). Por lo tanto, ningún camino es más corto que d[u]. ∎

### 5.3 Complejidad

| Variante | Selección del mínimo | Tiempo total | Espacio | Uso en este proyecto |
|---|---|---|---|---|
| **Arreglo (implementada)** | O(V) por iteración | **O(V² + E) = O(V²)** | O(V) + traza O(V²) | Algoritmo principal: produce la **tabla de iteraciones** |
| Montículo binario (`PriorityQueue`) | O(log V) | O((V + E) log V) | O(V + E) | `DistanciasConMonticulo`: verificación cruzada (V-08) |
| Floyd–Warshall (todos los pares) | — | O(V³) | O(V²) | Verificación de los 100 pares (V-09) |

Con V = 10 y E = 16, la versión de arreglo hace a lo más 100 comparaciones de selección más 32 relajaciones, y es la más clara para trazar. Para redes grandes y dispersas convendría la variante con montículo.

---

## 6. Arquitectura del software

<div class="figura">
<img src="diagramas/clases_grafo.svg" alt="Diagrama de clases Tarea 4.3" width="100%">
<p class="pie">Figura 2. Diagrama de clases. En azul, el dominio (grafo y algoritmo); en blanco, los registros de resultado y de traza; en verde, los datos y la interfaz.</p>
</div>

```text
Tarea4_3_ModeladoRecorridoGrafos/
├── Program.cs                     # menú | --demo | --pruebas | --dot [ORIGEN [DESTINO]]
├── Grafos/
│   ├── GrafoPonderado.cs          # Vertice, Arista; lista de adyacencia + matriz bajo demanda; validaciones
│   ├── AlgoritmoDijkstra.cs       # Dijkstra O(V²) con traza; variante con montículo; Floyd–Warshall
│   └── ExportadorDot.cs           # Grafo → DOT (Graphviz) con ruta o árbol resaltado
├── Datos/
│   └── RedLogistica.cs            # 10 ciudades, 16 tramos, vías, mapa ASCII, tiempo estimado
├── UI/
│   ├── Consola.cs · VistasGrafo.cs · MenuPrincipal.cs · PruebasGrafo.cs
└── diagramas/                     # .dot y .svg generados por el programa
```

**Decisiones de diseño:**

- No se usa ninguna biblioteca externa de grafos. La traza se modela con *records* inmutables (`PasoDijkstra`, `Relajacion`) que guardan **copias** de `d[]`, `pred[]` y S en cada iteración. Así, la tabla de iteraciones se imprime después sin volver a ejecutar el algoritmo.
- `GrafoPonderado` **valida en la frontera**: rechaza pesos negativos, NaN o infinitos, bucles, aristas duplicadas y vértices inexistentes. Además soporta grafos **dirigidos** (prueba V-15).
- `ExportadorDot` hace que las figuras del reporte se **generen desde el mismo modelo** que usa el algoritmo. Si cambia un dato, el diagrama se regenera sin dibujar nada a mano.

---

## 7. Traza detallada de ejecución

### 7.1 Dijkstra desde Monclova (MCV) hacia todos los destinos

Tabla de iteraciones (salida real del programa). En cada celda, **d/pred** es la distancia tentativa y su predecesor; **\*d** marca el vértice que se **fija** en esa iteración; **✓** indica que ya era definitivo.

| It | Fija | MCV | SAB | PNG | NLD | MTY | SAL | TRC | ZAC | SLP | MAT |
|---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| 0 | — | 0/— | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| 1 | MCV | **\*0** | 115/MCV | ∞ | ∞ | 195/MCV | 190/MCV | 340/MCV | ∞ | ∞ | ∞ |
| 2 | SAB | ✓ | **\*115** | 245/SAB | 340/SAB | 195/MCV | 190/MCV | 340/MCV | ∞ | ∞ | ∞ |
| 3 | SAL | ✓ | ✓ | 245/SAB | 340/SAB | 195/MCV | **\*190** | 340/MCV | 560/SAL | ∞ | 450/SAL |
| 4 | MTY | ✓ | ✓ | 245/SAB | 340/SAB | **\*195** | ✓ | 340/MCV | 560/SAL | ∞ | 450/SAL |
| 5 | PNG | ✓ | ✓ | **\*245** | 340/SAB | ✓ | ✓ | 340/MCV | 560/SAL | ∞ | 450/SAL |
| 6 | NLD | ✓ | ✓ | ✓ | **\*340** | ✓ | ✓ | 340/MCV | 560/SAL | ∞ | 450/SAL |
| 7 | TRC | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **\*340** | 560/SAL | ∞ | 450/SAL |
| 8 | MAT | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | 560/SAL | 640/MAT | **\*450** |
| 9 | ZAC | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **\*560** | 640/MAT | ✓ |
| 10 | SLP | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **\*640** | ✓ |

**Lectura de la traza:**

- **It 3:** al fijar Saltillo se intenta mejorar Monterrey (190 + 85 = 275), pero ya tenía 195 por la Fed. 53 directa: *sin cambio*. Se descubren Matehuala (450) y Zacatecas (560).
- **It 4:** desde Monterrey, la alterna a Matehuala daría 195 + 330 = 525 ≥ 450: *sin cambio*. Por eso la ruta a San Luis Potosí **no** pasa por Monterrey.
- **It 6–7:** NLD y TRC empatan en 340. El desempate por menor índice fija primero NLD (índice 3); el resultado final no depende del desempate.
- **It 9:** desde Zacatecas, el camino 560 + 190 = 750 hacia SLP no mejora el 640 que se obtuvo vía Matehuala.

La bitácora completa de relajaciones de cada iteración aparece en el **Anexo A**.

<div class="figura">
<img src="diagramas/arbol_caminos_minimos_MCV.svg" alt="Árbol de caminos mínimos desde Monclova" width="68%">
<p class="pie">Figura 3. Árbol de caminos mínimos desde Monclova (aristas verdes = pred[v] → v). Cada nodo muestra su d definitiva. Las 9 aristas del árbol conectan los 10 vértices sin ciclos.</p>
</div>

### 7.2 Consulta puntual con parada temprana: Piedras Negras → Zacatecas

Al indicar un destino, el algoritmo termina en cuanto lo **fija**. Para PNG → ZAC se necesitaron **9 de 10 iteraciones**: San Luis Potosí nunca se fijó. Para MCV → SAL bastan 3 (prueba V-13).

| It | Fija | MCV | SAB | PNG | NLD | MTY | SAL | TRC | ZAC | SLP | MAT |
|---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| 0 | — | ∞ | ∞ | 0/— | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| 1 | PNG | ∞ | 130/PNG | **\*0** | 205/PNG | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| 2 | SAB | 245/SAB | **\*130** | ✓ | 205/PNG | ∞ | ∞ | ∞ | ∞ | ∞ | ∞ |
| 3 | NLD | 245/SAB | ✓ | ✓ | **\*205** | 430/NLD | ∞ | ∞ | ∞ | ∞ | ∞ |
| 4 | MCV | **\*245** | ✓ | ✓ | ✓ | 430/NLD | 435/MCV | 585/MCV | ∞ | ∞ | ∞ |
| 5 | MTY | ✓ | ✓ | ✓ | ✓ | **\*430** | 435/MCV | 585/MCV | ∞ | ∞ | 760/MTY |
| 6 | SAL | ✓ | ✓ | ✓ | ✓ | ✓ | **\*435** | 585/MCV | 805/SAL | ∞ | 695/SAL |
| 7 | TRC | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **\*585** | 805/SAL | ∞ | 695/SAL |
| 8 | MAT | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | 805/SAL | 885/MAT | **\*695** |
| 9 | ZAC | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | **\*805** | 885/MAT | ✓ |

**Ruta:** Piedras Negras → Sabinas → Monclova → Saltillo → Zacatecas = 130 + 115 + 190 + 370 = **805 km** (≈ 10 h 03 min).

---

## 8. Resultados de optimización

### 8.1 Rutas óptimas desde el CEDIS Monclova

| Destino | Ruta óptima | km | Tiempo (80 km/h) |
|---|---|---:|---:|
| Sabinas | MCV → SAB | 115 | 1:26 h |
| Saltillo | MCV → SAL | 190 | 2:22 h |
| Monterrey | MCV → MTY | 195 | 2:26 h |
| Piedras Negras | MCV → SAB → PNG | 245 | 3:03 h |
| Nuevo Laredo | MCV → SAB → NLD | 340 | 4:15 h |
| Torreón | MCV → TRC | 340 | 4:15 h |
| Matehuala | MCV → SAL → MAT | 450 | 5:37 h |
| Zacatecas | MCV → SAL → ZAC | 560 | 7:00 h |
| **San Luis Potosí** | **MCV → SAL → MAT → SLP** | **640** | **8:00 h** |

<div class="figura">
<img src="diagramas/ruta_MCV_SLP.svg" alt="Ruta óptima Monclova - San Luis Potosí" width="68%">
<p class="pie">Figura 4. Ruta óptima Monclova → San Luis Potosí (640 km), resaltada sobre la red completa.</p>
</div>

### 8.2 Ahorro frente a rutas alternativas

| Consulta | Ruta óptima (Dijkstra) | km | Alternativa plausible | km | Ahorro |
|---|---|---:|---|---:|---:|
| MCV → SLP | MCV–SAL–MAT–SLP | 640 | MCV–MTY–MAT–SLP | 715 | **75 km (10.5 %)** |
| NLD → TRC | NLD–MTY–SAL–TRC | 585 | NLD–SAB–MCV–TRC | 680 | **95 km (14.0 %)** |
| PNG → ZAC | PNG–SAB–MCV–SAL–ZAC | 805 | PNG–SAB–MCV–TRC–ZAC | 975 | **170 km (17.4 %)** |
| MTY → SLP | MTY–MAT–SLP (alterna Linares) | 520 | MTY–SAL–MAT–SLP | 535 | **15 km (2.8 %)** |

El porcentaje de ahorro se calcula respecto a la alternativa: (alternativa − óptima) / alternativa. Con un rendimiento típico de tractocamión de unos 2.5 km/L de diésel (supuesto ilustrativo), los 170 km ahorrados en PNG → ZAC equivalen a cerca de **68 L de combustible por viaje** y a unas 2 h de manejo.

El caso MTY → SLP muestra el valor del algoritmo frente a la intuición: la ruta "natural" por Saltillo, la capital y nodo de mayor grado, es **15 km más larga** que la alterna por Linares.

### 8.3 Matriz de distancias mínimas (Dijkstra ejecutado desde los 10 orígenes)

| | MCV | SAB | PNG | NLD | MTY | SAL | TRC | ZAC | SLP | MAT | **Excentricidad** | **Suma** |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| **MCV** | 0 | 115 | 245 | 340 | 195 | 190 | 340 | 560 | 640 | 450 | 640 | 3 075 |
| **SAB** | 115 | 0 | 130 | 225 | 310 | 305 | 455 | 675 | 755 | 565 | 755 | 3 535 |
| **PNG** | 245 | 130 | 0 | 205 | 430 | 435 | 585 | 805 | 885 | 695 | 885 | 4 415 |
| **NLD** | 340 | 225 | 205 | 0 | 225 | 310 | 585 | 680 | 745 | 555 | 745 | 3 870 |
| **MTY** | 195 | 310 | 430 | 225 | 0 | 85 | 360 | 455 | 520 | 330 | 520 | 2 910 |
| **SAL** | 190 | 305 | 435 | 310 | 85 | 0 | 275 | 370 | 450 | 260 | **450** | **2 680** |
| **TRC** | 340 | 455 | 585 | 585 | 360 | 275 | 0 | 390 | 580 | 535 | 585 | 4 105 |
| **ZAC** | 560 | 675 | 805 | 680 | 455 | 370 | 390 | 0 | 190 | 380 | 805 | 4 505 |
| **SLP** | 640 | 755 | 885 | 745 | 520 | 450 | 580 | 190 | 0 | 190 | 885 | 4 955 |
| **MAT** | 450 | 565 | 695 | 555 | 330 | 260 | 535 | 380 | 190 | 0 | 695 | 3 960 |

**Análisis de la red:**

- **Diámetro = 885 km** (Piedras Negras ↔ San Luis Potosí): el envío más largo posible.
- **Centro del grafo = Saltillo.** Tiene la menor excentricidad (450 km), es decir, minimiza la distancia al centro más lejano. Además tiene la menor suma de distancias (2 680 km), por lo que también es la **mediana** del grafo.
- **Recomendación logística:** si la empresa abriera un **CEDIS regional**, Saltillo minimizaría tanto el peor tiempo de entrega como el kilometraje total. Monclova, la sede actual, queda en tercer lugar por suma de distancias (3 075 km) y en cuarto por excentricidad (640 km).

---

## 9. Validación

`dotnet run -- --pruebas` ejecuta 15 pruebas, que pasan todas:

| ID | Qué se valida | Resultado |
|---|---|:---:|
| V-01 | \|V\| = 10, \|E\| = 16, Σ grados = 2\|E\|, densidad 0.356 | ✔ |
| V-02 | Lista ↔ matriz equivalentes (32 celdas = 2\|E\|), matriz simétrica | ✔ |
| V-03 … V-06 | Rutas y distancias exactas: MCV→SLP 640, NLD→TRC 585, PNG→ZAC 805, MTY→SLP 520 | ✔ |
| V-07 | Origen = destino: d = 0, ruta de un solo vértice | ✔ |
| V-08 | Dijkstra O(V²) = Dijkstra con montículo binario (100 pares) | ✔ |
| V-09 | Dijkstra = Floyd–Warshall (100 pares) | ✔ |
| V-10 | Simetría d(u,v) = d(v,u) | ✔ |
| V-11 | Cada ruta reconstruida suma exactamente d(s,t) | ✔ |
| V-12 | Condición de Bellman d(v) ≤ d(u) + w(u,v) en todas las aristas | ✔ |
| V-13 | Parada temprana MCV→SAL: 3 iteraciones frente a 10, misma distancia | ✔ |
| V-14 | Vértice aislado: d = ∞, ruta vacía, sin excepción | ✔ |
| V-15 | Rechazo de arista duplicada, bucle, peso negativo y vértice inexistente; dígrafo sin regreso | ✔ |

Salida real:

```text
══════════════════════════════════════════════════════════════
  PRUEBAS DE VALIDACIÓN · GrafoPonderado + AlgoritmoDijkstra
══════════════════════════════════════════════════════════════

[V-01] Modelo: 10 vértices, 16 aristas, no dirigido; suma de grados = 2|E|
   Resultado: |V| = 10, |E| = 16, Σ grados = 32, densidad = 0.356
  ✔ PASA

[V-02] Lista ↔ matriz equivalentes: cada celda finita fuera de la diagonal es una entrada de la lista; matriz simétrica
   Resultado: celdas con arista = 32 = 2·|E|; simétrica = True
  ✔ PASA

[V-03] Ruta óptima MCV → SLP: esperado 640 km por [MCV SAL MAT SLP]
   Resultado: d = 640 km, ruta = [MCV SAL MAT SLP]
  ✔ PASA

[V-04] Ruta óptima NLD → TRC: esperado 585 km por [NLD MTY SAL TRC]
   Resultado: d = 585 km, ruta = [NLD MTY SAL TRC]
  ✔ PASA

[V-05] Ruta óptima PNG → ZAC: esperado 805 km por [PNG SAB MCV SAL ZAC]
   Resultado: d = 805 km, ruta = [PNG SAB MCV SAL ZAC]
  ✔ PASA

[V-06] Ruta óptima MTY → SLP: esperado 520 km por [MTY MAT SLP]
   Resultado: d = 520 km, ruta = [MTY MAT SLP]
  ✔ PASA

[V-07] Origen = destino (SAL → SAL): distancia 0, ruta [SAL], 1 iteración
   Resultado: d = 0, ruta = SAL, iteraciones = 1
  ✔ PASA

[V-08] Dijkstra O(V²) = Dijkstra con montículo binario (PriorityQueue) para los 10 orígenes
   Resultado: 100 pares comparados, coinciden = True
  ✔ PASA

[V-09] Dijkstra desde cada origen = Floyd–Warshall (todos los pares, O(V³))
   Resultado: 100 pares comparados, coinciden = True
  ✔ PASA

[V-10] Simetría d(u,v) = d(v,u) en el grafo no dirigido
   Resultado: simétrica = True
  ✔ PASA

[V-11] Ruta reconstruida válida: inicia en s, termina en t y la suma de sus tramos = d(s,t) (100 pares)
   Resultado: todas válidas = True
  ✔ PASA

[V-12] Optimalidad local: d(v) ≤ d(u) + w(u,v) para toda arista y todo origen (ninguna arista puede relajarse más)
   Resultado: se cumple = True
  ✔ PASA

[V-13] Parada temprana MCV → SAL: misma distancia (190 km) con menos iteraciones que la ejecución completa
   Resultado: completo: 10 iteraciones; con destino: 3 iteraciones; d = 190 km
  ✔ PASA

[V-14] Vértice inalcanzable (CCG sin aristas): d = ∞, ruta vacía, sin excepción
   Resultado: d(MCV, CCG) = ∞, ruta = [], iteraciones = 10 (CCG nunca se fija)
  ✔ PASA

[V-15] Validaciones: arista duplicada, bucle, peso negativo y vértice inexistente rechazados; dígrafo ALM→PLA sin regreso
   Resultado: rechazos = 4/4, |E| sigue en 16; dígrafo: d(ALM,PLA) = 40, d(PLA,ALM) = ∞
  ✔ PASA

  ✔ RESULTADO: 15/15 pruebas aprobadas.
$ echo $?
0
```

### 9.1 Sesión interactiva (entrada redirigida)

Pasos de la sesión:

1. Ruta Nuevo Laredo → Torreón, con traza y parada temprana. El destino se escribió por nombre.
2. Tabla de rutas desde San Luis Potosí.
3. Ruta Monterrey → San Luis Potosí, con un nombre de ciudad inválido de por medio.

```bash
printf '4\nNLD\nTorreón\n6\nSLP\n4\n4\nXYZ\n8\n0\n' | dotnet run
```

```text
(Se omiten las líneas de opciones del menú.)
════════════════════════════════════════════════════════════════════════════════
  TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = 10, |E| = 16
════════════════════════════════════════════════════════════════════════════════
Opción: 4
  0=MCV  1=SAB  2=PNG  3=NLD  4=MTY  5=SAL  6=TRC  7=ZAC  8=SLP  9=MAT
Origen (número, clave o nombre): NLD
  0=MCV  1=SAB  2=PNG  3=NLD  4=MTY  5=SAL  6=TRC  7=ZAC  8=SLP  9=MAT
Destino (número, clave o nombre): Torreón

── Traza de Dijkstra desde NLD (Nuevo Laredo) · relajaciones por iteración ───
  Inicialización: d[NLD] = 0; d[v] = ∞ para v ≠ NLD; pred[v] = —; S = ∅
  It  1: u = NLD (mín. d entre no visitados = 0) → se fija; S = {NLD}
         NLD→SAB (w=225): 0 + 225 = 225 < ∞ ⇒ d[SAB] = 225, pred[SAB] = NLD  ✔
         NLD→PNG (w=205): 0 + 205 = 205 < ∞ ⇒ d[PNG] = 205, pred[PNG] = NLD  ✔
         NLD→MTY (w=225): 0 + 225 = 225 < ∞ ⇒ d[MTY] = 225, pred[MTY] = NLD  ✔
  It  2: u = PNG (mín. d entre no visitados = 205) → se fija; S = {PNG, NLD}
         PNG→SAB (w=130): 205 + 130 = 335 ≥ 225 ⇒ sin cambio
         PNG→NLD (w=205): NLD ya está en S, se omite
  It  3: u = SAB (mín. d entre no visitados = 225) → se fija; S = {SAB, PNG, NLD}
         SAB→MCV (w=115): 225 + 115 = 340 < ∞ ⇒ d[MCV] = 340, pred[MCV] = SAB  ✔
         SAB→PNG (w=130): PNG ya está en S, se omite
         SAB→NLD (w=225): NLD ya está en S, se omite
  It  4: u = MTY (mín. d entre no visitados = 225) → se fija; S = {SAB, PNG, NLD, MTY}
         MTY→MCV (w=195): 225 + 195 = 420 ≥ 340 ⇒ sin cambio
         MTY→NLD (w=225): NLD ya está en S, se omite
         MTY→SAL (w=85): 225 + 85 = 310 < ∞ ⇒ d[SAL] = 310, pred[SAL] = MTY  ✔
         MTY→MAT (w=330): 225 + 330 = 555 < ∞ ⇒ d[MAT] = 555, pred[MAT] = MTY  ✔
  It  5: u = SAL (mín. d entre no visitados = 310) → se fija; S = {SAB, PNG, NLD, MTY, SAL}
         SAL→MCV (w=190): 310 + 190 = 500 ≥ 340 ⇒ sin cambio
         SAL→MTY (w=85): MTY ya está en S, se omite
         SAL→TRC (w=275): 310 + 275 = 585 < ∞ ⇒ d[TRC] = 585, pred[TRC] = SAL  ✔
         SAL→MAT (w=260): 310 + 260 = 570 ≥ 555 ⇒ sin cambio
         SAL→ZAC (w=370): 310 + 370 = 680 < ∞ ⇒ d[ZAC] = 680, pred[ZAC] = SAL  ✔
  It  6: u = MCV (mín. d entre no visitados = 340) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL}
         MCV→SAB (w=115): SAB ya está en S, se omite
         MCV→MTY (w=195): MTY ya está en S, se omite
         MCV→SAL (w=190): SAL ya está en S, se omite
         MCV→TRC (w=340): 340 + 340 = 680 ≥ 585 ⇒ sin cambio
  It  7: u = MAT (mín. d entre no visitados = 555) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, MAT}
         MAT→SAL (w=260): SAL ya está en S, se omite
         MAT→SLP (w=190): 555 + 190 = 745 < ∞ ⇒ d[SLP] = 745, pred[SLP] = MAT  ✔
         MAT→MTY (w=330): MTY ya está en S, se omite
  It  8: u = TRC (mín. d entre no visitados = 585) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, MAT}
         TRC→MCV (w=340): MCV ya está en S, se omite
         TRC→SAL (w=275): SAL ya está en S, se omite
         TRC→ZAC (w=390): 585 + 390 = 975 ≥ 680 ⇒ sin cambio
  ℹ Parada temprana: el destino ya tiene distancia definitiva; no hace falta fijar el resto.

── Tabla de iteraciones  (d/pred = tentativa · *d = se fija en esa iteración · ✓ = ya definitivo) ───
  It │ Fija │   MCV      SAB      PNG      NLD      MTY      SAL      TRC      ZAC      SLP      MAT   
  ───┼──────┼──────────────────────────────────────────────────────────────────────────────────────────
   0 │  —   │    ∞        ∞        ∞       0/—       ∞        ∞        ∞        ∞        ∞        ∞    
   1 │ NLD  │    ∞     225/NLD  205/NLD    *0     225/NLD     ∞        ∞        ∞        ∞        ∞    
   2 │ PNG  │    ∞     225/NLD   *205       ✓     225/NLD     ∞        ∞        ∞        ∞        ∞    
   3 │ SAB  │ 340/SAB   *225       ✓        ✓     225/NLD     ∞        ∞        ∞        ∞        ∞    
   4 │ MTY  │ 340/SAB     ✓        ✓        ✓      *225    310/MTY     ∞        ∞        ∞     555/MTY 
   5 │ SAL  │ 340/SAB     ✓        ✓        ✓        ✓      *310    585/SAL  680/SAL     ∞     555/MTY 
   6 │ MCV  │  *340       ✓        ✓        ✓        ✓        ✓     585/SAL  680/SAL     ∞     555/MTY 
   7 │ MAT  │    ✓        ✓        ✓        ✓        ✓        ✓     585/SAL  680/SAL  745/MAT   *555   
   8 │ TRC  │    ✓        ✓        ✓        ✓        ✓        ✓      *585    680/SAL  745/MAT     ✓    

── Ruta óptima NLD → TRC ───────────────────────────────────
  Nuevo Laredo → Monterrey → Saltillo → Torreón
  ┌────────────┬────────┬───────────┬──────────────────────────────────────────┐
  │ Tramo      │   km   │ Acumulado │ Vía                                      │
  ├────────────┼────────┼───────────┼──────────────────────────────────────────┤
  │ NLD → MTY  │    225 │       225 │ Fed. 85D                                 │
  │ MTY → SAL  │     85 │       310 │ Fed. 40D                                 │
  │ SAL → TRC  │    275 │       585 │ Fed. 40D                                 │
  └────────────┴────────┴───────────┴──────────────────────────────────────────┘
  ✔ Distancia mínima: 585 km · 3 tramo(s) · tiempo estimado 7:18 h a 80 km/h · 8 iteración(es) (parada temprana)

════════════════════════════════════════════════════════════════════════════════
  TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = 10, |E| = 16
════════════════════════════════════════════════════════════════════════════════
Opción: 6
  0=MCV  1=SAB  2=PNG  3=NLD  4=MTY  5=SAL  6=TRC  7=ZAC  8=SLP  9=MAT
Origen (número, clave o nombre): SLP

── Rutas óptimas desde San Luis Potosí hacia todos los centros ───
  ┌─────────────────┬────────┬─────────┬──────┬──────────────────────────────────────┐
  │ Destino         │  km    │ Tiempo  │ Pred │ Ruta                                 │
  ├─────────────────┼────────┼─────────┼──────┼──────────────────────────────────────┤
  │ San Luis Potosí │      0 │  0:00 h │ —    │ SLP                                  │
  │ Zacatecas       │    190 │  2:22 h │ SLP  │ SLP→ZAC                              │
  │ Matehuala       │    190 │  2:22 h │ SLP  │ SLP→MAT                              │
  │ Saltillo        │    450 │  5:37 h │ MAT  │ SLP→MAT→SAL                          │
  │ Monterrey       │    520 │  6:30 h │ MAT  │ SLP→MAT→MTY                          │
  │ Torreón         │    580 │  7:15 h │ ZAC  │ SLP→ZAC→TRC                          │
  │ Monclova        │    640 │  8:00 h │ SAL  │ SLP→MAT→SAL→MCV                      │
  │ Nuevo Laredo    │    745 │  9:18 h │ MTY  │ SLP→MAT→MTY→NLD                      │
  │ Sabinas         │    755 │  9:26 h │ MCV  │ SLP→MAT→SAL→MCV→SAB                  │
  │ Piedras Negras  │    885 │ 11:03 h │ SAB  │ SLP→MAT→SAL→MCV→SAB→PNG              │
  └─────────────────┴────────┴─────────┴──────┴──────────────────────────────────────┘

════════════════════════════════════════════════════════════════════════════════
  TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = 10, |E| = 16
════════════════════════════════════════════════════════════════════════════════
Opción: 4
  0=MCV  1=SAB  2=PNG  3=NLD  4=MTY  5=SAL  6=TRC  7=ZAC  8=SLP  9=MAT
Origen (número, clave o nombre): 4
  0=MCV  1=SAB  2=PNG  3=NLD  4=MTY  5=SAL  6=TRC  7=ZAC  8=SLP  9=MAT
Destino (número, clave o nombre): XYZ
  ✘ No existe la ciudad 'XYZ'.
Destino (número, clave o nombre): 8

── Traza de Dijkstra desde MTY (Monterrey) · relajaciones por iteración ───
  Inicialización: d[MTY] = 0; d[v] = ∞ para v ≠ MTY; pred[v] = —; S = ∅
  It  1: u = MTY (mín. d entre no visitados = 0) → se fija; S = {MTY}
         MTY→MCV (w=195): 0 + 195 = 195 < ∞ ⇒ d[MCV] = 195, pred[MCV] = MTY  ✔
         MTY→NLD (w=225): 0 + 225 = 225 < ∞ ⇒ d[NLD] = 225, pred[NLD] = MTY  ✔
         MTY→SAL (w=85): 0 + 85 = 85 < ∞ ⇒ d[SAL] = 85, pred[SAL] = MTY  ✔
         MTY→MAT (w=330): 0 + 330 = 330 < ∞ ⇒ d[MAT] = 330, pred[MAT] = MTY  ✔
  It  2: u = SAL (mín. d entre no visitados = 85) → se fija; S = {MTY, SAL}
         SAL→MCV (w=190): 85 + 190 = 275 ≥ 195 ⇒ sin cambio
         SAL→MTY (w=85): MTY ya está en S, se omite
         SAL→TRC (w=275): 85 + 275 = 360 < ∞ ⇒ d[TRC] = 360, pred[TRC] = SAL  ✔
         SAL→MAT (w=260): 85 + 260 = 345 ≥ 330 ⇒ sin cambio
         SAL→ZAC (w=370): 85 + 370 = 455 < ∞ ⇒ d[ZAC] = 455, pred[ZAC] = SAL  ✔
  It  3: u = MCV (mín. d entre no visitados = 195) → se fija; S = {MCV, MTY, SAL}
         MCV→SAB (w=115): 195 + 115 = 310 < ∞ ⇒ d[SAB] = 310, pred[SAB] = MCV  ✔
         MCV→MTY (w=195): MTY ya está en S, se omite
         MCV→SAL (w=190): SAL ya está en S, se omite
         MCV→TRC (w=340): 195 + 340 = 535 ≥ 360 ⇒ sin cambio
  It  4: u = NLD (mín. d entre no visitados = 225) → se fija; S = {MCV, NLD, MTY, SAL}
         NLD→SAB (w=225): 225 + 225 = 450 ≥ 310 ⇒ sin cambio
         NLD→PNG (w=205): 225 + 205 = 430 < ∞ ⇒ d[PNG] = 430, pred[PNG] = NLD  ✔
         NLD→MTY (w=225): MTY ya está en S, se omite
  It  5: u = SAB (mín. d entre no visitados = 310) → se fija; S = {MCV, SAB, NLD, MTY, SAL}
         SAB→MCV (w=115): MCV ya está en S, se omite
         SAB→PNG (w=130): 310 + 130 = 440 ≥ 430 ⇒ sin cambio
         SAB→NLD (w=225): NLD ya está en S, se omite
  It  6: u = MAT (mín. d entre no visitados = 330) → se fija; S = {MCV, SAB, NLD, MTY, SAL, MAT}
         MAT→SAL (w=260): SAL ya está en S, se omite
         MAT→SLP (w=190): 330 + 190 = 520 < ∞ ⇒ d[SLP] = 520, pred[SLP] = MAT  ✔
         MAT→MTY (w=330): MTY ya está en S, se omite
  It  7: u = TRC (mín. d entre no visitados = 360) → se fija; S = {MCV, SAB, NLD, MTY, SAL, TRC, MAT}
         TRC→MCV (w=340): MCV ya está en S, se omite
         TRC→SAL (w=275): SAL ya está en S, se omite
         TRC→ZAC (w=390): 360 + 390 = 750 ≥ 455 ⇒ sin cambio
  It  8: u = PNG (mín. d entre no visitados = 430) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, MAT}
         PNG→SAB (w=130): SAB ya está en S, se omite
         PNG→NLD (w=205): NLD ya está en S, se omite
  It  9: u = ZAC (mín. d entre no visitados = 455) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, ZAC, MAT}
         ZAC→SAL (w=370): SAL ya está en S, se omite
         ZAC→TRC (w=390): TRC ya está en S, se omite
         ZAC→SLP (w=190): 455 + 190 = 645 ≥ 520 ⇒ sin cambio
  It 10: u = SLP (mín. d entre no visitados = 520) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, ZAC, SLP, MAT}
         SLP→MAT (w=190): MAT ya está en S, se omite
         SLP→ZAC (w=190): ZAC ya está en S, se omite

── Tabla de iteraciones  (d/pred = tentativa · *d = se fija en esa iteración · ✓ = ya definitivo) ───
  It │ Fija │   MCV      SAB      PNG      NLD      MTY      SAL      TRC      ZAC      SLP      MAT   
  ───┼──────┼──────────────────────────────────────────────────────────────────────────────────────────
   0 │  —   │    ∞        ∞        ∞        ∞       0/—       ∞        ∞        ∞        ∞        ∞    
   1 │ MTY  │ 195/MTY     ∞        ∞     225/MTY    *0     85/MTY      ∞        ∞        ∞     330/MTY 
   2 │ SAL  │ 195/MTY     ∞        ∞     225/MTY     ✓       *85    360/SAL  455/SAL     ∞     330/MTY 
   3 │ MCV  │  *195    310/MCV     ∞     225/MTY     ✓        ✓     360/SAL  455/SAL     ∞     330/MTY 
   4 │ NLD  │    ✓     310/MCV  430/NLD   *225       ✓        ✓     360/SAL  455/SAL     ∞     330/MTY 
   5 │ SAB  │    ✓      *310    430/NLD     ✓        ✓        ✓     360/SAL  455/SAL     ∞     330/MTY 
   6 │ MAT  │    ✓        ✓     430/NLD     ✓        ✓        ✓     360/SAL  455/SAL  520/MAT   *330   
   7 │ TRC  │    ✓        ✓     430/NLD     ✓        ✓        ✓      *360    455/SAL  520/MAT     ✓    
   8 │ PNG  │    ✓        ✓      *430       ✓        ✓        ✓        ✓     455/SAL  520/MAT     ✓    
   9 │ ZAC  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓      *455    520/MAT     ✓    
  10 │ SLP  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓        ✓      *520       ✓    

── Ruta óptima MTY → SLP ───────────────────────────────────
  Monterrey → Matehuala → San Luis Potosí
  ┌────────────┬────────┬───────────┬──────────────────────────────────────────┐
  │ Tramo      │   km   │ Acumulado │ Vía                                      │
  ├────────────┼────────┼───────────┼──────────────────────────────────────────┤
  │ MTY → MAT  │    330 │       330 │ Fed. 85 / 58 / 61 vía Linares (alterna)  │
  │ MAT → SLP  │    190 │       520 │ Fed. 57                                  │
  └────────────┴────────┴───────────┴──────────────────────────────────────────┘
  ✔ Distancia mínima: 520 km · 2 tramo(s) · tiempo estimado 6:30 h a 80 km/h · 10 iteración(es)

════════════════════════════════════════════════════════════════════════════════
  TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = 10, |E| = 16
════════════════════════════════════════════════════════════════════════════════
Opción: 0
Fin del programa.
```

---

## 10. Conclusiones

1. Modelar la red como un **grafo ponderado disperso** con **lista de adyacencia** fue adecuado: espacio O(V + E) y recorrido de vecinos proporcional al grado, que es justo lo que necesita Dijkstra. La **matriz de adyacencia** equivalente se genera bajo demanda para visualización y para Floyd–Warshall.
2. **Dijkstra** resolvió el problema de una fuente con la garantía de optimalidad que dan los pesos no negativos. La **traza** (tabla de iteraciones y bitácora de relajaciones) hace auditable cada decisión. Por ejemplo, se ve por qué la ruta a San Luis Potosí evita Monterrey (iteración 4).
3. La corrección se verificó con **tres métodos independientes**: Dijkstra con arreglo, Dijkstra con montículo y Floyd–Warshall. También se comprobaron las condiciones de optimalidad de Bellman sobre todas las aristas.
4. Los resultados aportan valor práctico: ahorros de **hasta 17 %** frente a rutas alternativas razonables, y la identificación de **Saltillo como centro y mediana** de la red, un candidato natural para un CEDIS regional.
5. **Trabajo futuro:**
   - Pesos multicriterio: tiempo, casetas, consumo.
   - Restricciones de horario.
   - Dijkstra con montículo o A\* con heurística geográfica para redes de miles de nodos.
   - Problema del agente viajero (TSP) para rutas con múltiples entregas.

---

## Anexo A: salida completa de la demostración

`dotnet run -- --demo` (Fedora Linux 44, .NET 10.0.11):

```text
═════════════════════════════════════════════════════════════════════════════
  SISTEMA DE OPTIMIZACIÓN DE RUTAS DE DISTRIBUCIÓN LOGÍSTICA · Demostración
═════════════════════════════════════════════════════════════════════════════

── Topología de la red de distribución (distancias en km, norte arriba) ───
                             ┌────────────────────┐
                             │ PIEDRAS NEGRAS PNG │
                             └──┬──────────────┬──┘
                            130 │              │ 205
                    ┌───────────┴─┐        ┌───┴──────────────┐
                    │ SABINAS SAB ├──225───┤ NUEVO LAREDO NLD │
                    └──────┬──────┘        └────────┬─────────┘
                       115 │                        │ 225
┌─────────────┐     ┌──────┴───────┐       ┌────────┴──────┐
│ TORREÓN TRC ├─340─┤ MONCLOVA MCV ├──195──┤ MONTERREY MTY │
└──┬───────┬──┘     └──────┬───────┘       └──┬─────────┬──┘
   │       │           190 │                  │ 85      │
   │       │        ┌──────┴───────┐          │         │
   │       └──275───┤ SALTILLO SAL ├──────────┘         │ 330
   │ 390            └──┬────────┬──┘                    │
   │               370 │        │ 260                   │
┌──┴────────────┐      │    ┌───┴───────────┐           │
│ ZACATECAS ZAC ├──────┘    │ MATEHUALA MAT ├───────────┘
└──────┬────────┘           └───────┬───────┘
   190 │                            │ 190
       │    ┌─────────────────────┐ │
       └────┤ SAN LUIS POTOSÍ SLP ├─┘
            └─────────────────────┘

  G = (V, E, w)  ·  |V| = 10  ·  |E| = 16  ·  no dirigido, ponderado (km)  ·  densidad = 0.356 (disperso)
  Grados: MCV=4  SAB=3  PNG=2  NLD=3  MTY=4  SAL=5  TRC=3  ZAC=3  SLP=2  MAT=3
  Kilómetros totales de la red: 3715 km  ·  suma de grados = 32 = 2|E|

── Lista de adyacencia · espacio O(V + E) = 10 cabeceras + 32 entradas ───
   0 MCV Monclova        │ → [SAB, 115] → [MTY, 195] → [SAL, 190] → [TRC, 340] → null
   1 SAB Sabinas         │ → [MCV, 115] → [PNG, 130] → [NLD, 225] → null
   2 PNG Piedras Negras  │ → [SAB, 130] → [NLD, 205] → null
   3 NLD Nuevo Laredo    │ → [SAB, 225] → [PNG, 205] → [MTY, 225] → null
   4 MTY Monterrey       │ → [MCV, 195] → [NLD, 225] → [SAL, 85] → [MAT, 330] → null
   5 SAL Saltillo        │ → [MCV, 190] → [MTY, 85] → [TRC, 275] → [MAT, 260] → [ZAC, 370] → null
   6 TRC Torreón         │ → [MCV, 340] → [SAL, 275] → [ZAC, 390] → null
   7 ZAC Zacatecas       │ → [SAL, 370] → [TRC, 390] → [SLP, 190] → null
   8 SLP San Luis Potosí │ → [MAT, 190] → [ZAC, 190] → null
   9 MAT Matehuala       │ → [SAL, 260] → [SLP, 190] → [MTY, 330] → null

── Matriz de adyacencia 10×10 · espacio O(V²) = 100 celdas, 32 con arista (32.0 %) ───
           MCV   SAB   PNG   NLD   MTY   SAL   TRC   ZAC   SLP   MAT
       ┌─────────────────────────────────────────────────────────────
   MCV │     0   115     ∞     ∞   195   190   340     ∞     ∞     ∞
   SAB │   115     0   130   225     ∞     ∞     ∞     ∞     ∞     ∞
   PNG │     ∞   130     0   205     ∞     ∞     ∞     ∞     ∞     ∞
   NLD │     ∞   225   205     0   225     ∞     ∞     ∞     ∞     ∞
   MTY │   195     ∞     ∞   225     0    85     ∞     ∞     ∞   330
   SAL │   190     ∞     ∞     ∞    85     0   275   370     ∞   260
   TRC │   340     ∞     ∞     ∞     ∞   275     0   390     ∞     ∞
   ZAC │     ∞     ∞     ∞     ∞     ∞   370   390     0   190     ∞
   SLP │     ∞     ∞     ∞     ∞     ∞     ∞     ∞   190     0   190
   MAT │     ∞     ∞     ∞     ∞   330   260     ∞     ∞   190     0
  Simétrica (grafo no dirigido): True

── Traza de Dijkstra desde MCV (Monclova) · relajaciones por iteración ───
  Inicialización: d[MCV] = 0; d[v] = ∞ para v ≠ MCV; pred[v] = —; S = ∅
  It  1: u = MCV (mín. d entre no visitados = 0) → se fija; S = {MCV}
         MCV→SAB (w=115): 0 + 115 = 115 < ∞ ⇒ d[SAB] = 115, pred[SAB] = MCV  ✔
         MCV→MTY (w=195): 0 + 195 = 195 < ∞ ⇒ d[MTY] = 195, pred[MTY] = MCV  ✔
         MCV→SAL (w=190): 0 + 190 = 190 < ∞ ⇒ d[SAL] = 190, pred[SAL] = MCV  ✔
         MCV→TRC (w=340): 0 + 340 = 340 < ∞ ⇒ d[TRC] = 340, pred[TRC] = MCV  ✔
  It  2: u = SAB (mín. d entre no visitados = 115) → se fija; S = {MCV, SAB}
         SAB→MCV (w=115): MCV ya está en S, se omite
         SAB→PNG (w=130): 115 + 130 = 245 < ∞ ⇒ d[PNG] = 245, pred[PNG] = SAB  ✔
         SAB→NLD (w=225): 115 + 225 = 340 < ∞ ⇒ d[NLD] = 340, pred[NLD] = SAB  ✔
  It  3: u = SAL (mín. d entre no visitados = 190) → se fija; S = {MCV, SAB, SAL}
         SAL→MCV (w=190): MCV ya está en S, se omite
         SAL→MTY (w=85): 190 + 85 = 275 ≥ 195 ⇒ sin cambio
         SAL→TRC (w=275): 190 + 275 = 465 ≥ 340 ⇒ sin cambio
         SAL→MAT (w=260): 190 + 260 = 450 < ∞ ⇒ d[MAT] = 450, pred[MAT] = SAL  ✔
         SAL→ZAC (w=370): 190 + 370 = 560 < ∞ ⇒ d[ZAC] = 560, pred[ZAC] = SAL  ✔
  It  4: u = MTY (mín. d entre no visitados = 195) → se fija; S = {MCV, SAB, MTY, SAL}
         MTY→MCV (w=195): MCV ya está en S, se omite
         MTY→NLD (w=225): 195 + 225 = 420 ≥ 340 ⇒ sin cambio
         MTY→SAL (w=85): SAL ya está en S, se omite
         MTY→MAT (w=330): 195 + 330 = 525 ≥ 450 ⇒ sin cambio
  It  5: u = PNG (mín. d entre no visitados = 245) → se fija; S = {MCV, SAB, PNG, MTY, SAL}
         PNG→SAB (w=130): SAB ya está en S, se omite
         PNG→NLD (w=205): 245 + 205 = 450 ≥ 340 ⇒ sin cambio
  It  6: u = NLD (mín. d entre no visitados = 340) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL}
         NLD→SAB (w=225): SAB ya está en S, se omite
         NLD→PNG (w=205): PNG ya está en S, se omite
         NLD→MTY (w=225): MTY ya está en S, se omite
  It  7: u = TRC (mín. d entre no visitados = 340) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC}
         TRC→MCV (w=340): MCV ya está en S, se omite
         TRC→SAL (w=275): SAL ya está en S, se omite
         TRC→ZAC (w=390): 340 + 390 = 730 ≥ 560 ⇒ sin cambio
  It  8: u = MAT (mín. d entre no visitados = 450) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, MAT}
         MAT→SAL (w=260): SAL ya está en S, se omite
         MAT→SLP (w=190): 450 + 190 = 640 < ∞ ⇒ d[SLP] = 640, pred[SLP] = MAT  ✔
         MAT→MTY (w=330): MTY ya está en S, se omite
  It  9: u = ZAC (mín. d entre no visitados = 560) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, ZAC, MAT}
         ZAC→SAL (w=370): SAL ya está en S, se omite
         ZAC→TRC (w=390): TRC ya está en S, se omite
         ZAC→SLP (w=190): 560 + 190 = 750 ≥ 640 ⇒ sin cambio
  It 10: u = SLP (mín. d entre no visitados = 640) → se fija; S = {MCV, SAB, PNG, NLD, MTY, SAL, TRC, ZAC, SLP, MAT}
         SLP→MAT (w=190): MAT ya está en S, se omite
         SLP→ZAC (w=190): ZAC ya está en S, se omite

── Tabla de iteraciones  (d/pred = tentativa · *d = se fija en esa iteración · ✓ = ya definitivo) ───
  It │ Fija │   MCV      SAB      PNG      NLD      MTY      SAL      TRC      ZAC      SLP      MAT   
  ───┼──────┼──────────────────────────────────────────────────────────────────────────────────────────
   0 │  —   │   0/—       ∞        ∞        ∞        ∞        ∞        ∞        ∞        ∞        ∞    
   1 │ MCV  │   *0     115/MCV     ∞        ∞     195/MCV  190/MCV  340/MCV     ∞        ∞        ∞    
   2 │ SAB  │    ✓      *115    245/SAB  340/SAB  195/MCV  190/MCV  340/MCV     ∞        ∞        ∞    
   3 │ SAL  │    ✓        ✓     245/SAB  340/SAB  195/MCV   *190    340/MCV  560/SAL     ∞     450/SAL 
   4 │ MTY  │    ✓        ✓     245/SAB  340/SAB   *195       ✓     340/MCV  560/SAL     ∞     450/SAL 
   5 │ PNG  │    ✓        ✓      *245    340/SAB     ✓        ✓     340/MCV  560/SAL     ∞     450/SAL 
   6 │ NLD  │    ✓        ✓        ✓      *340       ✓        ✓     340/MCV  560/SAL     ∞     450/SAL 
   7 │ TRC  │    ✓        ✓        ✓        ✓        ✓        ✓      *340    560/SAL     ∞     450/SAL 
   8 │ MAT  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓     560/SAL  640/MAT   *450   
   9 │ ZAC  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓      *560    640/MAT     ✓    
  10 │ SLP  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓        ✓      *640       ✓    

── Rutas óptimas desde Monclova hacia todos los centros ────
  ┌─────────────────┬────────┬─────────┬──────┬──────────────────────────────────────┐
  │ Destino         │  km    │ Tiempo  │ Pred │ Ruta                                 │
  ├─────────────────┼────────┼─────────┼──────┼──────────────────────────────────────┤
  │ Monclova        │      0 │  0:00 h │ —    │ MCV                                  │
  │ Sabinas         │    115 │  1:26 h │ MCV  │ MCV→SAB                              │
  │ Saltillo        │    190 │  2:22 h │ MCV  │ MCV→SAL                              │
  │ Monterrey       │    195 │  2:26 h │ MCV  │ MCV→MTY                              │
  │ Piedras Negras  │    245 │  3:03 h │ SAB  │ MCV→SAB→PNG                          │
  │ Nuevo Laredo    │    340 │  4:15 h │ SAB  │ MCV→SAB→NLD                          │
  │ Torreón         │    340 │  4:15 h │ MCV  │ MCV→TRC                              │
  │ Matehuala       │    450 │  5:37 h │ SAL  │ MCV→SAL→MAT                          │
  │ Zacatecas       │    560 │  7:00 h │ SAL  │ MCV→SAL→ZAC                          │
  │ San Luis Potosí │    640 │  8:00 h │ MAT  │ MCV→SAL→MAT→SLP                      │
  └─────────────────┴────────┴─────────┴──────┴──────────────────────────────────────┘

── Ruta óptima MCV → SLP ───────────────────────────────────
  Monclova → Saltillo → Matehuala → San Luis Potosí
  ┌────────────┬────────┬───────────┬──────────────────────────────────────────┐
  │ Tramo      │   km   │ Acumulado │ Vía                                      │
  ├────────────┼────────┼───────────┼──────────────────────────────────────────┤
  │ MCV → SAL  │    190 │       190 │ Fed. 57                                  │
  │ SAL → MAT  │    260 │       450 │ Fed. 57                                  │
  │ MAT → SLP  │    190 │       640 │ Fed. 57                                  │
  └────────────┴────────┴───────────┴──────────────────────────────────────────┘
  ✔ Distancia mínima: 640 km · 3 tramo(s) · tiempo estimado 8:00 h a 80 km/h · 10 iteración(es)

═════════════════════════════════════════════════════════════════════
  CONSULTA PUNTUAL CON PARADA TEMPRANA · Piedras Negras → Zacatecas
═════════════════════════════════════════════════════════════════════

── Tabla de iteraciones  (d/pred = tentativa · *d = se fija en esa iteración · ✓ = ya definitivo) ───
  It │ Fija │   MCV      SAB      PNG      NLD      MTY      SAL      TRC      ZAC      SLP      MAT   
  ───┼──────┼──────────────────────────────────────────────────────────────────────────────────────────
   0 │  —   │    ∞        ∞       0/—       ∞        ∞        ∞        ∞        ∞        ∞        ∞    
   1 │ PNG  │    ∞     130/PNG    *0     205/PNG     ∞        ∞        ∞        ∞        ∞        ∞    
   2 │ SAB  │ 245/SAB   *130       ✓     205/PNG     ∞        ∞        ∞        ∞        ∞        ∞    
   3 │ NLD  │ 245/SAB     ✓        ✓      *205    430/NLD     ∞        ∞        ∞        ∞        ∞    
   4 │ MCV  │  *245       ✓        ✓        ✓     430/NLD  435/MCV  585/MCV     ∞        ∞        ∞    
   5 │ MTY  │    ✓        ✓        ✓        ✓      *430    435/MCV  585/MCV     ∞        ∞     760/MTY 
   6 │ SAL  │    ✓        ✓        ✓        ✓        ✓      *435    585/MCV  805/SAL     ∞     695/SAL 
   7 │ TRC  │    ✓        ✓        ✓        ✓        ✓        ✓      *585    805/SAL     ∞     695/SAL 
   8 │ MAT  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓     805/SAL  885/MAT   *695   
   9 │ ZAC  │    ✓        ✓        ✓        ✓        ✓        ✓        ✓      *805    885/MAT     ✓    

── Ruta óptima PNG → ZAC ───────────────────────────────────
  Piedras Negras → Sabinas → Monclova → Saltillo → Zacatecas
  ┌────────────┬────────┬───────────┬──────────────────────────────────────────┐
  │ Tramo      │   km   │ Acumulado │ Vía                                      │
  ├────────────┼────────┼───────────┼──────────────────────────────────────────┤
  │ PNG → SAB  │    130 │       130 │ Fed. 57                                  │
  │ SAB → MCV  │    115 │       245 │ Fed. 57                                  │
  │ MCV → SAL  │    190 │       435 │ Fed. 57                                  │
  │ SAL → ZAC  │    370 │       805 │ Fed. 54                                  │
  └────────────┴────────┴───────────┴──────────────────────────────────────────┘
  ✔ Distancia mínima: 805 km · 4 tramo(s) · tiempo estimado 10:03 h a 80 km/h · 9 iteración(es) (parada temprana)

── Matriz de distancias mínimas (km) · Dijkstra ejecutado desde los 10 orígenes ───
           MCV   SAB   PNG   NLD   MTY   SAL   TRC   ZAC   SLP   MAT
       ┌─────────────────────────────────────────────────────────────
   MCV │     0   115   245   340   195   190   340   560   640   450
   SAB │   115     0   130   225   310   305   455   675   755   565
   PNG │   245   130     0   205   430   435   585   805   885   695
   NLD │   340   225   205     0   225   310   585   680   745   555
   MTY │   195   310   430   225     0    85   360   455   520   330
   SAL │   190   305   435   310    85     0   275   370   450   260
   TRC │   340   455   585   585   360   275     0   390   580   535
   ZAC │   560   675   805   680   455   370   390     0   190   380
   SLP │   640   755   885   745   520   450   580   190     0   190
   MAT │   450   565   695   555   330   260   535   380   190     0
```
