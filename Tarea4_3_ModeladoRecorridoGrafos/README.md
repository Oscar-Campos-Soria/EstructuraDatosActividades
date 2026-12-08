# Tarea 4.3 — Modelado y Recorrido de Grafos (Dijkstra)

**Sistema de Optimización de Rutas de Distribución Logística** · .NET 10 · C# · Graphviz · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 4:** Estructuras no lineales · **Alumno:** Oscar Uriel Campos Soria

Este proyecto modela como **grafo ponderado no dirigido** una red de **10 centros de distribución** del noreste de México:

> Monclova, Sabinas, Piedras Negras, Nuevo Laredo, Monterrey, Saltillo, Torreón, Zacatecas, San Luis Potosí y Matehuala

La red tiene **16 tramos carreteros** (km). Sobre ella se calcula la ruta óptima con el **algoritmo de Dijkstra**, implementado desde cero y sin bibliotecas de grafos. El programa registra la **traza completa** de cada ejecución.

Reporte formal: [`Reporte_Practica_4_3.md`](Reporte_Practica_4_3.md) y [`Reporte_Practica_4_3.pdf`](Reporte_Practica_4_3.pdf). Contiene:

- portada, planteamiento y formulación matemática;
- el grafo en SVG y en ASCII;
- la lista y la matriz de adyacencia;
- la traza detallada y los resultados de optimización, como la ciudad centro de la red y los ahorros frente a rutas alternativas.

Paquete de entrega: **`Tarea4_3_Solucion_Oscar_Campos.zip`** (código fuente limpio + este README + el reporte en PDF).

---

## Requisitos y uso

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | Ninguno |
| Graphviz (opcional) | Solo para convertir la salida `--dot` en SVG (`sudo dnf install graphviz`) |

```bash
cd Tarea4_3_ModeladoRecorridoGrafos
dotnet build                          # 0 Advertencia(s), 0 Errores
dotnet run                            # Menú interactivo
dotnet run -- --demo                  # Topología + lista + matriz + traza completa + rutas + todos los pares
dotnet run -- --pruebas               # 15 pruebas de validación (exit code 0 = todas pasan)
dotnet run -- --dot                   # Grafo en lenguaje DOT
dotnet run -- --dot MCV               #   … resaltando el árbol de caminos mínimos desde MCV
dotnet run -- --dot MCV SLP | neato -Tsvg -o ruta.svg   # … resaltando la ruta óptima MCV → SLP
```

### Menú

| Opción | Acción |
|---|---|
| 1 | Mapa/topología ASCII, \|V\|, \|E\|, densidad y grados |
| 2 | Lista de adyacencia |
| 3 | Matriz de adyacencia |
| 4 | **Ruta óptima entre dos ciudades**: traza de relajaciones, tabla de iteraciones y detalle tramo por tramo con km, acumulado, vía y tiempo. Usa parada temprana |
| 5 | **Traza completa de Dijkstra** desde un origen hacia todos los destinos |
| 6 | Tabla de rutas óptimas desde un origen (árbol de caminos mínimos) |
| 7 | Matriz de distancias mínimas entre todos los pares |
| 8 | Pruebas de validación |

Las ciudades se pueden escribir por **número**, **clave** (`MCV`) o **nombre** (`Torreón`).

---

## Arquitectura

```text
Tarea4_3_ModeladoRecorridoGrafos/
├── Program.cs                    # menú | --demo | --pruebas | --dot [ORIGEN [DESTINO]]
├── Grafos/
│   ├── GrafoPonderado.cs         # Vertice, Arista; lista de adyacencia (primaria) + matriz bajo demanda
│   ├── AlgoritmoDijkstra.cs      # Dijkstra O(V²) con traza; con montículo (verificación); Floyd–Warshall
│   └── ExportadorDot.cs          # Exportación a Graphviz con ruta o árbol resaltado
├── Datos/
│   └── RedLogistica.cs           # 10 ciudades, 16 tramos con vía, mapa ASCII, tiempo a 80 km/h
├── UI/
│   ├── Consola.cs · VistasGrafo.cs · MenuPrincipal.cs · PruebasGrafo.cs
├── diagramas/                    # red_logistica, arbol_caminos_minimos_MCV, ruta_MCV_SLP, clases_grafo (.dot + .svg)
├── Reporte_Practica_4_3.md / .pdf
└── Tarea4_3_Solucion_Oscar_Campos.zip
```

<p align="center"><img src="diagramas/ruta_MCV_SLP.svg" alt="Ruta óptima Monclova → San Luis Potosí" width="60%"></p>

### Resultados clave

