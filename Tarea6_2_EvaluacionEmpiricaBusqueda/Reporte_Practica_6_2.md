<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 6: <b>Métodos de Búsqueda</b></p>
<h1>Práctica 6.2 — Evaluación empírica de métodos de búsqueda</h1>
<p class="sub">Secuencial (estándar y centinela) · Binaria · Tablas hash propias (encadenamiento, doble dispersión, sondeo lineal)<br>Experimento instrumentado · TUI con Spectre.Console · Dashboard web · C# / .NET 10</p>
<table>
<tr><td>Alumno</td><td>Oscar Uriel Campos Soria</td></tr>
<tr><td>Número de control</td><td>I22050324</td></tr>
<tr><td>Carrera</td><td>INFORMATICA</td></tr>
<tr><td>Grupo</td><td>9 semestre</td></tr>
<tr><td>Docente</td><td>Ruben Miguel Riojas Rodriguez</td></tr>
<tr><td>Entorno</td><td>Fedora Linux 44 · .NET SDK 10.0.400 · C# 14 · AMD Ryzen 5 3450U</td></tr>
<tr><td>Fecha</td><td>8 de diciembre de 2026</td></tr>
</table>
</div>

# Reporte de la Práctica 6.2

## Índice

1. [Objetivo y alcance](#1-objetivo-y-alcance)
2. [Arquitectura del sistema](#2-arquitectura-del-sistema)
3. [Funciones hash y manejo de colisiones implementados](#3-funciones-hash-y-manejo-de-colisiones-implementados)
4. [Instrumentación y diseño del experimento](#4-instrumentación-y-diseño-del-experimento)
5. [Pruebas](#5-pruebas)
6. [Resultados empíricos](#6-resultados-empíricos)
7. [Gráficas](#7-gráficas)
8. [Conclusiones empíricas: teoría (Tarea 6.1) frente a mediciones](#8-conclusiones-empíricas-teoría-tarea-61-frente-a-mediciones)
9. [Anexos](#anexo-a-salida-del-experimento-completo)

---

## 1. Objetivo y alcance

El objetivo es implementar **desde cero** en C# los métodos de búsqueda de la Tarea 6.1 y diseñar un **experimento empírico** reproducible que mida comparaciones, iteraciones o sondas y tiempos. Los resultados se contrastan con las fórmulas teóricas.

**Restricción cumplida:** no se usa `Array.BinarySearch`, `Dictionary<TKey,TValue>` ni `HashSet<T>` como motor de búsqueda. Las tablas hash son genéricas y propias: `TablaHashEncadenamiento<TClave,TValor>` y `TablaHashDireccionamientoAbierto<TClave,TValor>`. Las colecciones de .NET aparecen solo en dos lugares:

- como **oráculo** dentro de las pruebas unitarias;
- para preparar datos: `Array.Sort` para descartar claves duplicadas al generar el conjunto y para el ordenamiento previo de la binaria, cuyo costo se **mide y reporta**.

| Requisito | Implementación |
|---|---|
| `ResultadoBusqueda` con `Encontrado`, `IndiceOCuba`, comparaciones, iteraciones/sondas y tiempo | `record struct` con además `ComparacionesLimite` (control `i < n`) y `Ticks` |
| `BusquedaSecuencial`: estándar y con centinela | Además, la variante con corte anticipado para datos ordenados |
| `BusquedaBinaria` iterativa con costo del ordenamiento previo | Además: recursiva, `lower_bound`/`upper_bound`, conteo en rango y `PuntoMedio` seguro |
| `TablaHashEncadenamiento` con listas enlazadas propias | `NodoHash<TClave,TValor>`, dispersión modular/polinómica, colisiones al insertar, comparaciones al buscar y *rehashing* |
| `TablaHashDireccionamientoAbierto` con doble dispersión o sondeo lineal | Estados `Vacia`/`Ocupada`/`Borrada` (lápida), sondas exactas y *rehashing* que limpia lápidas |
| Experimento: N = 1 000, 10 000, 50 000 y 100 000 · K = 1 000 · exitosas y fallidas · α = 0.25 a 0.90 | `Experimento/ExperimentoBusqueda.cs` |
| Exportación CSV/JSON | `resultados/resultados_busqueda.csv` y `.json` |
| TUI (Spectre.Console) y dashboard en `localhost:5066` | `UI/` y `Web/` |
| Pruebas unitarias | Proyecto **xUnit** `Pruebas/` (52 pruebas) + verificación integrada `--pruebas` (48 verificaciones) |

---

## 2. Arquitectura del sistema

<div class="hoja-h">
<h3>Diagrama de clases (Graphviz)</h3>
<img src="diagramas/clases_busqueda.svg" alt="Diagrama de clases">
<p class="pie">Figura 1. En verde, la interfaz (TUI y web); en azul, el experimento y las búsquedas; en morado, las tablas hash y las funciones de dispersión; en gris, los datos. Las flechas con punta hueca indican implementación de interfaz.</p>
</div>

```text
Tarea6_2_EvaluacionEmpiricaBusqueda/
├── Program.cs                               # TUI | --experimento | --web | --pruebas | --paso-a-paso | --demo-hash | --fichas
├── Algoritmos/
│   ├── ResultadoBusqueda.cs                 # ResultadoBusqueda, PasoBusqueda
│   ├── BusquedaSecuencial.cs                # Estandar, ConCentinela, OrdenadaConCorte
│   ├── BusquedaBinaria.cs                   # Iterativa, Recursiva, LimiteInferior/Superior, PuntoMedio
│   ├── FuncionesHash.cs                     # división, multiplicación, plegamiento, mitad del cuadrado, polinómica; primos
│   ├── ITablaHash.cs                        # interfaz común + ResultadoInsercion + CeldaVisible
│   ├── TablaHashEncadenamiento.cs           # NodoHash + encadenamiento separado
│   └── TablaHashDireccionamientoAbierto.cs  # EstadoCelda, EstrategiaSondeo, lápidas
├── Experimento/  Modelos · GeneradorClaves · Catalogo (adaptadores IBuscador + teoría) · ExperimentoBusqueda · Exportador · VerificacionRapida
├── UI/           AplicacionTui.cs · VistaResultados.cs                 (Spectre.Console 0.57.2)
├── Web/          ServidorDashboard.cs · wwwroot/index.html            (HttpListener, puerto 5066)
├── Pruebas/      proyecto xUnit (BusquedasTests, HashTests, ExperimentoTests)
├── resultados/   resultados_busqueda.csv / .json
└── diagramas/    clases_busqueda + 4 gráficas SVG (matplotlib)
```

**Diseño:**

- Las 6 variantes se exponen al experimento mediante la interfaz `IBuscador` (`Buscar`, `Correcto`, `Pasos`). Por eso el experimento, la TUI y el dashboard las tratan de forma uniforme.
- `Catalogo.Construir` crea la estructura de cada método: copia, ordena o inserta, y **mide su costo**.
- `Catalogo.Teoria` devuelve la predicción de la Tarea 6.1 para cada método, escenario, N y α.

---

## 3. Funciones hash y manejo de colisiones implementados

### 3.1 Del dato al índice

1. **Código** (`FuncionesHash.CodigoClave<T>`):
   - un `int` se reinterpreta como `uint`;
   - un `string` usa el **hash polinómico** h(s) = Σ sᵢ·31ⁿ⁻¹⁻ⁱ mod 2³² (Horner);
   - otros tipos usan `GetHashCode`.
2. **Reducción a 0..m−1** (`MetodoDispersion`), con m **primo** (`SiguientePrimo`):

| Método | Implementación |
|---|---|
| División (por defecto) | `k % m` |
| Multiplicación (Knuth) | `(uint)(k · 2 654 435 769) · m ≫ 32`, aritmética entera equivalente a ⌊m·frac(k·A)⌋ |
| Plegamiento | Suma de los grupos de 3 dígitos decimales de k, mod m |
| Mitad del cuadrado | `((ulong)k·k ≫ 16)` truncado a 32 bits, mod m |

Las pruebas verifican que los cuatro métodos devuelven índices en [0, m) y que ambas tablas funcionan con cada uno.

### 3.2 Encadenamiento separado

- Arreglo de m cubetas, cada una con una lista enlazada de `NodoHash` (clave, valor, código guardado y referencia al siguiente).
- **Insertar:** recorre la cadena para detectar duplicados (en ese caso actualiza el valor) y, si la clave es nueva, la inserta **al inicio** en O(1). Si la cubeta no estaba vacía cuenta **1 colisión**.
- **Buscar:** cuenta los **nodos comparados** (comparaciones) y las sondas, que son 1 acceso a la cubeta más los nodos.
- **Rehashing:** si (n + 1)/m > α_max (1.0 por defecto), se reubican todos los nodos en el siguiente primo ≥ 2m. El código guardado evita recalcular el hash.

### 3.3 Direccionamiento abierto

- Arreglos paralelos `estados[]`, `claves[]`, `valores[]` y `codigos[]`.
- Secuencia de sondeo `i ← (i + paso) mod m`:
  - `paso = 1` (lineal);
  - `paso = 1 + (k mod (m − 1))` (doble dispersión). Con m primo, cualquier paso de 1 a m − 1 recorre las m celdas.
- **Insertar:** recorre hasta una celda `Vacia`, recordando la **primera lápida** para reutilizarla, pero sin detenerse ahí, porque la clave podría existir más adelante. Cuenta como colisión cada celda `Ocupada` por otra clave.
- **Buscar:** termina en una celda `Vacia` o tras m sondas. Las **lápidas no detienen la búsqueda**. Se cuentan las sondas (celdas examinadas, incluida la vacía final) y las comparaciones (solo en celdas ocupadas).
- **Eliminar:** marca la celda como `Borrada`.
- **Rehashing:** si (n + lápidas + 1) > α_max·m, la tabla se reconstruye. Crece al siguiente primo ≥ 2m, o conserva el tamaño si el exceso se debía a lápidas. La reconstrucción **elimina las lápidas**.

Demostración real con m = 11, eliminando 16 y buscando 38 (`dotnet run -- --demo-hash`, extracto):

```text
│ Doble disp. │ ·  │ † │ 27 │ 38 │ ·  │ 5 │ 60 │ 3  │ 14 │ 9 │ 21 │
│ Lineal      │ 60 │ · │ ·  │ 3  │ 14 │ 5 │ †  │ 27 │ 38 │ 9 │ 21 │
Buscar 38 · Sondeo lineal: 3 comparación(es), 4 sonda(s)
   → h₁ = 38 mod 11 = 5 · ocupada por otra clave → colisión
   → sonda 1: (5 + 1) mod 11 = 6 · lápida → continuar
   → sonda 2: (6 + 1) mod 11 = 7 · ocupada por otra clave → colisión
   → sonda 3: (7 + 1) mod 11 = 8 · ¡igual! → encontrado
```

Si la celda 6 se hubiera marcado como vacía, la búsqueda de 38 se habría detenido ahí con un **falso negativo**. La prueba unitaria `Lapidas` y la verificación integrada lo comprueban.

---

## 4. Instrumentación y diseño del experimento

**Conjuntos de datos** (`GeneradorClaves`, semilla 2026 + N):

- Se generan N + K claves **distintas**, uniformes en [1, 2³¹ − 1).
- Tras barajarlas, las N primeras forman el conjunto **en orden aleatorio** y las K siguientes son las consultas **fallidas**, así que su ausencia está garantizada por construcción.
- Las K consultas **exitosas** se eligen al azar, con reemplazo, del conjunto.

**Escenarios:**

| Experimento | Variable | Fijo | Métodos | Mediciones |
|---|---|---|---|---|
| Tamaño | N = 1 000, 10 000, 50 000, 100 000 | K = 1 000; tablas hash con *rehashing* por defecto (α_max = 1.0 en encadenamiento, 0.7 en doble y 0.5 en lineal) | 6 | 6 × 4 × (construcción + exitosas + fallidas) = 72 |
| Factor de carga | α = 0.25, 0.50, 0.75, 0.90 | N = 50 000, K = 1 000; m = siguiente primo ≥ N/α, **sin** *rehashing* | 3 tablas hash | 3 × 4 × 3 = 36 |

**Medición de cada lote:**

1. **Conteo y verificación:** una pasada sobre las K consultas acumula comparaciones (promedio, mínimo y máximo), iteraciones/sondas y comparaciones de control. Además verifica cada respuesta: posición correcta y, en las tablas hash, valor asociado correcto.
2. **Tiempo:** el lote completo se repite hasta acumular **≥ 25 ms** (máximo 2 000 repeticiones) y se divide entre el número total de búsquedas. Se mide el reloj (`Stopwatch`) y la CPU (`Process.TotalProcessorTime`).
3. Durante el cronometraje se desactiva la medición individual (`Instrumentacion.MedirTiempo = false`). Leer el reloj cuesta decenas de ns, el mismo orden que una búsqueda hash, y la contaminaría.
4. El JIT compila todo antes de medir (`TieredCompilation=false` y una ronda de calentamiento con N = 2 000).

**Hallazgo técnico durante la implementación.** En la primera versión, la búsqueda secuencial estándar resultaba **6 veces más lenta** que la de centinela. Al inspeccionar el código máquina del JIT (`DOTNET_JitDisasm`) se encontró que, en el método que lee el reloj (P/Invoke en línea), el JIT volcaba el puntero del `Span` a la pila y lo **recargaba y reescribía en cada iteración**: ~5 ciclos extra por elemento. Aislar el ciclo interno en un método `NoInlining` lo dejó en registros, y la comparación entre ambas variantes se volvió justa. Lo mismo se aplicó a la binaria iterativa.

---

## 5. Pruebas

| Suite | Comando | Resultado |
|---|---|---|
| **xUnit** (`Pruebas/`): 52 pruebas | `dotnet test Pruebas` | **52/52 correctas** |
| Verificación integrada (Spectre.Console) | `dotnet run -- --pruebas` | **48/48 aprobadas** |

Las pruebas xUnit cubren:

- **Secuencial:** comparaciones exactas por posición; el centinela elimina el control y restaura la posición extra; no confunde la posición extra con un dato; corte anticipado; arreglo vacío.
- **Binaria:**
  - iterativa = recursiva = oráculo `Array.IndexOf` en 5 tamaños, hasta 65 537;
  - ≤ ⌊log₂ n⌋ + 1 iteraciones;
  - `PuntoMedio` sin desbordamiento cerca de `int.MaxValue` (la forma ingenua da un número negativo);
  - `lower_bound`/`upper_bound` con duplicados;
  - conteo en rango contra un conteo lineal.
- **Funciones hash:** rango [0, m) de los 4 métodos; valores conocidos (`h("abc") = 96 354`); plegamiento; primos; reparto uniforme de la multiplicación con m potencia de 2.
- **Encadenamiento:** colisiones y comparaciones exactas en una cadena; actualización; *rehashing* con 10 000 claves; eliminación al inicio, en medio y al final; 30 000 operaciones aleatorias contra `Dictionary` como oráculo.
- **Direccionamiento abierto:** secuencia exacta del sondeo lineal; paso de la doble dispersión; lápidas en ambas estrategias; α inválido; α = 0.9 sin redimensionar; 30 000 operaciones aleatorias con claves `string` contra el oráculo.
- **Experimento:** claves distintas, fallidas ausentes y generación reproducible; valores teóricos; experimento pequeño completamente verificado; ida y vuelta de CSV y JSON.

La salida completa de ambas suites está en el Anexo B.

---

## 6. Resultados empíricos

| Parámetro | Valor |
|---|---|
| Fecha de ejecución | 2026-12-08 00:25:57 |
| Sistema operativo | Fedora Linux 44 (Forty Four) X64 |
| Procesador | AMD Ryzen 5 3450U with Radeon Vega Mobile Gfx (8 hilos lógicos) |
| Runtime | .NET 10.0.11 · Release · `TieredCompilation=false` |
| Semilla / K | 2026 / 1 000 consultas por lote |
| Mediciones | 108 filas (108 verificadas) |

### 6.1 Comparaciones de clave: búsquedas exitosas (promedio / máximo, K = 1 000)

<div class="tabla-densa">

| Algoritmo | N = 1 000: prom. / máx. | N = 10 000: prom. / máx. | N = 50 000: prom. / máx. | N = 100 000: prom. / máx. | Iter./sondas prom. (N máx.) |
|---|---:|---:|---:|---:|---:|
| Secuencial | 498.99 / 998 | 5 063.83 / 9 993 | 24 853.53 / 49 994 | 49 029.12 / 99 943 | 49 029.12 |
| Secuencial con centinela | 498.99 / 998 | 5 063.83 / 9 993 | 24 853.53 / 49 994 | 49 029.12 / 99 943 | 49 029.12 |
| Binaria iterativa | 8.97 / 10 | 12.33 / 14 | 14.73 / 16 | 15.71 / 17 | 15.71 |
| Hash · encadenamiento | 1.31 / 5 | 1.37 / 5 | 1.52 / 6 | 1.50 / 5 | 2.50 |
| Hash · doble dispersión | 1.62 / 13 | 1.26 / 7 | 1.38 / 7 | 1.37 / 8 | 1.37 |
| Hash · sondeo lineal | 1.27 / 10 | 1.35 / 9 | 1.44 / 14 | 1.51 / 14 | 1.51 |

</div>

### 6.2 Comparaciones de clave: búsquedas fallidas (promedio / máximo)

<div class="tabla-densa">

| Algoritmo | N = 1 000: prom. / máx. | N = 10 000: prom. / máx. | N = 50 000: prom. / máx. | N = 100 000: prom. / máx. | Iter./sondas prom. (N máx.) |
|---|---:|---:|---:|---:|---:|
| Secuencial | 1 000.00 / 1 000 | 10 000.00 / 10 000 | 50 000.00 / 50 000 | 100 000.00 / 100 000 | 100 000.00 |
| Secuencial con centinela | 1 001.00 / 1 001 | 10 001.00 / 10 001 | 50 001.00 / 50 001 | 100 001.00 / 100 001 | 100 001.00 |
| Binaria iterativa | 9.98 / 10 | 13.37 / 14 | 15.69 / 16 | 16.68 / 17 | 16.68 |
| Hash · encadenamiento | 0.62 / 5 | 0.78 / 5 | 0.98 / 5 | 1.02 / 5 | 2.02 |
| Hash · doble dispersión | 1.69 / 14 | 0.58 / 6 | 0.97 / 10 | 0.96 / 9 | 1.97 |
| Hash · sondeo lineal | 0.52 / 11 | 0.85 / 17 | 1.45 / 24 | 1.42 / 15 | 2.42 |

</div>

En las tablas hash, "comparaciones" son las claves comparadas: nodos de la cadena, o celdas ocupadas en direccionamiento abierto. La columna de iteraciones/sondas incluye además el acceso a la cubeta (encadenamiento) o la celda vacía final (direccionamiento abierto).

### 6.3 Tiempo por búsqueda: reloj / CPU (promedio de lotes de ≥ 25 ms)

<div class="tabla-densa">

| Algoritmo | Escenario | N = 1 000: reloj / CPU | N = 10 000: reloj / CPU | N = 50 000: reloj / CPU | N = 100 000: reloj / CPU |
|---|---|---:|---:|---:|---:|
| Secuencial | Exitosa | 186.8 ns / 186.2 ns | 1.69 µs / 1.68 µs | 8.00 µs / 7.97 µs | 16.27 µs / 16.19 µs |
| Secuencial | Fallida | 385.3 ns / 383.8 ns | 3.37 µs / 3.36 µs | 15.82 µs / 15.77 µs | 32.42 µs / 32.18 µs |
| Secuencial con centinela | Exitosa | 191.6 ns / 191.0 ns | 1.69 µs / 1.68 µs | 7.79 µs / 7.62 µs | 15.51 µs / 15.45 µs |
| Secuencial con centinela | Fallida | 345.3 ns / 344.1 ns | 3.45 µs / 3.44 µs | 16.18 µs / 16.13 µs | 31.95 µs / 31.83 µs |
| Binaria iterativa | Exitosa | 77.3 ns / 76.9 ns | 114.5 ns / 113.7 ns | 123.1 ns / 122.6 ns | 133.4 ns / 132.7 ns |
| Binaria iterativa | Fallida | 84.3 ns / 83.9 ns | 116.6 ns / 116.2 ns | 135.5 ns / 135.0 ns | 140.1 ns / 139.6 ns |
| Hash · encadenamiento | Exitosa | 31.1 ns / 31.0 ns | 41.6 ns / 41.4 ns | 39.6 ns / 39.4 ns | 39.3 ns / 39.1 ns |
| Hash · encadenamiento | Fallida | 35.7 ns / 35.5 ns | 39.4 ns / 39.2 ns | 41.2 ns / 41.0 ns | 40.8 ns / 40.6 ns |
| Hash · doble dispersión | Exitosa | 41.1 ns / 40.9 ns | 35.4 ns / 35.3 ns | 34.9 ns / 34.8 ns | 35.6 ns / 35.4 ns |
| Hash · doble dispersión | Fallida | 55.2 ns / 55.0 ns | 36.0 ns / 35.9 ns | 46.0 ns / 45.9 ns | 47.2 ns / 47.0 ns |
| Hash · sondeo lineal | Exitosa | 31.0 ns / 30.9 ns | 31.4 ns / 31.3 ns | 34.6 ns / 34.5 ns | 35.6 ns / 35.4 ns |
| Hash · sondeo lineal | Fallida | 32.8 ns / 32.7 ns | 37.8 ns / 37.7 ns | 51.0 ns / 50.8 ns | 49.4 ns / 49.2 ns |

</div>

### 6.4 Costo de construcción (previo a buscar)

<div class="tabla-densa">

| Algoritmo | N = 1 000 | N = 10 000 | N = 50 000 | N = 100 000 | Detalle (N máx.) |
|---|---:|---:|---:|---:|---|
| Secuencial | 0.000 ms | 0.000 ms | 0.000 ms | 0.000 ms | Sin preparación: busca sobre los datos tal como llegan |
| Secuencial con centinela | 0.002 ms | 0.005 ms | 0.025 ms | 0.050 ms | Copia a un arreglo de n + 1 posiciones (la última es para el centinela) |
| Binaria iterativa | 0.039 ms | 0.531 ms | 2.863 ms | 6.322 ms | Ordenar una copia del arreglo (Array.Sort, introsort Θ(n log n)): costo previo de la búsqueda binaria |
| Hash · encadenamiento | 0.160 ms | 1.343 ms | 11.765 ms | 11.978 ms | m = 102 877, α = 0.972, 51 983 colisiones, 13 rehashing(s), cadena máx. 8 |
| Hash · doble dispersión | 0.102 ms | 1.185 ms | 5.369 ms | 12.438 ms | m = 205 759, α = 0.486, 107 605 colisiones, 14 rehashing(s) |
| Hash · sondeo lineal | 0.122 ms | 0.875 ms | 4.403 ms | 8.922 ms | m = 205 759, α = 0.486, 80 588 colisiones, 14 rehashing(s) |

</div>

### 6.5 Impacto del factor de carga α (N = 50 000, m fijo, sin rehashing)

<div class="tabla-densa">

| α objetivo | α real (m) | Tabla | Colisiones al insertar | Exitosa: medido / teoría | Fallida: medido / teoría | Fallida máx. | Tiempo exitosa / fallida |
|:--:|:--:|---|---:|---:|---:|---:|---:|
| 0.25 | 0.2500 (200 003) | Hash · encadenamiento | 5 758 | 1.123 / 1.125 comp. | 0.264 / 0.250 comp. | 4 | 29.5 ns / 25.6 ns |
| 0.25 | 0.2500 (200 003) | Hash · doble dispersión | 7 548 | 1.137 / 1.151 sondas | 1.355 / 1.333 sondas | 6 | 29.0 ns / 30.4 ns |
| 0.25 | 0.2500 (200 003) | Hash · sondeo lineal | 8 298 | 1.145 / 1.167 sondas | 1.404 / 1.389 sondas | 7 | 28.9 ns / 30.7 ns |
| 0.50 | 0.5000 (100 003) | Hash · encadenamiento | 10 622 | 1.261 / 1.250 comp. | 0.511 / 0.500 comp. | 5 | 33.7 ns / 32.0 ns |
| 0.50 | 0.5000 (100 003) | Hash · doble dispersión | 19 173 | 1.371 / 1.386 sondas | 2.037 / 2.000 sondas | 9 | 35.4 ns / 48.9 ns |
| 0.50 | 0.5000 (100 003) | Hash · sondeo lineal | 25 101 | 1.493 / 1.500 sondas | 2.475 / 2.500 sondas | 21 | 39.2 ns / 51.0 ns |
| 0.75 | 0.7498 (66 683) | Hash · encadenamiento | 14 873 | 1.387 / 1.375 comp. | 0.752 / 0.750 comp. | 6 | 39.9 ns / 38.8 ns |
| 0.75 | 0.7498 (66 683) | Hash · doble dispersión | 42 411 | 1.884 / 1.848 sondas | 4.018 / 3.997 sondas | 31 | 45.8 ns / 69.5 ns |
| 0.75 | 0.7498 (66 683) | Hash · sondeo lineal | 73 117 | 2.536 / 2.499 sondas | 8.542 / 8.488 sondas | 74 | 51.3 ns / 100.7 ns |
| 0.90 | 0.8996 (55 579) | Hash · encadenamiento | 17 030 | 1.447 / 1.450 comp. | 0.888 / 0.900 comp. | 6 | 40.3 ns / 41.5 ns |
| 0.90 | 0.8996 (55 579) | Hash · doble dispersión | 78 559 | 2.562 / 2.555 sondas | 9.826 / 9.962 sondas | 68 | 55.0 ns / 116.2 ns |
| 0.90 | 0.8996 (55 579) | Hash · sondeo lineal | 218 259 | 5.108 / 5.481 sondas | 48.927 / 50.123 sondas | 469 | 73.5 ns / 446.0 ns |

</div>

---

## 7. Gráficas

Todas se generaron con **matplotlib** a partir de `resultados_busqueda.json` (`scripts/graficas/graficas_busqueda.py`), en SVG con el texto como texto, así que son vectoriales en este PDF.

<div class="figura">
<img src="diagramas/grafica_comparaciones_n.svg" alt="Comparaciones vs N" width="100%">
<p class="pie">Figura 2. Comparaciones promedio vs N en escala log-log. La secuencial sigue la recta n/2 (exitosa) o n (fallida). La binaria sigue log₂ n. Las tablas hash quedan horizontales: O(1) independiente de N.</p>
</div>

<div class="figura">
<img src="diagramas/grafica_exitosas_fallidas.svg" alt="Exitosas vs fallidas" width="100%">
<p class="pie">Figura 3. Exitosas (barras sólidas) vs fallidas (barras rayadas) con N = 100 000. La secuencial duplica su costo al fallar; la binaria agrega una comparación; las tablas hash apenas cambian.</p>
</div>

<div class="figura">
<img src="diagramas/grafica_factor_carga.svg" alt="Factor de carga" width="100%">
<p class="pie">Figura 4. Efecto de α: puntos medidos frente a las curvas teóricas de la Tarea 6.1. El sondeo lineal en búsquedas fallidas pasa de 1.40 sondas (α = 0.25) a 48.93 (α = 0.90). El encadenamiento se mantiene por debajo de 1.5 comparaciones.</p>
</div>

<div class="figura">
<img src="diagramas/grafica_tiempos_n.svg" alt="Tiempos" width="100%">
<p class="pie">Figura 5. Tiempo real por búsqueda vs N. La secuencial crece de forma lineal (0.19 a 16 µs), la binaria de forma logarítmica (77 a 133 ns) y las tablas hash se mantienen en 31–49 ns.</p>
</div>

---

## 8. Conclusiones empíricas: teoría (Tarea 6.1) frente a mediciones

### 8.1 Predicción frente a medición con N = 100 000

<div class="tabla-densa">

| Algoritmo | Escenario | Predicción (Tarea 6.1) | Teoría con N = 100 000 | Medido | Diferencia |
|---|---|---|---:|---:|---:|
| Secuencial | Exitosa | (n + 1)/2 | 50 000.500 | 49 029.124 | -1.9 % |
| Secuencial | Fallida | n | 100 000.000 | 100 000.000 | +0.0 % |
| Secuencial con centinela | Exitosa | (n + 1)/2 | 50 000.500 | 49 029.124 | -1.9 % |
| Secuencial con centinela | Fallida | n + 1 (incluye al centinela) | 100 001.000 | 100 001.000 | +0.0 % |
| Binaria iterativa | Exitosa | ≈ log₂(n + 1) − 1 | 15.610 | 15.714 | +0.7 % |
| Binaria iterativa | Fallida | ≈ log₂(n + 1) | 16.610 | 16.679 | +0.4 % |
| Hash · encadenamiento | Exitosa | 1 + α/2 comparaciones (α = 0.972) | 1.486 | 1.500 | +0.9 % |
| Hash · encadenamiento | Fallida | α comparaciones (α = 0.972) | 0.972 | 1.025 | +5.4 % |
| Hash · doble dispersión | Exitosa | (1/α)·ln(1/(1−α)) sondas (α = 0.486) | 1.369 | 1.366 | -0.2 % |
| Hash · doble dispersión | Fallida | 1/(1−α) sondas (α = 0.486) | 1.946 | 1.965 | +1.0 % |
| Hash · sondeo lineal | Exitosa | ½(1 + 1/(1−α)) sondas (α = 0.486) | 1.473 | 1.509 | +2.5 % |
| Hash · sondeo lineal | Fallida | ½(1 + 1/(1−α)²) sondas (α = 0.486) | 2.393 | 2.419 | +1.1 % |

</div>

1. **Secuencial: n/2 al tener éxito y n al fallar.** Las búsquedas fallidas miden **exactamente** 100 000 comparaciones (100 001 con centinela, que incluye la comparación que encuentra al centinela). Las exitosas promedian 49 029, un −1.9 % respecto a (n + 1)/2 = 50 000.5, dentro del error de muestreo esperado. Con K = 1 000 posiciones uniformes, la desviación estándar del promedio es n/√(12K) ≈ 913, así que la diferencia equivale a ~1σ. El máximo observado (99 943) se acerca a n.
2. **Binaria: ≈ log₂ n.** Con N = 100 000 se midieron **15.71** comparaciones en exitosas (teoría log₂(n + 1) − 1 = 15.61) y **16.68** en fallidas (teoría ≈ log₂(100 001) = 16.61; máximo 17 = ⌊log₂ n⌋ + 1). Es decir, el **≈ 16.6** que predice la Tarea 6.1. La diferencia con la secuencial es de **3 000 a 6 000 veces** menos comparaciones.
3. **Hash: O(1) independiente de N.** De N = 1 000 a 100 000 (×100), las comparaciones de las tres tablas se mantienen entre 1.26 y 1.62 (exitosas) y entre 0.52 y 1.69 (fallidas). En encadenamiento con α = 0.972 se midieron **1.500** comparaciones exitosas, frente a **1 + α/2 = 1.486** (+0.9 %).
4. **Factor de carga.** Las 24 combinaciones del experimento de α coinciden con la teoría:
   - Encadenamiento: 1.123–1.447 frente a 1 + α/2 = 1.125–1.450.
   - Doble dispersión, búsquedas fallidas: **9.83** sondas con α = 0.9 frente a 1/(1−α) = **9.96**.
   - Sondeo lineal, búsquedas fallidas: **48.93** frente a **50.12** (fórmula de Knuth). El máximo fue de **469** sondas. Es el agrupamiento primario en acción: con α = 0.9, el sondeo lineal hace **5 veces más sondas** que la doble dispersión (9.83) y **26 veces más** que el encadenamiento (1.89 accesos: cubeta + 0.89 nodos).
   - Colisiones al insertar con α = 0.9: 17 030 (encadenamiento), 78 559 (doble) y **218 259** (lineal).
5. **Tiempo: las constantes importan.**
   - Con N = 100 000, una búsqueda secuencial fallida cuesta **32.4 µs**, la binaria **140 ns** (231 veces menos) y el hash **41–49 ns** (660 a 790 veces menos).
   - Con **N = 1 000**, la secuencial exitosa (187 ns) es solo 2.4 veces más lenta que la binaria (77 ns). Recorrer memoria contigua cuesta **0.32–0.39 ns por elemento**: el *prefetcher* y la predicción de saltos hacen casi gratuita cada comparación. Esto confirma la recomendación de la Tarea 6.1 de usar la secuencial con conjuntos pequeños.
6. **Centinela.** Hace la misma cantidad de comparaciones de clave, pero reduce las de control de n + 1 a 1. En tiempo, ahorró un **10.4 %** con N = 1 000 (fallidas) y apenas un **1.4 %** con N = 100 000. El predictor de saltos acierta siempre la comparación `i < n`, y con N grande el cuello de botella es el ancho de banda de memoria, no las instrucciones. La ventaja clásica (Knuth) se diluye en CPU modernas.
7. **Costo amortizado de ordenar** (sección 6.4). Ordenar 100 000 claves costó **6.32 ms**. Cada búsqueda exitosa ahorra 16.27 µs − 0.13 µs = 16.14 µs respecto a la secuencial, así que ordenar se amortiza a partir de **K* ≈ 392 búsquedas** (196 si son fallidas). En los cuatro tamaños, K* estuvo entre 130 y 392.

   Es unas **8 veces más** que el estimado de la Tarea 6.1 con el modelo de comparaciones (K* ≈ 2c·log₂ n ≈ 47). Una comparación dentro del recorrido secuencial cuesta ~0.32 ns, mientras que cada comparación de introsort cuesta ~3.8 ns (6.32 ms / (n·log₂ n)). **El modelo de comparaciones no basta para decidir:** la localidad de memoria cambia el punto de equilibrio en un orden de magnitud. Con **una sola consulta**, la secuencial siempre gana.
8. **Hash frente a binaria.** Construir la tabla hash con *rehashing* (12 ms con 100 000 claves) cuesta el doble que ordenar (6.3 ms). Cada consulta es ~3.5 veces más rápida (39 ns contra 133 ns), pero la tabla pierde el orden: no responde consultas de rango, que la binaria resuelve con `lower_bound`/`upper_bound`. La tabla de escenarios de la Tarea 6.1 se confirma: binaria para datos estáticos, rangos y poca memoria; hash para muchas consultas puntuales.

**Conclusión general.** Las mediciones exactas de comparaciones y sondas coinciden con las predicciones analíticas de la Tarea 6.1, con errores menores al 7 % en todos los casos medidos (el mayor, −6.8 %, en el sondeo lineal exitoso con α = 0.9) y menores al 2.5 % en la mayoría. Los tiempos confirman el orden de crecimiento, y además muestran efectos que la notación O no captura:

- la eficiencia en caché de la secuencial con N pequeño;
- la poca ganancia del centinela en hardware moderno;
- el punto de equilibrio entre ordenar y buscar, desplazado por el costo real de cada comparación;
- el colapso del sondeo lineal con α alto, que obliga a mantener α ≤ 0.5.

---

<div class="hoja-h anexos">

## Anexo A: salida del experimento completo

`dotnet run -c Release -- --experimento` (salida no interactiva; en una terminal se ve con barras de progreso animadas). Los anexos usan hojas horizontales doble carta porque la salida capturada tiene 160 columnas:

```text
  ____                                 _         _               _     
 / ___|    ___    __ _   _ __    ___  | |__     | |       __ _  | |__  
 \___ \   / _ \  / _` | | '__|  / __| | '_ \    | |      / _` | | '_ \ 
  ___) | |  __/ | (_| | | |    | (__  | | | |   | |___  | (_| | | |_) |
 |____/   \___|  \__,_| |_|     \___| |_| |_|   |_____|  \__,_| |_.__/ 
                                                                       
── Tarea 6.2 · Evaluación empírica de métodos de búsqueda ──────────────────────────────────────────────────────────────────────────────────────────────────────
Secuencial · Centinela · Binaria · Hash (encadenamiento, doble dispersión, sondeo lineal) — .NET 10 en Fedora

╭─Entorno──────────────────────────────────────────────────────────────╮
│ Fecha        2026-12-08 00:25:57                                     │
│ Sistema      Fedora Linux 44 (Forty Four) X64                        │
│ CPU          AMD Ryzen 5 3450U with Radeon Vega Mobile Gfx · 8 hilos │
│ Runtime      .NET 10.0.11 · Release                                  │
│ Semilla / K  2026 / 1,000 consultas por lote                         │
╰──────────────────────────────────────────────────────────────────────╯
[  1/108] Tamano      Secuencial                N =   1,000 Construccion 0.000 ms  ✔
[  2/108] Tamano      Secuencial                N =   1,000 Exitosa      comp.     498.99  sondas     498.99    186.8 ns/búsq.  ✔
[  3/108] Tamano      Secuencial                N =   1,000 Fallida      comp.   1,000.00  sondas   1,000.00    385.3 ns/búsq.  ✔
[  4/108] Tamano      Secuencial con centinela  N =   1,000 Construccion 0.002 ms  ✔
[  5/108] Tamano      Secuencial con centinela  N =   1,000 Exitosa      comp.     498.99  sondas     498.99    191.6 ns/búsq.  ✔
[  6/108] Tamano      Secuencial con centinela  N =   1,000 Fallida      comp.   1,001.00  sondas   1,001.00    345.3 ns/búsq.  ✔
[  7/108] Tamano      Binaria iterativa         N =   1,000 Construccion 0.039 ms  ✔
[  8/108] Tamano      Binaria iterativa         N =   1,000 Exitosa      comp.       8.97  sondas       8.97     77.3 ns/búsq.  ✔
[  9/108] Tamano      Binaria iterativa         N =   1,000 Fallida      comp.       9.98  sondas       9.98     84.3 ns/búsq.  ✔
[ 10/108] Tamano      Hash · encadenamiento     N =   1,000 Construccion 0.160 ms  ✔
[ 11/108] Tamano      Hash · encadenamiento     N =   1,000 Exitosa      comp.       1.31  sondas       2.31     31.1 ns/búsq.  ✔
[ 12/108] Tamano      Hash · encadenamiento     N =   1,000 Fallida      comp.       0.62  sondas       1.62     35.7 ns/búsq.  ✔
[ 13/108] Tamano      Hash · doble dispersión   N =   1,000 Construccion 0.102 ms  ✔
[ 14/108] Tamano      Hash · doble dispersión   N =   1,000 Exitosa      comp.       1.62  sondas       1.62     41.1 ns/búsq.  ✔
[ 15/108] Tamano      Hash · doble dispersión   N =   1,000 Fallida      comp.       1.69  sondas       2.69     55.2 ns/búsq.  ✔
[ 16/108] Tamano      Hash · sondeo lineal      N =   1,000 Construccion 0.122 ms  ✔
[ 17/108] Tamano      Hash · sondeo lineal      N =   1,000 Exitosa      comp.       1.27  sondas       1.27     31.0 ns/búsq.  ✔
[ 18/108] Tamano      Hash · sondeo lineal      N =   1,000 Fallida      comp.       0.52  sondas       1.52     32.8 ns/búsq.  ✔
[ 19/108] Tamano      Secuencial                N =  10,000 Construccion 0.000 ms  ✔
[ 20/108] Tamano      Secuencial                N =  10,000 Exitosa      comp.   5,063.83  sondas   5,063.83     1.69 µs/búsq.  ✔
[ 21/108] Tamano      Secuencial                N =  10,000 Fallida      comp.  10,000.00  sondas  10,000.00     3.37 µs/búsq.  ✔
[ 22/108] Tamano      Secuencial con centinela  N =  10,000 Construccion 0.005 ms  ✔
[ 23/108] Tamano      Secuencial con centinela  N =  10,000 Exitosa      comp.   5,063.83  sondas   5,063.83     1.69 µs/búsq.  ✔
[ 24/108] Tamano      Secuencial con centinela  N =  10,000 Fallida      comp.  10,001.00  sondas  10,001.00     3.45 µs/búsq.  ✔
[ 25/108] Tamano      Binaria iterativa         N =  10,000 Construccion 0.531 ms  ✔
[ 26/108] Tamano      Binaria iterativa         N =  10,000 Exitosa      comp.      12.33  sondas      12.33    114.5 ns/búsq.  ✔
[ 27/108] Tamano      Binaria iterativa         N =  10,000 Fallida      comp.      13.37  sondas      13.37    116.6 ns/búsq.  ✔
[ 28/108] Tamano      Hash · encadenamiento     N =  10,000 Construccion 1.343 ms  ✔
[ 29/108] Tamano      Hash · encadenamiento     N =  10,000 Exitosa      comp.       1.37  sondas       2.37     41.6 ns/búsq.  ✔
[ 30/108] Tamano      Hash · encadenamiento     N =  10,000 Fallida      comp.       0.78  sondas       1.78     39.4 ns/búsq.  ✔
[ 31/108] Tamano      Hash · doble dispersión   N =  10,000 Construccion 1.185 ms  ✔
[ 32/108] Tamano      Hash · doble dispersión   N =  10,000 Exitosa      comp.       1.26  sondas       1.26     35.4 ns/búsq.  ✔
[ 33/108] Tamano      Hash · doble dispersión   N =  10,000 Fallida      comp.       0.58  sondas       1.58     36.1 ns/búsq.  ✔
[ 34/108] Tamano      Hash · sondeo lineal      N =  10,000 Construccion 0.875 ms  ✔
[ 35/108] Tamano      Hash · sondeo lineal      N =  10,000 Exitosa      comp.       1.35  sondas       1.35     31.4 ns/búsq.  ✔
[ 36/108] Tamano      Hash · sondeo lineal      N =  10,000 Fallida      comp.       0.85  sondas       1.85     37.8 ns/búsq.  ✔
[ 37/108] Tamano      Secuencial                N =  50,000 Construccion 0.000 ms  ✔
[ 38/108] Tamano      Secuencial                N =  50,000 Exitosa      comp.  24,853.53  sondas  24,853.53     8.00 µs/búsq.  ✔
[ 39/108] Tamano      Secuencial                N =  50,000 Fallida      comp.  50,000.00  sondas  50,000.00    15.82 µs/búsq.  ✔
[ 40/108] Tamano      Secuencial con centinela  N =  50,000 Construccion 0.025 ms  ✔
[ 41/108] Tamano      Secuencial con centinela  N =  50,000 Exitosa      comp.  24,853.53  sondas  24,853.53     7.79 µs/búsq.  ✔
[ 42/108] Tamano      Secuencial con centinela  N =  50,000 Fallida      comp.  50,001.00  sondas  50,001.00    16.18 µs/búsq.  ✔
[ 43/108] Tamano      Binaria iterativa         N =  50,000 Construccion 2.863 ms  ✔
[ 44/108] Tamano      Binaria iterativa         N =  50,000 Exitosa      comp.      14.73  sondas      14.73    123.1 ns/búsq.  ✔
[ 45/108] Tamano      Binaria iterativa         N =  50,000 Fallida      comp.      15.69  sondas      15.69    135.5 ns/búsq.  ✔
[ 46/108] Tamano      Hash · encadenamiento     N =  50,000 Construccion 11.765 ms  ✔
[ 47/108] Tamano      Hash · encadenamiento     N =  50,000 Exitosa      comp.       1.52  sondas       2.52     39.6 ns/búsq.  ✔
[ 48/108] Tamano      Hash · encadenamiento     N =  50,000 Fallida      comp.       0.98  sondas       1.98     41.2 ns/búsq.  ✔
[ 49/108] Tamano      Hash · doble dispersión   N =  50,000 Construccion 5.369 ms  ✔
[ 50/108] Tamano      Hash · doble dispersión   N =  50,000 Exitosa      comp.       1.38  sondas       1.38     34.9 ns/búsq.  ✔
[ 51/108] Tamano      Hash · doble dispersión   N =  50,000 Fallida      comp.       0.97  sondas       1.97     46.0 ns/búsq.  ✔
[ 52/108] Tamano      Hash · sondeo lineal      N =  50,000 Construccion 4.403 ms  ✔
[ 53/108] Tamano      Hash · sondeo lineal      N =  50,000 Exitosa      comp.       1.44  sondas       1.44     34.6 ns/búsq.  ✔
[ 54/108] Tamano      Hash · sondeo lineal      N =  50,000 Fallida      comp.       1.45  sondas       2.45     51.0 ns/búsq.  ✔
[ 55/108] Tamano      Secuencial                N = 100,000 Construccion 0.000 ms  ✔
[ 56/108] Tamano      Secuencial                N = 100,000 Exitosa      comp.  49,029.12  sondas  49,029.12    16.27 µs/búsq.  ✔
[ 57/108] Tamano      Secuencial                N = 100,000 Fallida      comp. 100,000.00  sondas 100,000.00    32.42 µs/búsq.  ✔
[ 58/108] Tamano      Secuencial con centinela  N = 100,000 Construccion 0.050 ms  ✔
[ 59/108] Tamano      Secuencial con centinela  N = 100,000 Exitosa      comp.  49,029.12  sondas  49,029.12    15.51 µs/búsq.  ✔
[ 60/108] Tamano      Secuencial con centinela  N = 100,000 Fallida      comp. 100,001.00  sondas 100,001.00    31.95 µs/búsq.  ✔
[ 61/108] Tamano      Binaria iterativa         N = 100,000 Construccion 6.322 ms  ✔
[ 62/108] Tamano      Binaria iterativa         N = 100,000 Exitosa      comp.      15.71  sondas      15.71    133.4 ns/búsq.  ✔
[ 63/108] Tamano      Binaria iterativa         N = 100,000 Fallida      comp.      16.68  sondas      16.68    140.1 ns/búsq.  ✔
[ 64/108] Tamano      Hash · encadenamiento     N = 100,000 Construccion 11.978 ms  ✔
[ 65/108] Tamano      Hash · encadenamiento     N = 100,000 Exitosa      comp.       1.50  sondas       2.50     39.3 ns/búsq.  ✔
[ 66/108] Tamano      Hash · encadenamiento     N = 100,000 Fallida      comp.       1.02  sondas       2.02     40.8 ns/búsq.  ✔
[ 67/108] Tamano      Hash · doble dispersión   N = 100,000 Construccion 12.438 ms  ✔
[ 68/108] Tamano      Hash · doble dispersión   N = 100,000 Exitosa      comp.       1.37  sondas       1.37     35.6 ns/búsq.  ✔
[ 69/108] Tamano      Hash · doble dispersión   N = 100,000 Fallida      comp.       0.96  sondas       1.97     47.2 ns/búsq.  ✔
[ 70/108] Tamano      Hash · sondeo lineal      N = 100,000 Construccion 8.922 ms  ✔
[ 71/108] Tamano      Hash · sondeo lineal      N = 100,000 Exitosa      comp.       1.51  sondas       1.51     35.6 ns/búsq.  ✔
[ 72/108] Tamano      Hash · sondeo lineal      N = 100,000 Fallida      comp.       1.42  sondas       2.42     49.4 ns/búsq.  ✔
[ 73/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.25 Construccion 4.621 ms  ✔
[ 74/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.25 Exitosa      comp.       1.12  sondas       2.12     29.5 ns/búsq.  ✔
[ 75/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.25 Fallida      comp.       0.26  sondas       1.26     25.6 ns/búsq.  ✔
[ 76/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.25 Construccion 1.451 ms  ✔
[ 77/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.25 Exitosa      comp.       1.14  sondas       1.14     29.0 ns/búsq.  ✔
[ 78/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.25 Fallida      comp.       0.35  sondas       1.35     30.4 ns/búsq.  ✔
[ 79/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.25 Construccion 3.479 ms  ✔
[ 80/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.25 Exitosa      comp.       1.15  sondas       1.15     28.9 ns/búsq.  ✔
[ 81/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.25 Fallida      comp.       0.40  sondas       1.40     30.7 ns/búsq.  ✔
[ 82/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.50 Construccion 3.643 ms  ✔
[ 83/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.50 Exitosa      comp.       1.26  sondas       2.26     33.7 ns/búsq.  ✔
[ 84/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.50 Fallida      comp.       0.51  sondas       1.51     32.0 ns/búsq.  ✔
[ 85/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.50 Construccion 2.584 ms  ✔
[ 86/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.50 Exitosa      comp.       1.37  sondas       1.37     35.4 ns/búsq.  ✔
[ 87/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.50 Fallida      comp.       1.04  sondas       2.04     48.9 ns/búsq.  ✔
[ 88/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.50 Construccion 2.737 ms  ✔
[ 89/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.50 Exitosa      comp.       1.49  sondas       1.49     39.2 ns/búsq.  ✔
[ 90/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.50 Fallida      comp.       1.48  sondas       2.48     51.0 ns/búsq.  ✔
[ 91/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.75 Construccion 3.676 ms  ✔
[ 92/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.75 Exitosa      comp.       1.39  sondas       2.39     39.9 ns/búsq.  ✔
[ 93/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.75 Fallida      comp.       0.75  sondas       1.75     38.8 ns/búsq.  ✔
[ 94/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.75 Construccion 2.368 ms  ✔
[ 95/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.75 Exitosa      comp.       1.88  sondas       1.88     45.8 ns/búsq.  ✔
[ 96/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.75 Fallida      comp.       3.02  sondas       4.02     69.5 ns/búsq.  ✔
[ 97/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.75 Construccion 2.319 ms  ✔
[ 98/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.75 Exitosa      comp.       2.54  sondas       2.54     51.3 ns/búsq.  ✔
[ 99/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.75 Fallida      comp.       7.54  sondas       8.54    100.7 ns/búsq.  ✔
[100/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.90 Construccion 5.681 ms  ✔
[101/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.90 Exitosa      comp.       1.45  sondas       2.45     40.3 ns/búsq.  ✔
[102/108] FactorCarga Hash · encadenamiento     N =  50,000 α = 0.90 Fallida      comp.       0.89  sondas       1.89     41.5 ns/búsq.  ✔
[103/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.90 Construccion 2.333 ms  ✔
[104/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.90 Exitosa      comp.       2.56  sondas       2.56     55.0 ns/búsq.  ✔
[105/108] FactorCarga Hash · doble dispersión   N =  50,000 α = 0.90 Fallida      comp.       8.83  sondas       9.83    116.2 ns/búsq.  ✔
[106/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.90 Construccion 3.605 ms  ✔
[107/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.90 Exitosa      comp.       5.11  sondas       5.11     73.5 ns/búsq.  ✔
[108/108] FactorCarga Hash · sondeo lineal      N =  50,000 α = 0.90 Fallida      comp.      47.93  sondas      48.93    446.0 ns/búsq.  ✔
✔ Resultados exportados: ./resultados/resultados_busqueda.csv y 
./resultados/resultados_busqueda.json
                          Búsquedas exitosas · comparaciones promedio / tiempo por búsqueda                           
╭──────────────────────────┬───────────────────┬────────────────────┬─────────────────────┬──────────────────────┬───╮
│ Algoritmo                │         N = 1,000 │         N = 10,000 │          N = 50,000 │          N = 100,000 │ ✓ │
├──────────────────────────┼───────────────────┼────────────────────┼─────────────────────┼──────────────────────┼───┤
│ Secuencial               │ 498.99 / 186.8 ns │ 5,063.83 / 1.69 µs │ 24,853.53 / 8.00 µs │ 49,029.12 / 16.27 µs │ ✔ │
│ Secuencial con centinela │ 498.99 / 191.6 ns │ 5,063.83 / 1.69 µs │ 24,853.53 / 7.79 µs │ 49,029.12 / 15.51 µs │ ✔ │
│ Binaria iterativa        │    8.97 / 77.3 ns │   12.33 / 114.5 ns │    14.73 / 123.1 ns │     15.71 / 133.4 ns │ ✔ │
│ Hash · encadenamiento    │    1.31 / 31.1 ns │     1.37 / 41.6 ns │      1.52 / 39.6 ns │       1.50 / 39.3 ns │ ✔ │
│ Hash · doble dispersión  │    1.62 / 41.1 ns │     1.26 / 35.4 ns │      1.38 / 34.9 ns │       1.37 / 35.6 ns │ ✔ │
│ Hash · sondeo lineal     │    1.27 / 31.0 ns │     1.35 / 31.4 ns │      1.44 / 34.6 ns │       1.51 / 35.6 ns │ ✔ │
╰──────────────────────────┴───────────────────┴────────────────────┴─────────────────────┴──────────────────────┴───╯
                             Búsquedas fallidas · comparaciones promedio / tiempo por búsqueda                             
╭──────────────────────────┬─────────────────────┬─────────────────────┬──────────────────────┬───────────────────────┬───╮
│ Algoritmo                │           N = 1,000 │          N = 10,000 │           N = 50,000 │           N = 100,000 │ ✓ │
├──────────────────────────┼─────────────────────┼─────────────────────┼──────────────────────┼───────────────────────┼───┤
│ Secuencial               │ 1,000.00 / 385.3 ns │ 10,000.00 / 3.37 µs │ 50,000.00 / 15.82 µs │ 100,000.00 / 32.42 µs │ ✔ │
│ Secuencial con centinela │ 1,001.00 / 345.3 ns │ 10,001.00 / 3.45 µs │ 50,001.00 / 16.18 µs │ 100,001.00 / 31.95 µs │ ✔ │
│ Binaria iterativa        │      9.98 / 84.3 ns │    13.37 / 116.6 ns │     15.69 / 135.5 ns │      16.68 / 140.1 ns │ ✔ │
│ Hash · encadenamiento    │      0.62 / 35.7 ns │      0.78 / 39.4 ns │       0.98 / 41.2 ns │        1.02 / 40.8 ns │ ✔ │
│ Hash · doble dispersión  │      1.69 / 55.2 ns │      0.58 / 36.1 ns │       0.97 / 46.0 ns │        0.96 / 47.2 ns │ ✔ │
│ Hash · sondeo lineal     │      0.52 / 32.8 ns │      0.85 / 37.8 ns │       1.45 / 51.0 ns │        1.42 / 49.4 ns │ ✔ │
╰──────────────────────────┴─────────────────────┴─────────────────────┴──────────────────────┴───────────────────────┴───╯
                                                    Costo de construcción de la estructura (previo a buscar)                                                    
╭──────────────────────────┬───────────────────────────────┬────────────────────────────────┬─────────────────────────────────┬────────────────────────────────╮
│ Algoritmo                │                     N = 1,000 │                     N = 10,000 │                      N = 50,000 │                    N = 100,000 │
├──────────────────────────┼───────────────────────────────┼────────────────────────────────┼─────────────────────────────────┼────────────────────────────────┤
│ Secuencial               │                      0.000 ms │                       0.000 ms │                        0.000 ms │                       0.000 ms │
│ Secuencial con centinela │                      0.002 ms │                       0.005 ms │                        0.025 ms │                       0.050 ms │
│ Binaria iterativa        │                      0.039 ms │                       0.531 ms │                        2.863 ms │                       6.322 ms │
│ Hash · encadenamiento    │   0.160 ms · α=0.63 · col=514 │  1.343 ms · α=0.78 · col=5,023 │ 11.765 ms · α=0.97 · col=26,117 │          11.978 ms · α=0.97 ·  │
│                          │                               │                                │                                 │                     col=51,983 │
│ Hash · doble dispersión  │ 0.102 ms · α=0.63 · col=1,106 │ 1.185 ms · α=0.39 · col=11,427 │  5.369 ms · α=0.49 · col=53,376 │          12.438 ms · α=0.49 ·  │
│                          │                               │                                │                                 │                    col=107,605 │
│ Hash · sondeo lineal     │   0.122 ms · α=0.31 · col=778 │  0.875 ms · α=0.39 · col=7,060 │  4.403 ms · α=0.49 · col=41,814 │ 8.922 ms · α=0.49 · col=80,588 │
╰──────────────────────────┴───────────────────────────────┴────────────────────────────────┴─────────────────────────────────┴────────────────────────────────╯
                               Impacto del factor de carga α (N = 50,000) · medido frente a teoría                                
╭───────┬─────────────────────────┬───────────┬───────────────┬────────┬──────────────┬──────┬──────────┬────────────────────────╮
│ α     │ Tabla                   │ Escenario │ Comparaciones │ Sondas │       Teoría │ Máx. │   Tiempo │ Colisiones al insertar │
├───────┼─────────────────────────┼───────────┼───────────────┼────────┼──────────────┼──────┼──────────┼────────────────────────┤
│ 0.250 │ Hash · doble dispersión │ Exitosa   │         1.137 │  1.137 │  1.151 sond. │    5 │  29.0 ns │                  7,548 │
│ 0.250 │ Hash · doble dispersión │ Fallida   │         0.355 │  1.355 │  1.333 sond. │    6 │  30.4 ns │                  7,548 │
│ 0.250 │ Hash · encadenamiento   │ Exitosa   │         1.123 │  2.123 │  1.125 comp. │    5 │  29.5 ns │                  5,758 │
│ 0.250 │ Hash · encadenamiento   │ Fallida   │         0.264 │  1.264 │  0.250 comp. │    4 │  25.6 ns │                  5,758 │
│ 0.250 │ Hash · sondeo lineal    │ Exitosa   │         1.145 │  1.145 │  1.167 sond. │    5 │  28.9 ns │                  8,298 │
│ 0.250 │ Hash · sondeo lineal    │ Fallida   │         0.404 │  1.404 │  1.389 sond. │    7 │  30.7 ns │                  8,298 │
│ 0.500 │ Hash · doble dispersión │ Exitosa   │         1.371 │  1.371 │  1.386 sond. │    7 │  35.4 ns │                 19,173 │
│ 0.500 │ Hash · doble dispersión │ Fallida   │         1.037 │  2.037 │  2.000 sond. │    9 │  48.9 ns │                 19,173 │
│ 0.500 │ Hash · encadenamiento   │ Exitosa   │         1.261 │  2.261 │  1.250 comp. │    6 │  33.7 ns │                 10,622 │
│ 0.500 │ Hash · encadenamiento   │ Fallida   │         0.511 │  1.511 │  0.500 comp. │    5 │  32.0 ns │                 10,622 │
│ 0.500 │ Hash · sondeo lineal    │ Exitosa   │         1.493 │  1.493 │  1.500 sond. │   23 │  39.2 ns │                 25,101 │
│ 0.500 │ Hash · sondeo lineal    │ Fallida   │         1.475 │  2.475 │  2.500 sond. │   21 │  51.0 ns │                 25,101 │
│ 0.750 │ Hash · doble dispersión │ Exitosa   │         1.884 │  1.884 │  1.848 sond. │   13 │  45.8 ns │                 42,411 │
│ 0.750 │ Hash · doble dispersión │ Fallida   │         3.018 │  4.018 │  3.997 sond. │   31 │  69.5 ns │                 42,411 │
│ 0.750 │ Hash · encadenamiento   │ Exitosa   │         1.387 │  2.387 │  1.375 comp. │    6 │  39.9 ns │                 14,873 │
│ 0.750 │ Hash · encadenamiento   │ Fallida   │         0.752 │  1.752 │  0.750 comp. │    6 │  38.8 ns │                 14,873 │
│ 0.750 │ Hash · sondeo lineal    │ Exitosa   │         2.536 │  2.536 │  2.499 sond. │   51 │  51.3 ns │                 73,117 │
│ 0.750 │ Hash · sondeo lineal    │ Fallida   │         7.542 │  8.542 │  8.488 sond. │   74 │ 100.7 ns │                 73,117 │
│ 0.900 │ Hash · doble dispersión │ Exitosa   │         2.562 │  2.562 │  2.555 sond. │   29 │  55.0 ns │                 78,559 │
│ 0.900 │ Hash · doble dispersión │ Fallida   │         8.826 │  9.826 │  9.962 sond. │   68 │ 116.2 ns │                 78,559 │
│ 0.900 │ Hash · encadenamiento   │ Exitosa   │         1.447 │  2.447 │  1.450 comp. │    7 │  40.3 ns │                 17,030 │
│ 0.900 │ Hash · encadenamiento   │ Fallida   │         0.888 │  1.888 │  0.900 comp. │    6 │  41.5 ns │                 17,030 │
│ 0.900 │ Hash · sondeo lineal    │ Exitosa   │         5.108 │  5.108 │  5.481 sond. │  268 │  73.5 ns │                218,259 │
│ 0.900 │ Hash · sondeo lineal    │ Fallida   │        47.927 │ 48.927 │ 50.123 sond. │  469 │ 446.0 ns │                218,259 │
╰───────┴─────────────────────────┴───────────┴───────────────┴────────┴──────────────┴──────┴──────────┴────────────────────────╯
Color de la teoría: verde = medición a ±10 %, amarillo = ±25 %, rojo = más lejos.
╭────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│                                                        Comparaciones promedio · N = 100,000 · exitosas (barra  │
│                                                                           en escala log₁₀)                     │
│        Hash · doble dispersión · 1.37 comp. · 35.6 ns  ████                                                    │
│          Hash · encadenamiento · 1.50 comp. · 39.3 ns  ████                                                    │
│           Hash · sondeo lineal · 1.51 comp. · 35.6 ns  ████                                                    │
│            Binaria iterativa · 15.71 comp. · 133.4 ns  ██████████████                                          │
│               Secuencial · 49,029.12 comp. · 16.27 µs  ███████████████████████████████████████████████████████ │
│ Secuencial con centinela · 49,029.12 comp. · 15.51 µs  ███████████████████████████████████████████████████████ │
╰────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
╭────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│                                                         Comparaciones promedio · N = 100,000 · fallidas (barra │
│                                                                            en escala log₁₀)                    │
│         Hash · doble dispersión · 0.96 comp. · 47.2 ns  ███                                                    │
│           Hash · encadenamiento · 1.02 comp. · 40.8 ns  ███                                                    │
│            Hash · sondeo lineal · 1.42 comp. · 49.4 ns  ████                                                   │
│             Binaria iterativa · 16.68 comp. · 140.1 ns  █████████████                                          │
│               Secuencial · 100,000.00 comp. · 32.42 µs  ██████████████████████████████████████████████████████ │
│ Secuencial con centinela · 100,001.00 comp. · 31.95 µs  ██████████████████████████████████████████████████████ │
╰────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯

real	0m4.173s
user	0m4.095s
sys	0m0.360s
```

## Anexo B: pruebas

`dotnet test Pruebas --logger "console;verbosity=normal"` (extracto final):

```text
52 pruebas listadas como «Correctas»
La serie de pruebas se ejecutó correctamente.
Pruebas totales: 52
     Correcto: 52
 Tiempo total: 3.0913 Segundos
```

`dotnet run -c Release -- --pruebas`:

<div class="tabla-densa">

```text
                                               Verificación integrada (complementa las pruebas xUnit de Pruebas/)                                               
╭────┬────────────────────────────────────────────┬────────────────────────────────────────────────┬───────────┬───────────────────────────────────────────────╮
│ #  │ Grupo                                      │ Caso                                           │ Resultado │ Detalle                                       │
├────┼────────────────────────────────────────────┼────────────────────────────────────────────────┼───────────┼───────────────────────────────────────────────┤
│ 1  │ Secuencial                                 │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 2  │ Secuencial con centinela                   │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 3  │ Binaria iterativa                          │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 4  │ Hash · encadenamiento                      │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 5  │ Hash · doble dispersión                    │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 6  │ Hash · sondeo lineal                       │ N = 1: las 1 claves se encuentran y 1 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 7  │ Secuencial                                 │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 8  │ Secuencial con centinela                   │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 9  │ Binaria iterativa                          │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 10 │ Hash · encadenamiento                      │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 11 │ Hash · doble dispersión                    │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 12 │ Hash · sondeo lineal                       │ N = 2: las 2 claves se encuentran y 2 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 13 │ Secuencial                                 │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 14 │ Secuencial con centinela                   │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 15 │ Binaria iterativa                          │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 16 │ Hash · encadenamiento                      │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 17 │ Hash · doble dispersión                    │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 18 │ Hash · sondeo lineal                       │ N = 3: las 3 claves se encuentran y 3 ausentes │ ✔ PASA    │                                               │
│    │                                            │ no                                             │           │                                               │
│ 19 │ Secuencial                                 │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 20 │ Secuencial con centinela                   │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 21 │ Binaria iterativa                          │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 22 │ Hash · encadenamiento                      │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 23 │ Hash · doble dispersión                    │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 24 │ Hash · sondeo lineal                       │ N = 17: las 17 claves se encuentran y 17       │ ✔ PASA    │                                               │
│    │                                            │ ausentes no                                    │           │                                               │
│ 25 │ Secuencial                                 │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 26 │ Secuencial con centinela                   │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 27 │ Binaria iterativa                          │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 28 │ Hash · encadenamiento                      │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 29 │ Hash · doble dispersión                    │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 30 │ Hash · sondeo lineal                       │ N = 1,000: las 1,000 claves se encuentran y    │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 31 │ Secuencial                                 │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 32 │ Secuencial con centinela                   │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 33 │ Binaria iterativa                          │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 34 │ Hash · encadenamiento                      │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 35 │ Hash · doble dispersión                    │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 36 │ Hash · sondeo lineal                       │ N = 25,000: las 25,000 claves se encuentran y  │ ✔ PASA    │                                               │
│    │                                            │ 500 ausentes no                                │           │                                               │
│ 37 │ Secuencial / Binaria                       │ arreglo vacío: no encuentra y no lanza         │ ✔ PASA    │                                               │
│    │                                            │ excepción                                      │           │                                               │
│ 38 │ Secuencial con centinela                   │ fallida en n = 5: 5 comparaciones de clave     │ ✔ PASA    │ estándar: 5 clave + 6 control · centinela: 6  │
│    │                                            │ como la estándar (+1 del centinela), pero 1 de │           │ clave + 1 control                             │
│    │                                            │ control en lugar de 6                          │           │                                               │
│ 39 │ Binaria                                    │ N = 100 000: nunca más de ⌊log₂ n⌋ + 1 = 17    │ ✔ PASA    │ máximo observado = 17                         │
│    │                                            │ iteraciones                                    │           │                                               │
│ 40 │ Binaria                                    │ punto medio seguro con bajo = 2³¹ − 3, alto =  │ ✔ PASA    │ seguro = 2147483646, ingenuo = -2             │
│    │                                            │ 2³¹ − 1 (la forma ingenua desborda)            │           │                                               │
│ 41 │ Binaria                                    │ lower_bound/upper_bound con duplicados: [2]    │ ✔ PASA    │                                               │
│    │                                            │ ocupa 1..3, rango [2, 5] = 5 elementos         │           │                                               │
│ 42 │ Direccionamiento abierto (Lineal)          │ tras eliminar 16 (lápida), 38 se sigue         │ ✔ PASA    │ Count = 4, lápidas = 0                        │
│    │                                            │ encontrando; 16 no; la lápida se reutiliza     │           │                                               │
│ 43 │ Direccionamiento abierto (DobleDispersion) │ tras eliminar 16 (lápida), 38 se sigue         │ ✔ PASA    │ Count = 4, lápidas = 0                        │
│    │                                            │ encontrando; 16 no; la lápida se reutiliza     │           │                                               │
│ 44 │ Encadenamiento (string, polinómico)        │ 200 inserciones desde m = 3: rehashing         │ ✔ PASA    │ m = 331, α = 0.60, rehashings = 6             │
│    │                                            │ automático, α ≤ 1, actualización de una clave  │           │                                               │
│    │                                            │ existente                                      │           │                                               │
│ 45 │ Función hash · Division                    │ 3 000 claves en ambas tablas: todas se         │ ✔ PASA    │ cadena máx. = 5                               │
│    │                                            │ encuentran, 200 ausentes no                    │           │                                               │
│ 46 │ Función hash · Multiplicacion              │ 3 000 claves en ambas tablas: todas se         │ ✔ PASA    │ cadena máx. = 6                               │
│    │                                            │ encuentran, 200 ausentes no                    │           │                                               │
│ 47 │ Función hash · Plegamiento                 │ 3 000 claves en ambas tablas: todas se         │ ✔ PASA    │ cadena máx. = 9                               │
│    │                                            │ encuentran, 200 ausentes no                    │           │                                               │
│ 48 │ Función hash · MitadCuadrado               │ 3 000 claves en ambas tablas: todas se         │ ✔ PASA    │ cadena máx. = 6                               │
│    │                                            │ encuentran, 200 ausentes no                    │           │                                               │
╰────┴────────────────────────────────────────────┴────────────────────────────────────────────────┴───────────┴───────────────────────────────────────────────╯
✔ 48/48 verificaciones aprobadas.
$ echo $?
0
```

</div>

## Anexo C: búsqueda paso a paso y demostración de tabla hash

`dotnet run -- --paso-a-paso 1000 exitosa`. El tiempo es el de una sola llamada, después de una llamada de calentamiento; en búsquedas de decenas de ns domina el ruido, por eso el experimento mide lotes:

```text
── Buscar 614,156,963 en N = 1,000 (existe) ────────────────────────────────────────────────────────────────────────────────────────────────────────────────────
╭──────────────────────────┬───────────────────┬───────────────┬────────────────────┬─────────────┬──────────╮
│ Método                   │ Resultado         │ Comparaciones │ Iteraciones/sondas │ Control i<n │   Tiempo │
├──────────────────────────┼───────────────────┼───────────────┼────────────────────┼─────────────┼──────────┤
│ Secuencial               │ encontrado en 278 │           279 │                279 │         279 │ 180.0 ns │
│ Secuencial con centinela │ encontrado en 278 │           279 │                279 │           1 │ 120.0 ns │
│ Binaria iterativa        │ encontrado en 284 │            10 │                 10 │          11 │ 12.41 µs │
│ Hash · encadenamiento    │ encontrado en 270 │             1 │                  2 │           1 │  6.79 µs │
│ Hash · doble dispersión  │ encontrado en 270 │             1 │                  1 │           1 │  80.0 ns │
│ Hash · sondeo lineal     │ encontrado en 931 │             1 │                  1 │           1 │  30.0 ns │
╰──────────────────────────┴───────────────────┴───────────────┴────────────────────┴─────────────┴──────────╯
Pasos
├── Secuencial (60 pasos+, se muestran 8)
│   ├── [0] 1349154724  distinto → siguiente
│   ├── [1] 1022125957  distinto → siguiente
│   ├── [2] 1012594462  distinto → siguiente
│   ├── [3] 493160795  distinto → siguiente
│   ├── [4] 2082868415  distinto → siguiente
│   ├── [5] 1209991731  distinto → siguiente
│   ├── [6] 970202542  distinto → siguiente
│   ├── [7] 661158771  distinto → siguiente
│   └── … 52+ pasos más
├── Secuencial con centinela (60 pasos+, se muestran 8)
│   ├── [0] 1349154724  distinto → siguiente
│   ├── [1] 1022125957  distinto → siguiente
│   ├── [2] 1012594462  distinto → siguiente
│   ├── [3] 493160795  distinto → siguiente
│   ├── [4] 2082868415  distinto → siguiente
│   ├── [5] 1209991731  distinto → siguiente
│   ├── [6] 970202542  distinto → siguiente
│   ├── [7] 661158771  distinto → siguiente
│   └── … 52+ pasos más
├── Binaria iterativa (10 pasos)
│   ├── [499] 1084542747  [0, 999] (tamaño 1000) · mayor → izquierda [0, 498]
│   ├── [249] 546570453  [0, 498] (tamaño 499) · menor → derecha [250, 498]
│   ├── [374] 820024897  [250, 498] (tamaño 249) · mayor → izquierda [250, 373]
│   ├── [311] 664101569  [250, 373] (tamaño 124) · mayor → izquierda [250, 310]
│   ├── [280] 604993486  [250, 310] (tamaño 61) · menor → derecha [281, 310]
│   ├── [295] 633668867  [281, 310] (tamaño 30) · mayor → izquierda [281, 294]
│   ├── [287] 619459142  [281, 294] (tamaño 14) · mayor → izquierda [281, 286]
│   ├── [283] 610063619  [281, 286] (tamaño 6) · menor → derecha [284, 286]
│   └── … 2 pasos más
├── Hash · encadenamiento (2 pasos)
│   ├── [270]   h(614156963) = 614156963 mod 1597 = 270 → cubeta 270
│   └── [270] 614156963  nodo 1: ¡igual! → encontrado
├── Hash · doble dispersión (1 pasos)
│   └── [270] 614156963  h₁ = 614156963 mod 1597 = 270, h₂ = 1 + 614156963 mod 1596 = 204 · ¡igual! → encontrado
└── Hash · sondeo lineal (1 pasos)
    └── [931] 614156963  h₁ = 614156963 mod 3203 = 931 · ¡igual! → encontrado
```

`dotnet run -- --demo-hash`:

```text
                                         Inserción de las claves (m = 11, h₁ = k mod 11)                                          
╭───────┬────┬───────────────────────────────────┬───────────────────────────────────────┬───────────────────────────────────────╮
│ Clave │ h₁ │ Encadenamiento                    │ Doble dispersión (h₂ = 1 + k mod 10)  │ Sondeo lineal                         │
├───────┼────┼───────────────────────────────────┼───────────────────────────────────────┼───────────────────────────────────────┤
│ 5     │ 5  │ cubeta libre                      │ 0 colisión(es), 1 sonda(s) → celda 5  │ 0 colisión(es), 1 sonda(s) → celda 5  │
│ 16    │ 5  │ colisión → al inicio de la cadena │ 1 colisión(es), 2 sonda(s) → celda 1  │ 1 colisión(es), 2 sonda(s) → celda 6  │
│ 27    │ 5  │ colisión → al inicio de la cadena │ 1 colisión(es), 2 sonda(s) → celda 2  │ 2 colisión(es), 3 sonda(s) → celda 7  │
│ 38    │ 5  │ colisión → al inicio de la cadena │ 1 colisión(es), 2 sonda(s) → celda 3  │ 3 colisión(es), 4 sonda(s) → celda 8  │
│ 3     │ 3  │ cubeta libre                      │ 1 colisión(es), 2 sonda(s) → celda 7  │ 0 colisión(es), 1 sonda(s) → celda 3  │
│ 14    │ 3  │ colisión → al inicio de la cadena │ 1 colisión(es), 2 sonda(s) → celda 8  │ 1 colisión(es), 2 sonda(s) → celda 4  │
│ 9     │ 9  │ cubeta libre                      │ 0 colisión(es), 1 sonda(s) → celda 9  │ 0 colisión(es), 1 sonda(s) → celda 9  │
│ 21    │ 10 │ cubeta libre                      │ 0 colisión(es), 1 sonda(s) → celda 10 │ 0 colisión(es), 1 sonda(s) → celda 10 │
│ 60    │ 5  │ colisión → al inicio de la cadena │ 1 colisión(es), 2 sonda(s) → celda 6  │ 6 colisión(es), 7 sonda(s) → celda 0  │
╰───────┴────┴───────────────────────────────────┴───────────────────────────────────────┴───────────────────────────────────────╯
╭──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ Encadenamiento separado (α = 0.82)                                                                                                                           │
│ ├── [ 0] → null                                                                                                                                              │
│ ├── [ 1] → null                                                                                                                                              │
│ ├── [ 2] → null                                                                                                                                              │
│ ├── [ 3] → 14 → 3 → null                                                                                                                                     │
│ ├── [ 4] → null                                                                                                                                              │
│ ├── [ 5] → 60 → 38 → 27 → 16 → 5 → null                                                                                                                      │
│ ├── [ 6] → null                                                                                                                                              │
│ ├── [ 7] → null                                                                                                                                              │
│ ├── [ 8] → null                                                                                                                                              │
│ ├── [ 9] → 9 → null                                                                                                                                          │
│ └── [10] → 21 → null                                                                                                                                         │
╰──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
          Estado tras insertar 9 claves (α = 9/11 ≈ 0.82)                                                                                                       
╭─────────────┬────┬────┬────┬────┬────┬───┬────┬────┬────┬───┬────╮                                                                                            
│ Celda       │ 0  │ 1  │ 2  │ 3  │ 4  │ 5 │ 6  │ 7  │ 8  │ 9 │ 10 │                                                                                            
├─────────────┼────┼────┼────┼────┼────┼───┼────┼────┼────┼───┼────┤                                                                                            
│ Doble disp. │ ·  │ 16 │ 27 │ 38 │ ·  │ 5 │ 60 │ 3  │ 14 │ 9 │ 21 │                                                                                            
│ Lineal      │ 60 │ ·  │ ·  │ 3  │ 14 │ 5 │ 16 │ 27 │ 38 │ 9 │ 21 │                                                                                            
╰─────────────┴────┴────┴────┴────┴────┴───┴────┴────┴────┴───┴────╯                                                                                            
Eliminar 16 → en encadenamiento se quita el nodo; en direccionamiento abierto la celda queda como lápida †.
╭──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ Encadenamiento separado (α = 0.73)                                                                                                                           │
│ ├── [ 0] → null                                                                                                                                              │
│ ├── [ 1] → null                                                                                                                                              │
│ ├── [ 2] → null                                                                                                                                              │
│ ├── [ 3] → 14 → 3 → null                                                                                                                                     │
│ ├── [ 4] → null                                                                                                                                              │
│ ├── [ 5] → 60 → 38 → 27 → 5 → null                                                                                                                           │
│ ├── [ 6] → null                                                                                                                                              │
│ ├── [ 7] → null                                                                                                                                              │
│ ├── [ 8] → null                                                                                                                                              │
│ ├── [ 9] → 9 → null                                                                                                                                          │
│ └── [10] → 21 → null                                                                                                                                         │
╰──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
                         Tras eliminar 16                                                                                                                       
╭─────────────┬────┬───┬────┬────┬────┬───┬────┬────┬────┬───┬────╮                                                                                             
│ Celda       │ 0  │ 1 │ 2  │ 3  │ 4  │ 5 │ 6  │ 7  │ 8  │ 9 │ 10 │                                                                                             
├─────────────┼────┼───┼────┼────┼────┼───┼────┼────┼────┼───┼────┤                                                                                             
│ Doble disp. │ ·  │ † │ 27 │ 38 │ ·  │ 5 │ 60 │ 3  │ 14 │ 9 │ 21 │                                                                                             
│ Lineal      │ 60 │ · │ ·  │ 3  │ 14 │ 5 │ †  │ 27 │ 38 │ 9 │ 21 │                                                                                             
╰─────────────┴────┴───┴────┴────┴────┴───┴────┴────┴────┴───┴────╯                                                                                             
Buscar 38 · Encadenamiento: 2 comparación(es), 3 sonda(s)
   → h(38) = 38 mod 11 = 5 → cubeta 5
   → nodo 1: distinto → siguiente nodo
   → nodo 2: ¡igual! → encontrado
Buscar 38 · Doble dispersión: 2 comparación(es), 2 sonda(s)
   → h₁ = 38 mod 11 = 5, h₂ = 1 + 38 mod 10 = 9 · ocupada por otra clave → colisión
   → sonda 1: (5 + 9) mod 11 = 3 · ¡igual! → encontrado
Buscar 38 · Sondeo lineal: 3 comparación(es), 4 sonda(s)
   → h₁ = 38 mod 11 = 5 · ocupada por otra clave → colisión
   → sonda 1: (5 + 1) mod 11 = 6 · lápida → continuar
   → sonda 2: (6 + 1) mod 11 = 7 · ocupada por otra clave → colisión
   → sonda 3: (7 + 1) mod 11 = 8 · ¡igual! → encontrado
```

</div>
