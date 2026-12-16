# Tarea 6.2 — Evaluación Empírica de Métodos de Búsqueda

**Búsqueda secuencial, binaria y tablas hash propias, instrumentadas y medidas** · .NET 10 · C# · Spectre.Console · xUnit · Dashboard web · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 6:** Métodos de búsqueda · **Alumno:** Oscar Uriel Campos Soria

| Método | Implementación (desde cero) |
|---|---|
| Secuencial estándar / con centinela / con corte | `Algoritmos/BusquedaSecuencial.cs` |
| Binaria iterativa / recursiva / `lower_bound` / `upper_bound` | `Algoritmos/BusquedaBinaria.cs` (punto medio seguro `bajo + (alto − bajo) / 2`) |
| `TablaHashEncadenamiento<TClave,TValor>` | Listas enlazadas propias (`NodoHash`), *rehashing* a primo ≥ 2m |
| `TablaHashDireccionamientoAbierto<TClave,TValor>` | Doble dispersión o sondeo lineal, estados `Vacia`/`Ocupada`/`Borrada` (lápidas) |
| `FuncionesHash` | División, multiplicación (Knuth), plegamiento, mitad del cuadrado y polinómica para cadenas |

Cada búsqueda devuelve un `ResultadoBusqueda` con `Encontrado`, `IndiceOCuba`, **comparaciones de clave**, **iteraciones/sondas**, comparaciones de control (`i < n`) y tiempo. No se usa `Array.BinarySearch`, `Dictionary` ni `HashSet` como motor de búsqueda.

Reporte formal: [`Reporte_Practica_6_2.md`](Reporte_Practica_6_2.md) y [`Reporte_Practica_6_2.pdf`](Reporte_Practica_6_2.pdf). Incluye portada, arquitectura, funciones hash, tablas reales, gráficas vectoriales y el contraste con la teoría de la [Tarea 6.1](../Tarea6_1_CuadroComparativoBusqueda/).

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| NuGet | `Spectre.Console` 0.57.2; pruebas: `xunit` 2.9.3, `xunit.runner.visualstudio` 3.1.4, `Microsoft.NET.Test.Sdk` 17.14.1 |
| Navegador | Cualquiera moderno. Chart.js se carga de un CDN; **sin conexión** se usa un renderizador SVG propio |
| Gráficas del reporte (opcional) | `python3-matplotlib` |

## Uso

```bash
cd Tarea6_2_EvaluacionEmpiricaBusqueda
dotnet build                                    # 0 Advertencia(s), 0 Errores (TreatWarningsAsErrors)

# 1) TUI (menú con flechas ↑/↓ y Enter)
dotnet run -c Release

# 2) Dashboard web → http://localhost:5066
dotnet run -c Release -- --web                  # --puerto 5067 · --sin-navegador

# 3) Experimento completo (N = 1 000 · 10 000 · 50 000 · 100 000, K = 1 000, α = 0.25 … 0.90; ~5 s)
dotnet run -c Release -- --experimento          # exporta resultados/resultados_busqueda.{csv,json}
dotnet run -c Release -- --experimento --rapido                  # N = 1 000 y 10 000, K = 200
dotnet run -c Release -- --experimento --tamanos 5000,20000 --k 500 --sin-alfa

# 4) Pruebas
dotnet test Pruebas                             # 52 pruebas unitarias xUnit
dotnet run -- --pruebas                         # 48 verificaciones integradas (tabla Spectre)

# 5) Otros
dotnet run -- --paso-a-paso 1000 exitosa        # N [clave|exitosa|fallida]: contadores y pasos de los 6 métodos
dotnet run -- --demo-hash                       # m = 11: cubetas, celdas, colisiones y lápidas
dotnet run -- --fichas
dotnet run -- --ayuda
```

> Usa **`-c Release`** para medir tiempos. Las pruebas xUnit están en un proyecto aparte (`Pruebas/`), excluido de la compilación del ejecutable.

### TUI

| Opción | Qué hace |
|---|---|
| ▶ Experimento completo | 108 mediciones con **barra de progreso animada**, exportación CSV/JSON, tablas y `BarChart` |
| ⚡ Experimento rápido | N = 1 000 y 10 000, K = 200 |
| ⌕ Búsqueda paso a paso | Elige N (16, 1 000, 100 000) y una clave existente, ausente o manual; tabla de contadores y árbol de pasos |
| ▦ Demostración de tabla hash | m = 11: inserciones con colisiones, cadenas de encadenamiento, celdas de doble dispersión y sondeo lineal; elimina 16 (lápida †) y busca 38 |
| α Impacto del factor de carga | Solo el experimento de α, comparado con la teoría (verde = ±10 %) |
| ▤ Últimos resultados · ≡ Fichas · ✓ Verificación · ◎ Dashboard web | — |

