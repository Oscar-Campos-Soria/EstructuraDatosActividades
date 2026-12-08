# Tarea 4.2 — Árbol Binario de Búsqueda

**ABB genérico implementado desde cero con nodos dinámicos** · .NET 10 · C# · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 4:** Estructuras no lineales · **Alumno:** Oscar Uriel Campos Soria

Aplicación de consola con:

1. **`NodoABB<T>`** (`Dato`, `Izquierdo`, `Derecho`, `T : IComparable<T>`) y **`ArbolBinarioBusqueda<T>`**, sin `SortedSet<T>` ni `SortedDictionary`.
2. **Inserción** iterativa con duplicados controlados (se rechazan sin modificar el árbol).
3. **Búsqueda** con ruta recorrida, número de comparaciones y nivel.
4. **Eliminación** con los **3 casos clásicos** (hoja, un hijo, dos hijos), usando **sucesor o predecesor inorden**.
5. Recorridos **preorden, inorden** (ascendente) y **postorden**, más por niveles.
6. Dibujo **jerárquico** y **vertical** en ASCII, altura, nodos, hojas y verificación de integridad.
7. **Menú interactivo** y **suite de 24 pruebas automatizadas**.

Reporte formal: [`Reporte_Pruebas_ABB.md`](Reporte_Pruebas_ABB.md) y [`Reporte_Pruebas_ABB.pdf`](Reporte_Pruebas_ABB.pdf). Incluye portada, algoritmos, diagrama de clases, figuras de los 3 casos de eliminación, complejidad y la salida real de todas las pruebas.

---

## Requisitos y uso

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | Ninguno |

```bash
cd Tarea4_2_ArbolBinarioBusqueda
dotnet build                 # 0 Advertencia(s), 0 Errores (TreatWarningsAsErrors = true)
dotnet run                   # Menú interactivo
dotnet run -- --pruebas      # Suite automatizada (exit code 0 = 24/24)
dotnet run -- --ayuda
```

### Menú

| Opción | Acción |
|---|---|
| 1 | Insertar uno o varios valores (`25 40 90`); informa el nivel, el padre, el lado y las comparaciones; rechaza duplicados y entradas no numéricas |
| 2 | Buscar: ruta `50 → 30 → 40 → 45`, comparaciones y nivel |
| 3 | Eliminar: informa el caso aplicado; con dos hijos se elige sucesor (1) o predecesor (2) |
| 4 | Recorridos: preorden, inorden, postorden y por niveles |
| 5 | Dibujo vertical y jerárquico |
| 6 | Estadísticas: nodos, hojas, internos, altura, mínimo, máximo, altura mínima/máxima teórica e integridad |
| 7 | Cargar el árbol de ejemplo `50 30 70 20 40 60 80 35 45 65` |
| 8 | Vaciar |
| 9 | Ejecutar la suite de pruebas |

---

## Arquitectura

```text
Tarea4_2_ArbolBinarioBusqueda/
├── Program.cs                       # menú | --pruebas | --ayuda
├── Estructuras/
│   ├── NodoABB.cs                   # nodo dinámico: Dato, Izquierdo, Derecho
│   ├── ArbolBinarioBusqueda.cs      # operaciones, recorridos, métricas, dibujo ASCII
│   └── Resultados.cs                # ResultadoInsercion/Busqueda/Eliminacion, CasoEliminacion, EstrategiaReemplazo
├── UI/
│   ├── Consola.cs                   # E/S con color; tolerante a pipes y EOF
│   ├── Vistas.cs                    # impresión de árbol, recorridos y estadísticas
│   ├── MenuPrincipal.cs             # menú interactivo
│   └── PruebasABB.cs                # 24 pruebas automatizadas (P-01 … P-24)
├── diagramas/                       # .dot/.svg: clases, árbol de ejemplo, casos 1-2-3 de eliminación
├── Reporte_Pruebas_ABB.md
└── Reporte_Pruebas_ABB.pdf
```

### API principal