| Consulta | Ruta óptima | km | Tiempo |
|---|---|---:|---:|
| Monclova → San Luis Potosí | MCV → SAL → MAT → SLP | 640 | 8:00 h |
| Nuevo Laredo → Torreón | NLD → MTY → SAL → TRC | 585 | 7:18 h |
| Piedras Negras → Zacatecas | PNG → SAB → MCV → SAL → ZAC | 805 | 10:03 h |
| Monterrey → San Luis Potosí | MTY → MAT → SLP (alterna vía Linares) | 520 | 6:30 h |

Saltillo es el **centro** del grafo (excentricidad mínima de 450 km) y su **mediana** (suma mínima de 2 680 km). El diámetro de la red es de **885 km** (Piedras Negras ↔ San Luis Potosí).

> Las distancias son aproximaciones por carretera con fines académicos. Se pueden editar en `Datos/RedLogistica.cs`.

---

## Paquete `.zip`

```bash
unzip -l Tarea4_3_Solucion_Oscar_Campos.zip
```

Contenido (12 archivos: 10 `.cs`, el `.csproj`, este `README.md` y `Reporte_Practica_4_3.pdf`; sin `bin/` ni `obj/`):

```text
Tarea4_3_ModeladoRecorridoGrafos/Datos/RedLogistica.cs
Tarea4_3_ModeladoRecorridoGrafos/Grafos/AlgoritmoDijkstra.cs
Tarea4_3_ModeladoRecorridoGrafos/Grafos/ExportadorDot.cs
Tarea4_3_ModeladoRecorridoGrafos/Grafos/GrafoPonderado.cs
Tarea4_3_ModeladoRecorridoGrafos/Program.cs
Tarea4_3_ModeladoRecorridoGrafos/README.md
Tarea4_3_ModeladoRecorridoGrafos/Reporte_Practica_4_3.pdf
Tarea4_3_ModeladoRecorridoGrafos/Tarea4_3_ModeladoRecorridoGrafos.csproj
Tarea4_3_ModeladoRecorridoGrafos/UI/Consola.cs
Tarea4_3_ModeladoRecorridoGrafos/UI/MenuPrincipal.cs
Tarea4_3_ModeladoRecorridoGrafos/UI/PruebasGrafo.cs
Tarea4_3_ModeladoRecorridoGrafos/UI/VistasGrafo.cs
```

---

## Evidencia de pruebas (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea4_3_ModeladoRecorridoGrafos -> ./Tarea4_3_ModeladoRecorridoGrafos/bin/Debug/net10.0/Tarea4_3_ModeladoRecorridoGrafos.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Pruebas de validación (`dotnet run -- --pruebas`)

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

### Demostración completa (`dotnet run -- --demo`)

<details>
<summary>Ver salida completa: topología, lista, matriz, traza, rutas, todos los pares</summary>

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

</details>

### Sesión interactiva (entrada redirigida)

```bash
printf '4\nNLD\nTorreón\n6\nSLP\n4\n4\nXYZ\n8\n0\n' | dotnet run
```

<details>
<summary>Ver salida completa</summary>

```text
════════════════════════════════════════════════════════════════════════════════
  TAREA 4.3 · OPTIMIZACIÓN DE RUTAS LOGÍSTICAS · Dijkstra · |V| = 10, |E| = 16
════════════════════════════════════════════════════════════════════════════════
  1. Mapa / topología de la red
  2. Lista de adyacencia
  3. Matriz de adyacencia
  4. Ruta óptima entre dos ciudades (con traza)
  5. Traza completa de Dijkstra desde un origen (todos los destinos)
  6. Tabla de rutas óptimas desde un origen
  7. Matriz de distancias mínimas (todos los pares)
  8. Pruebas de validación
  0. Salir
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
  1. Mapa / topología de la red
  2. Lista de adyacencia
  3. Matriz de adyacencia
  4. Ruta óptima entre dos ciudades (con traza)
  5. Traza completa de Dijkstra desde un origen (todos los destinos)
  6. Tabla de rutas óptimas desde un origen
  7. Matriz de distancias mínimas (todos los pares)
  8. Pruebas de validación
  0. Salir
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
  1. Mapa / topología de la red
  2. Lista de adyacencia
  3. Matriz de adyacencia
  4. Ruta óptima entre dos ciudades (con traza)
  5. Traza completa de Dijkstra desde un origen (todos los destinos)
  6. Tabla de rutas óptimas desde un origen
  7. Matriz de distancias mínimas (todos los pares)
  8. Pruebas de validación
  0. Salir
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
  1. Mapa / topología de la red
  2. Lista de adyacencia
  3. Matriz de adyacencia
  4. Ruta óptima entre dos ciudades (con traza)
  5. Traza completa de Dijkstra desde un origen (todos los destinos)
  6. Tabla de rutas óptimas desde un origen
  7. Matriz de distancias mínimas (todos los pares)
  8. Pruebas de validación
  0. Salir
Opción: 0
Fin del programa.
```

</details>