En las tablas, por cada N, el tiempo **más rápido va en verde** y el **más lento en rojo**.

### Dashboard web (`--web`)

| Pestaña | Contenido |
|---|---|
| ⌕ **Búsqueda en vivo** | Elige N, consulta existente, ausente o manual, y ejecuta los 6 métodos. Para cada uno muestra comparaciones, sondas, control `i<n`, tiempo y la **lista de pasos animada** (posición, valor y decisión) |
| ▦ **Tabla hash** | Claves propias, eliminar y buscar con m = 11: cadenas y celdas con sus estados; resalta las celdas sondeadas, la encontrada y las lápidas |
| ▶ **Experimento y gráficas** | Ejecuta el experimento en segundo plano con barra de progreso; gráficas de comparaciones vs N (log-log), exitosas vs fallidas y α vs sondas (medido contra teoría); fichas teóricas; tabla; descarga **CSV/JSON** |

API: `POST /api/buscar`, `GET /api/demo-hash?claves=…&buscar=…&eliminar=…`, `POST /api/ejecutar`, `GET /api/estado`, `POST /api/cancelar`, `GET /api/resultados.csv|json`, `GET /api/algoritmos`.

---

## Arquitectura

```text
Tarea6_2_EvaluacionEmpiricaBusqueda/
├── Program.cs
├── Algoritmos/   ResultadoBusqueda · BusquedaSecuencial · BusquedaBinaria · FuncionesHash
│                 ITablaHash · TablaHashEncadenamiento · TablaHashDireccionamientoAbierto
├── Experimento/  Modelos · GeneradorClaves · Catalogo (IBuscador + teoría) · ExperimentoBusqueda · Exportador · VerificacionRapida
├── UI/           AplicacionTui · VistaResultados
├── Web/          ServidorDashboard · wwwroot/index.html
├── Pruebas/      proyecto xUnit: BusquedasTests · HashTests · ExperimentoTests
├── resultados/   resultados_busqueda.csv / .json (ejecución real)
├── diagramas/    clases_busqueda.svg + 4 gráficas SVG
└── Reporte_Practica_6_2.md / .pdf
```

---

## Resultados clave (N = 100 000, K = 1 000, Release, AMD Ryzen 5 3450U)

| Método | Exitosa: comparaciones · tiempo | Fallida: comparaciones · tiempo | Teoría (Tarea 6.1) |
|---|---:|---:|---|
| Secuencial | 49 029 · 16.27 µs | 100 000 · 32.42 µs | n/2 y n |
| Secuencial con centinela | 49 029 · 15.51 µs | 100 001 · 31.95 µs | igual, con 1 comparación de control |
| Binaria iterativa | **15.71** · 133 ns | **16.68** · 140 ns | log₂(n+1) − 1 = 15.61 y 16.61 |
| Hash · encadenamiento (α = 0.97) | 1.50 · 39 ns | 1.02 · 41 ns | 1 + α/2 = 1.49 y α = 0.97 |
| Hash · doble dispersión (α = 0.49) | 1.37 sondas · 36 ns | 1.97 sondas · 47 ns | 1.37 y 1.95 |
| Hash · sondeo lineal (α = 0.49) | 1.51 sondas · 36 ns | 2.42 sondas · 49 ns | 1.47 y 2.39 |

Factor de carga α = 0.90 (N = 50 000), búsquedas fallidas: encadenamiento 0.89 comparaciones (teoría 0.90), doble dispersión **9.83** sondas (teoría 9.96) y sondeo lineal **48.93** sondas (teoría 50.12).

Para regenerar las gráficas y las tablas del reporte (desde la raíz del repositorio):

```bash
python3 scripts/graficas/graficas_busqueda.py Tarea6_2_EvaluacionEmpiricaBusqueda/resultados/resultados_busqueda.json Tarea6_2_EvaluacionEmpiricaBusqueda/diagramas
python3 scripts/graficas/tablas_busqueda.py   Tarea6_2_EvaluacionEmpiricaBusqueda/resultados/resultados_busqueda.json
```

---

## Evidencia (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea6_2_EvaluacionEmpiricaBusqueda -> ./bin/Debug/net10.0/Tarea6_2_EvaluacionEmpiricaBusqueda.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores

$ dotnet build -c Release
  Tarea6_2_EvaluacionEmpiricaBusqueda -> ./bin/Release/net10.0/Tarea6_2_EvaluacionEmpiricaBusqueda.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Pruebas unitarias xUnit (`dotnet test Pruebas`)