| Miembro | Complejidad | Notas |
|---|---|---|
| `Insertar(T)` → `ResultadoInsercion` | O(h) | Iterativo; duplicado → `Insertado = false` |
| `Buscar(T)` → `ResultadoBusqueda<T>` | O(h) | `Nodo`, `Ruta`, `Comparaciones`, `Nivel` |
| `Contiene(T)`, `Minimo()`, `Maximo()` | O(h) | `Minimo`/`Maximo` lanzan `InvalidOperationException` si está vacío |
| `Eliminar(T, EstrategiaReemplazo)` → `ResultadoEliminacion<T>` | O(h) | `Caso` ∈ {Hoja, UnHijoIzquierdo, UnHijoDerecho, DosHijos, NoEncontrado} |
| `Preorden()`, `Inorden()`, `Postorden()`, `PorNiveles()` | Θ(n) | Devuelven `List<T>` |
| `Altura()`, `ContarNodos()`, `ContarHojas()` | Θ(n) | Altura en aristas: vacío = −1, solo raíz = 0 |
| `VerificarPropiedadABB()` | Θ(n) | Límites (mín, máx) heredados + conteo = `Count` |
| `DibujarJerarquico()`, `DibujarVertical()` | Θ(n) | ASCII con caracteres de caja |

h = altura: O(log n) si el árbol está balanceado y O(n) si degenera (lo demuestra la prueba P-22).

---

## Evidencia de pruebas (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea4_2_ArbolBinarioBusqueda -> ./Tarea4_2_ArbolBinarioBusqueda/bin/Debug/net10.0/Tarea4_2_ArbolBinarioBusqueda.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Suite automatizada (`dotnet run -- --pruebas`)

<details open>
<summary>Ver salida completa (24/24)</summary>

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

</details>

### Sesión interactiva (entrada redirigida)

```bash
printf '7\n2\n45\n2\n55\n1\n25 40 90 x\n3\n40\n1\n3\n20\n1\n3\n50\n2\n4\n6\n5\n0\n' | dotnet run
```

<details>
<summary>Ver salida completa</summary>

```text
═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 0 · altura: -1
═════════════════════════════════════════════════════════════════
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
Opción: 2
Valor a buscar: 45
  ✔ 45 encontrado en el nivel 3. Ruta: 50 → 30 → 40 → 45. Comparaciones: 4.

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
Opción: 2
Valor a buscar: 55
  ✘ 55 no existe. Ruta: 50 → 70 → 60 → null. Comparaciones: 3.

═════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 10 · altura: 3
═════════════════════════════════════════════════════════════════
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
Opción: 4
  Preorden  (R-I-D): 45 30 25 35 70 60 65 80 90
  Inorden   (I-R-D): 25 30 35 45 60 65 70 80 90   ← ascendente
  Postorden (I-D-R): 25 35 30 65 60 90 80 70 45
  Por niveles (BFS): 45 30 70 25 35 60 80 65 90

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
Opción: 6
  Nodos (Count) = 9   Nodos contados = 9   Hojas = 4   Internos = 5
  Altura = 3 (en aristas; niveles = 4)   Mínimo = 25   Máximo = 90
  Altura mínima posible para n = 9: ⌊log2 n⌋ = 3   ·   máxima (degenerado): n − 1 = 8
  Propiedad ABB verificada: OK

════════════════════════════════════════════════════════════════
  TAREA 4.2 · ÁRBOL BINARIO DE BÚSQUEDA · nodos: 9 · altura: 3
════════════════════════════════════════════════════════════════
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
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
  1. Insertar valores (uno o varios, separados por espacio o coma)
  2. Buscar un valor (ruta y comparaciones)
  3. Eliminar un valor (3 casos; sucesor o predecesor inorden)
  4. Recorridos: preorden, inorden, postorden y por niveles
  5. Ver árbol (vertical + jerárquico)
  6. Estadísticas e integridad
  7. Cargar árbol de ejemplo (50 30 70 20 40 60 80 35 45 65)
  8. Vaciar árbol
  9. Ejecutar suite de pruebas automatizadas
  0. Salir
Opción: 0
Fin del programa.
```

</details>