<details>
<summary>Ver las 52 pruebas</summary>

```text
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Limites_ConDuplicados(clave: 5, inferior: 4, superior: 6)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Metodos_DevuelvenIndicesEnRango(metodo: Multiplicacion)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashEncadenamientoTests.Colisiones_YComparacionesEnLaCadena
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.OrdenadaConCorte_SeDetieneAntes
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Limites_ConDuplicados(clave: 0, inferior: 0, superior: 0)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Limites_ConDuplicados(clave: 3, inferior: 4, superior: 4)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Limites_ConDuplicados(clave: 10, inferior: 7, superior: 7)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Limites_ConDuplicados(clave: 2, inferior: 1, superior: 4)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Estandar_Exitosa_DevuelvePrimeraOcurrenciaYComparacionesExactas(clave: 51, indice: 6)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Estandar_Exitosa_DevuelvePrimeraOcurrenciaYComparacionesExactas(clave: 42, indice: 0)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashEncadenamientoTests.Eliminar_EnCualquierPosicionDeLaCadena
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Estandar_Exitosa_DevuelvePrimeraOcurrenciaYComparacionesExactas(clave: 7, indice: 1)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Centinela_NoReportaLaPosicionExtraComoEncontrada
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Vacio_NoEncuentraNiLanza
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Centinela_EliminaComparacionesDeControlYRestauraElArreglo
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaSecuencialTests.Estandar_Fallida_RecorreTodo
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Metodos_DevuelvenIndicesEnRango(metodo: MitadCuadrado)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.ExperimentoTests.Generador_ClavesDistintasFallidasAusentesYReproducible
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.IterativaYRecursiva_CoincidenConOraculo(n: 2)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Metodos_DevuelvenIndicesEnRango(metodo: Division)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Metodos_DevuelvenIndicesEnRango(metodo: Plegamiento)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Plegamiento_SumaGruposDeTresDigitos
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashEncadenamientoTests.Rehashing_ConservaClaves
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashEncadenamientoTests.Insertar_Existente_Actualiza
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Multiplicacion_RepartoUniformeConPotenciaDeDos
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.SiguientePrimo(n: 12, esperado: 13)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.SiguientePrimo(n: 100000, esperado: 100003)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.SiguientePrimo(n: 11, esperado: 11)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.SiguientePrimo(n: 0, esperado: 2)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.ValoresConocidos
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.FuncionesHashTests.Division_EsElResiduo
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.Aleatorio_CoincideConOraculo(sondeo: DobleDispersion)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashEncadenamientoTests.Aleatorio_CoincideConOraculo
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.Aleatorio_CoincideConOraculo(sondeo: Lineal)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.IterativaYRecursiva_CoincidenConOraculo(n: 65537)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.DobleDispersion_PasoPropio
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.FactorDeCargaInvalido_Lanza
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.Lineal_SecuenciaDeSondas
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.IterativaYRecursiva_CoincidenConOraculo(n: 10)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.Lapidas(sondeo: DobleDispersion)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.Lapidas(sondeo: Lineal)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.IterativaYRecursiva_CoincidenConOraculo(n: 1000)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.TablaHashDireccionamientoAbiertoTests.AlfaAlto_SinRedimensionar
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.IterativaYRecursiva_CoincidenConOraculo(n: 1)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Iteraciones_AcotadasPorLogaritmo(n: 100000, cota: 17)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Iteraciones_AcotadasPorLogaritmo(n: 1000, cota: 10)
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.Vacio_NoEncuentra
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.PuntoMedio_NoDesborda
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.BusquedaBinariaTests.ContarEnRango_CoincideConConteoLineal
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.ExperimentoTests.Exportador_CsvYJson
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.ExperimentoTests.Teoria_ValoresConocidos
  Correctas Tarea6_2_EvaluacionEmpiricaBusqueda.Pruebas.ExperimentoTests.ExperimentoPequeno_TodoVerificado [1 s]
La serie de pruebas se ejecutó correctamente.
Pruebas totales: 52
     Correcto: 52
 Tiempo total: 3.0913 Segundos
```

</details>

### Verificación integrada (`dotnet run -c Release -- --pruebas`)

<details>
<summary>Ver las 48 verificaciones</summary>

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

</details>

### Experimento completo (`dotnet run -c Release -- --experimento`)

<details open>
<summary>Ver salida completa (108 mediciones)</summary>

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

</details>

### Búsqueda paso a paso (`dotnet run -- --paso-a-paso 1000 exitosa`)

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

### Demostración de tabla hash (`dotnet run -- --demo-hash`)

<details>
<summary>Ver salida</summary>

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

</details>
