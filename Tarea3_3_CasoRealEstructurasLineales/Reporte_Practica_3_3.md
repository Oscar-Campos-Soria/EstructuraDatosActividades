<div class="portada">
<p class="inst">TECNOLÓGICO NACIONAL DE MÉXICO</p>
<p class="inst">Instituto Tecnológico de Monclova</p>
<p class="sub">&nbsp;</p>
<p class="sub">Materia: <b>Estructura de Datos</b></p>
<p class="sub">Unidad 3: <b>Estructuras Lineales</b></p>
<h1>Práctica 3.3 — Resolución de un caso real con estructuras lineales</h1>
<p class="sub">Sistema de Despacho y Control de Tráfico Aéreo<br>(aterrizajes y despegues)<br>Cola de prioridad dinámica + Pila de bitácora · C# / .NET 10</p>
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

# Reporte de la Práctica 3.3

## Índice

1. [Planteamiento del problema](#1-planteamiento-del-problema)
2. [Justificación técnica de la arquitectura](#2-justificación-técnica-de-la-arquitectura)
3. [Diseño de las estructuras](#3-diseño-de-las-estructuras)
4. [Diagrama de clases](#4-diagrama-de-clases)
5. [Análisis de complejidad](#5-análisis-de-complejidad)
6. [Casos de prueba documentados](#6-casos-de-prueba-documentados)
7. [Evidencia: simulación automática](#7-evidencia-simulación-automática)
8. [Conclusiones](#8-conclusiones)

---

## 1. Planteamiento del problema

Una torre de control recibe continuamente **solicitudes de aterrizaje y despegue** y solo puede autorizar **una operación a la vez por pista**, con una separación mínima entre operaciones (aquí, 2 minutos simulados). Atenderlas solo por orden de llegada (FIFO puro) es **inseguro**: una aeronave con combustible mínimo o una emergencia médica no puede esperar detrás de diez vuelos regulares. Atenderlas solo por urgencia, sin un criterio de desempate, es **injusto e impredecible** para los vuelos del mismo nivel.

El sistema debe:

1. **Registrar** solicitudes con un nivel de prioridad operacional:

   | Nivel | Significado | Ejemplos |
   |:---:|---|---|
   | **1** | Emergencia | MAYDAY por combustible, emergencia médica, falla técnica |
   | **2** | Vuelo comercial con retraso crítico | Pérdida de conexiones, límite de jornada de la tripulación |
   | **3** | Vuelo comercial regular | Operación en horario |
   | **4** | Carga / aviación privada | Paquetería, aviación general |

2. **Despachar** siempre el vuelo de **mayor prioridad**; entre vuelos del mismo nivel, el que **llegó primero** (estabilidad FIFO).
3. **Mostrar en tiempo real** la cola de espera en el orden exacto en que se atenderá.
4. **Registrar** cada operación autorizada en una bitácora para **consultar la última operación** y **revertirla o auditarla**. Por ejemplo, ante una aproximación frustrada (*go-around*) o un despegue abortado, el vuelo debe recuperar su turno.
5. Manejar con robustez los casos límite: cola vacía, bitácora vacía, códigos duplicados y prioridades inválidas.

**Restricción de la práctica:** la cola de prioridad debe construirse con **nodos enlazados propios**, sin `System.Collections.Generic.PriorityQueue`. Para reforzarlo, el proyecto se compila con `ImplicitUsings` desactivado, así que ningún archivo importa `System.Collections.Generic`.

---

## 2. Justificación técnica de la arquitectura

### 2.1 ¿Por qué una cola de prioridad para los vuelos pendientes?

El problema pide exactamente la semántica de una cola de prioridad: *extraer siempre el elemento de mayor urgencia*. Se evaluaron cinco alternativas:

| Alternativa | Encolar | Despachar | Mostrar en orden | FIFO dentro del nivel | Capacidad | Veredicto |
|---|---|---|---|---|---|---|
| Cola FIFO simple | O(1) | O(1) | O(n) | Sí | — | **Inválida**: ignora emergencias |
| Arreglo sin ordenar | O(1) | **O(n)** (buscar el mínimo) | O(n log n) (ordenar) | Requiere secuencia | Fija | Despacho lento |
| Arreglo ordenado | O(n) (desplazar) | O(1) (desde el final) | O(n) | Sí | **Fija → Overflow** | Riesgo de saturación |
| *Heap* binario (`PriorityQueue`) | O(log n) | O(log n) | **O(n log n)** (no está ordenado) | **No es estable** | Dinámica | Prohibido y no estable |
| **Lista enlazada ordenada (elegida)** | **O(n)** | **O(1)** | **O(n), ya ordenada** | **Sí, por construcción** | **Sin límite** | **Óptima para este dominio** |

Razones de la elección:

1. **El despacho, la operación crítica, es O(1).** El vuelo más urgente está siempre en el nodo `_frente`.
2. **Estabilidad natural.** Al insertar, se avanza mientras `siguiente.Prioridad <= nueva.Prioridad`, así que el vuelo nuevo queda *después* de los de su mismo nivel. Un *heap* binario no garantiza este orden sin agregar una clave compuesta.
3. **Visualización en tiempo real sin costo extra.** La lista ya está en el orden de despacho, así que mostrarla es un recorrido lineal. Un *heap* tendría que copiarse y ordenarse en cada consulta.
4. **Sin capacidad fija.** No hay Overflow: una ráfaga de desvíos por mal clima no "llena" la estructura, a diferencia de un arreglo estático.
5. **Tamaño realista pequeño.** Una torre maneja decenas de vuelos en espera, no millones. Con *n* ≈ 50, el O(n) de la inserción equivale a unas cuantas comparaciones de enteros, menos que el costo de la entrada del operador. Para *n* muy grande convendría un *heap* con clave `(prioridad, secuencia)` (ver conclusiones).
6. **Reinserción precisa.** Revertir un despacho requiere colocar el vuelo **al frente de su grupo**, no al final. En la lista basta cambiar `<=` por `<` en la condición de avance (`ReinsertarAlFrenteDeSuPrioridad`).

### 2.2 ¿Por qué una pila para la bitácora?

Las consultas sobre el historial son del tipo **"¿qué fue lo último que se hizo?"** y **"deshacer lo último"**. Esa es la definición de **LIFO**:

| Requisito | Operación de pila | Costo |
|---|---|---|
| Registrar el despacho recién autorizado | `Apilar` (Push) | O(1) |
| Consultar la última operación (auditoría) | `VerCima` (Peek) | O(1) |
| Revertir el último despacho (*go-around*, despegue abortado) | `Desapilar` (Pop) + reinsertar en la cola | O(1) + O(n) |
| Listar el historial de lo más reciente a lo más antiguo | Recorrido desde la cima | O(n) |

Solo puede revertirse **la operación más reciente**. Esta es una regla de seguridad deliberada: el estado de la pista y del espacio aéreo ya cambió con las operaciones posteriores. La pila **impone la regla estructuralmente**, porque no hay forma de "sacar" una operación intermedia.

Es **dinámica** (nodos enlazados) porque la cantidad de operaciones de una jornada no se conoce de antemano, y así nunca hay Overflow.

### 2.3 Flujo de datos entre las dos estructuras

```text
   RegistrarVuelo()                 DespacharSiguiente()                  RevertirUltimoDespacho()
        │                                  │                                        │
        ▼                                  ▼                                        ▼
 ┌──────────────────────┐  Desencolar O(1) ┌──────────────────────┐  Desapilar O(1)  │
 │ ColaPrioridadVuelos   │ ───────────────▶ │ PilaBitacoraOperac.  │ ────────────────┘
 │ (pendientes, orden.)  │                  │ (despachados, LIFO)  │        │
 └──────────────────────┘ ◀──────────────── └──────────────────────┘        │
        ▲              ReinsertarAlFrenteDeSuPrioridad O(n)                   │
        └─────────────────────────────────────────────────────────────────────┘
```

Un vuelo está **en la cola** o **en la cima/historial de la pila**, nunca en ambas. `TorreDeControl` es la única clase que mueve vuelos entre ellas, así que la invariante se conserva.

---

## 3. Diseño de las estructuras

### 3.1 `ColaPrioridadVuelos` · lista simplemente enlazada ordenada

```text
 _frente
   │
   ▼
 ┌────────────┐   ┌────────────┐   ┌────────────┐   ┌────────────┐   ┌────────────┐
 │ UA990  P1  │──▶│ VB3301 P2  │──▶│ VB1120 P3  │──▶│ AM077  P3  │──▶│ FX220  P4  │──▶ XA-JRM(P4) ──▶ null
 │ seq 7      │   │ seq 8      │   │ seq 3      │   │ seq 6      │   │ seq 2      │
 └────────────┘   └────────────┘   └────────────┘   └────────────┘   └────────────┘
   Desencolar()                      ◀── mismo nivel: orden de llegada (seq) ──▶
   toma este nodo O(1)
```

**Algoritmo de `Encolar(v)` (inserción estable):**

```text
v.Secuencia ← siguienteSecuencia++
si frente = null  o  v.Prioridad < frente.Prioridad:      // más urgente que todos
    nuevo.Siguiente ← frente;  frente ← nuevo
si no:
    actual ← frente
    mientras actual.Siguiente ≠ null y actual.Siguiente.Prioridad ≤ v.Prioridad:
        actual ← actual.Siguiente                          // ≤ : salta a los de su mismo nivel
    nuevo.Siguiente ← actual.Siguiente;  actual.Siguiente ← nuevo
Cantidad++
```

`ReinsertarAlFrenteDeSuPrioridad(v)` es idéntico, pero con `≤` → `<` en ambas comparaciones: el vuelo queda **antes** de los de su mismo nivel.

### 3.2 `PilaBitacoraOperaciones` · pila enlazada

```text
 _cima ──▶ ┌──────────────┐
           │ OP-009 XA-JRM │  ← VerCima() / Desapilar()  O(1)
           └──────┬───────┘
                  ▼ Abajo
           ┌──────────────┐
           │ OP-008 FX220  │
           └──────┬───────┘
                  ▼
                 ...
                  ▼
           ┌──────────────┐
           │ OP-001 Y4512  │  ← fondo (primera operación del turno)
           └──────┬───────┘
                  ▼
                 null
```

### 3.3 Organización del proyecto

```text
Tarea3_3_CasoRealEstructurasLineales/
├── Program.cs                        # Entrada: menú | --simulacion | --pruebas
├── Modelo/
│   ├── Enumeraciones.cs              # NivelPrioridad (1-4), TipoOperacion, etiquetas
│   ├── Vuelo.cs                      # Solicitud validada (código, prioridad, secuencia…)
│   └── RegistroOperacion.cs          # Entrada de bitácora (folio, pista, hora, espera)
├── Estructuras/
│   ├── ColaPrioridadVuelos.cs        # NodoVuelo + cola de prioridad enlazada ordenada
│   └── PilaBitacoraOperaciones.cs    # NodoOperacion + pila enlazada
├── Servicios/
│   └── TorreDeControl.cs             # Reglas de negocio: registrar, despachar, revertir
└── UI/
    ├── Consola.cs                    # E/S tolerante a entrada redirigida (pipes)
    ├── Vistas.cs                     # Tablas: cola, bitácora, estadísticas
    ├── MenuPrincipal.cs              # Menú interactivo
    ├── Simulacion.cs                 # Escenario automático determinista
    └── PruebasAutomatizadas.cs       # CP-01 … CP-12
```

---

## 4. Diagrama de clases

### 4.1 Mermaid

```mermaid
classDiagram
    direction LR

    class Program {
        +Main(string[] args) int
    }
    class MenuPrincipal {
        <<static>>
        +Ejecutar() void
    }
    class Simulacion {
        <<static>>
        +Ejecutar() void
    }
    class PruebasAutomatizadas {
        <<static>>
        +Ejecutar() bool
    }
    class Vistas {
        <<static>>
        +MostrarCola(TorreDeControl) void
        +MostrarBitacora(TorreDeControl) void
        +MostrarUltimaOperacion(TorreDeControl) void
        +MostrarEstadisticas(TorreDeControl) void
    }

    class TorreDeControl {
        +int MinutosPorOperacion$
        +string PistaAterrizajes$
        +string PistaDespegues$
        -int _folio
        +ColaPrioridadVuelos Cola
        +PilaBitacoraOperaciones Bitacora
        +TimeOnly Reloj
        +RegistrarVuelo(codigo, aerolinea, tipo, prioridad, ruta, motivo) Resultado
        +DespacharSiguiente() Resultado
        +UltimaOperacion() RegistroOperacion
        +RevertirUltimoDespacho() Resultado
        +AvanzarReloj(int minutos) void
    }
    class Resultado {
        <<record struct>>
        +bool Exito
        +string Mensaje
    }

    class ColaPrioridadVuelos {
        -NodoVuelo _frente
        -long _siguienteSecuencia
        +int Cantidad
        +bool EstaVacia
        +Encolar(Vuelo vuelo) void
        +ReinsertarAlFrenteDeSuPrioridad(Vuelo vuelo) void
        +Desencolar() Vuelo
        +TryDesencolar(out Vuelo vuelo) bool
        +VerSiguiente() Vuelo
        +BuscarPorCodigo(string codigo) Vuelo
        +ContarPorPrioridad(NivelPrioridad p) int
        +ObtenerInstantanea() Vuelo[]
    }
    class NodoVuelo {
        +Vuelo Vuelo
        +NodoVuelo Siguiente
    }

    class PilaBitacoraOperaciones {
        -NodoOperacion _cima
        +int Cantidad
        +bool EstaVacia
        +Apilar(RegistroOperacion r) void
        +Desapilar() RegistroOperacion
        +VerCima() RegistroOperacion
        +ObtenerInstantanea() RegistroOperacion[]
    }
    class NodoOperacion {
        +RegistroOperacion Registro
        +NodoOperacion Abajo
    }

    class Vuelo {
        +string Codigo
        +string Aerolinea
        +TipoOperacion Tipo
        +NivelPrioridad Prioridad
        +string Ruta
        +string Motivo
        +TimeOnly HoraSolicitud
        +long Secuencia
    }
    class RegistroOperacion {
        +int NumeroOperacion
        +Vuelo Vuelo
        +string Pista
        +TimeOnly HoraDespacho
        +int EsperaMinutos
    }
    class NivelPrioridad {
        <<enumeration>>
        Emergencia = 1
        RetrasoCritico = 2
        Regular = 3
        CargaPrivada = 4
    }
    class TipoOperacion {
        <<enumeration>>
        Aterrizaje
        Despegue
    }

    Program ..> MenuPrincipal
    Program ..> Simulacion
    Program ..> PruebasAutomatizadas
    MenuPrincipal ..> TorreDeControl
    MenuPrincipal ..> Vistas
    Simulacion ..> TorreDeControl
    Simulacion ..> Vistas
    PruebasAutomatizadas ..> TorreDeControl
    Vistas ..> TorreDeControl
    TorreDeControl ..> Resultado
    TorreDeControl *-- "1" ColaPrioridadVuelos
    TorreDeControl *-- "1" PilaBitacoraOperaciones
    ColaPrioridadVuelos *-- "0..*" NodoVuelo
    NodoVuelo --> "0..1" NodoVuelo : Siguiente
    NodoVuelo --> "1" Vuelo
    PilaBitacoraOperaciones *-- "0..*" NodoOperacion
    NodoOperacion --> "0..1" NodoOperacion : Abajo
    NodoOperacion --> "1" RegistroOperacion
    RegistroOperacion --> "1" Vuelo
    Vuelo --> NivelPrioridad
    Vuelo --> TipoOperacion
```

### 4.2 Diagrama ASCII

```text
                    ┌───────────────────────┐
                    │        Program        │
                    │ +Main(args): int      │
                    └───────────┬───────────┘
              usa ┌─────────────┼───────────────────┐ usa
                  ▼             ▼                   ▼
        ┌──────────────┐ ┌──────────────┐ ┌──────────────────────┐      ┌──────────────────────────┐
        │MenuPrincipal │ │  Simulacion  │ │ PruebasAutomatizadas │ ───▶ │          Vistas          │
        └──────┬───────┘ └──────┬───────┘ └──────────┬───────────┘      │ MostrarCola/Bitacora/... │
               └────────────────┼────────────────────┘                  └────────────┬─────────────┘
                                ▼ usa                                                 │ lee
 ┌───────────────────────────────────────────────────────────────────────┐            │
 │                            TorreDeControl                             │◀───────────┘
 ├───────────────────────────────────────────────────────────────────────┤
 │ +MinutosPorOperacion = 2 · PistaAterrizajes = "27L" · Despegues="27R" │
 │ -_folio: int            +Reloj: TimeOnly                              │
 │ +Cola: ColaPrioridadVuelos   +Bitacora: PilaBitacoraOperaciones       │
 ├───────────────────────────────────────────────────────────────────────┤
 │ +RegistrarVuelo(...): Resultado    +DespacharSiguiente(): Resultado   │
 │ +UltimaOperacion(): RegistroOperacion?                                │
 │ +RevertirUltimoDespacho(): Resultado   +AvanzarReloj(min)             │
 └──────────────┬──────────────────────────────────────┬─────────────────┘
                ◆ 1 (composición)                      ◆ 1 (composición)
                ▼                                      ▼
 ┌──────────────────────────────────┐   ┌──────────────────────────────────────┐
 │       ColaPrioridadVuelos        │   │       PilaBitacoraOperaciones        │
 ├──────────────────────────────────┤   ├──────────────────────────────────────┤
 │ -_frente: NodoVuelo?             │   │ -_cima: NodoOperacion?               │
 │ -_siguienteSecuencia: long       │   │ +Cantidad: int   +EstaVacia: bool    │
 │ +Cantidad: int +EstaVacia: bool  │   ├──────────────────────────────────────┤
 ├──────────────────────────────────┤   │ +Apilar(r)                     O(1)  │
 │ +Encolar(v)                O(n)  │   │ +Desapilar(): RegistroOperacion O(1) │
 │ +ReinsertarAlFrenteDe...(v) O(n) │   │ +VerCima(): RegistroOperacion? O(1)  │
 │ +Desencolar(): Vuelo       O(1)  │   │ +ObtenerInstantanea(): []      O(n)  │
 │ +TryDesencolar(out v): bool O(1) │   └──────────────────┬───────────────────┘
 │ +VerSiguiente(): Vuelo?    O(1)  │                      ◆ 0..*
 │ +BuscarPorCodigo(c)        O(n)  │                      ▼
 │ +ContarPorPrioridad(p)     O(n)  │   ┌──────────────────────────────────────┐
 │ +ObtenerInstantanea(): Vuelo[]   │   │ NodoOperacion                        │
 └────────────────┬─────────────────┘   │ +Registro: RegistroOperacion         │
                  ◆ 0..*                │ +Abajo: NodoOperacion? ──┐ (0..1)    │
                  ▼                     └──────────────┬───────────┴───────────┘
 ┌──────────────────────────────────┐                  │ 1
 │ NodoVuelo                        │                  ▼
 │ +Vuelo: Vuelo                    │   ┌──────────────────────────────────────┐
 │ +Siguiente: NodoVuelo? ─┐ (0..1) │   │ RegistroOperacion                    │
 └───────────────┬─────────┴────────┘   │ +NumeroOperacion: int  +Pista: string│
                 │ 1                    │ +HoraDespacho: TimeOnly              │
                 ▼                      │ +EsperaMinutos: int (calculada)      │
 ┌──────────────────────────────────┐ 1 │ +Vuelo: Vuelo                        │
 │ Vuelo                            │◀──┴──────────────────────────────────────┘
 │ +Codigo +Aerolinea +Ruta +Motivo │
 │ +Tipo: TipoOperacion ────────────┼──▶ «enum» TipoOperacion { Aterrizaje, Despegue }
 │ +Prioridad: NivelPrioridad ──────┼──▶ «enum» NivelPrioridad { Emergencia=1,
 │ +HoraSolicitud: TimeOnly         │        RetrasoCritico=2, Regular=3, CargaPrivada=4 }
 │ +Secuencia: long (desempate FIFO)│
 └──────────────────────────────────┘
   ◆ = composición   ──▶ = asociación / referencia   «enum» = enumeración
```

---

## 5. Análisis de complejidad

*n* = vuelos en espera; *m* = operaciones en la bitácora.

| Operación del sistema | Estructura | Tiempo | Espacio adicional |
|---|---|---|---|
| Registrar vuelo (validación de duplicado + inserción ordenada) | Cola | O(n) + O(n) = **O(n)** | O(1): un nodo |
| Despachar siguiente | Cola + Pila | O(1) + O(1) = **O(1)** | O(1): un nodo en la pila |
| Ver siguiente vuelo | Cola | **O(1)** | — |
| Ver cola en tiempo real | Cola | **O(n)** (ya ordenada) | O(n): copia en arreglo para mostrar |
| Consultar última operación | Pila | **O(1)** | — |
| Revertir último despacho | Pila + Cola | O(1) + O(n) = **O(n)** | O(1) |
| Historial completo / estadísticas | Pila | **O(m)** | O(m) para la copia |
| Memoria total | Ambas | — | **Θ(n + m)**, sin capacidad reservada ni desperdiciada |

---

## 6. Casos de prueba documentados

Los 12 casos están automatizados en `UI/PruebasAutomatizadas.cs` y se ejecutan con:

```bash
dotnet run -- --pruebas      # código de salida 0 si todos pasan, 1 si alguno falla
```

| ID | Escenario | Datos de entrada | Resultado esperado | Salida real de consola | Estado |
|---|---|---|---|---|:---:|
| CP-01 | Despachar con cola vacía (Underflow) | Torre nueva → `DespacharSiguiente()` | Mensaje controlado, sin excepción; bitácora vacía | `No hay vuelos en espera: nada que despachar (cola vacía).` | ✔ PASA |
| CP-02 | Registro básico | `AM401`, Aterrizaje, P3 | Cantidad = 1, frente = AM401 | `Cantidad = 1, frente = AM401` | ✔ PASA |
| CP-03 | Orden por prioridad | Llegan `C4`(P4), `R3`(P3), `D2`(P2), `E1`(P1) | Salen E1, D2, R3, C4 | `Orden de salida: E1 D2 R3 C4` | ✔ PASA |
| CP-04 | Estabilidad FIFO en el mismo nivel | `A`, `B`, `C`, todos P3 | Salen A, B, C | `Orden de salida: A B C` | ✔ PASA |
| CP-05 | Emergencia con la cola ocupada | R1…R5 (P3/P2 alternados) y luego `MAYDAY1` (P1) | MAYDAY1 al frente; P2 antes que P3, cada grupo en orden de llegada | `Frente = MAYDAY1; cola = MAYDAY1 R2 R4 R1 R3 R5` | ✔ PASA |
| CP-06 | Bitácora LIFO | Despachar V1, V2, V3 | Cima = V3; historial V3 V2 V1 | `Cima = V3; pila (cima→fondo) = V3 V2 V1` | ✔ PASA |
| CP-07 | Revertir último despacho | E1(P1), R1(P3); despachar → revertir | Bitácora vacía; E1 de vuelta al frente | `Revertida OP-001: E1 regresa a la cola al frente del grupo 1-EMERGENCIA (posición 1). \| bitácora = 0, cola = E1 R1` | ✔ PASA |
| CP-08 | Revertir con bitácora vacía (Underflow) | Torre nueva → `RevertirUltimoDespacho()` | Mensaje controlado, sin excepción | `No hay operaciones en la bitácora: nada que revertir (pila vacía).` | ✔ PASA |
| CP-09 | Código duplicado | `AM401` y luego `am401` (P1) | Segundo registro rechazado (sin distinguir mayúsculas); Cantidad = 1 | `Rechazado: el vuelo AM401 ya está en la cola de espera.` | ✔ PASA |
| CP-10 | Validación de entradas | Código `"  "`; prioridades 5 y 0 | Los tres rechazados; cola vacía | `Rechazado: el código de vuelo no puede estar vacío. \| Rechazado: prioridad 5 inválida (use 1-Emergencia, 2-Retraso crítico, 3-Regular, 4-Carga/Privada).` | ✔ PASA |
| CP-11 | El vuelo revertido recupera su turno | P3A, P3B, P4A; despachar P3A → revertir | P3A vuelve **antes** que P3B | `Cola tras revertir: P3A P3B P4A` | ✔ PASA |
| CP-12 | Volumen y estabilidad | 10 000 vuelos con prioridad aleatoria (semilla 2026) | Prioridades no decrecientes; secuencia creciente dentro de cada nivel | `Extraídos = 10,000; prioridad no decreciente y secuencia creciente por nivel = True` | ✔ PASA |

**Salida real completa** (`dotnet run -- --pruebas`, Fedora 44, .NET 10.0.11):

```text
═════════════════════════════════════════════════════════════════════════════════
  CASOS DE PRUEBA AUTOMATIZADOS · ColaPrioridadVuelos + PilaBitacoraOperaciones
═════════════════════════════════════════════════════════════════════════════════

[CP-01] Despachar con la cola vacía (underflow controlado)
   Resultado: No hay vuelos en espera: nada que despachar (cola vacía).
  ✔ PASA

[CP-02] Registrar un vuelo regular en cola vacía
   Resultado: Cantidad = 1, frente = AM401
  ✔ PASA

[CP-03] Orden por prioridad: llegan P4, P3, P2, P1 → salen P1, P2, P3, P4
   Resultado: Orden de salida: E1 D2 R3 C4
  ✔ PASA

[CP-04] Estabilidad FIFO: tres vuelos P3 (A, B, C) salen en orden de llegada
   Resultado: Orden de salida: A B C
  ✔ PASA

[CP-05] Emergencia irrumpe con 5 vuelos en espera → pasa al frente
   Resultado: Frente = MAYDAY1; cola = MAYDAY1 R2 R4 R1 R3 R5
  ✔ PASA

[CP-06] Bitácora LIFO: despachar 3 → cima = último despachado
   Resultado: Cima = V3; pila (cima→fondo) = V3 V2 V1
  ✔ PASA

[CP-07] Revertir último despacho: Pop de la bitácora y reinserción en la cola
   Resultado: Revertida OP-001: E1 regresa a la cola al frente del grupo 1-EMERGENCIA (posición 1). | bitácora = 0, cola = E1 R1
  ✔ PASA

[CP-08] Revertir con la bitácora vacía (underflow controlado)
   Resultado: No hay operaciones en la bitácora: nada que revertir (pila vacía).
  ✔ PASA

[CP-09] Rechazar código duplicado en la cola
   Resultado: Rechazado: el vuelo AM401 ya está en la cola de espera.
  ✔ PASA

[CP-10] Rechazar código vacío y prioridad fuera de rango (0 y 5)
   Resultado: Rechazado: el código de vuelo no puede estar vacío. | Rechazado: prioridad 5 inválida (use 1-Emergencia, 2-Retraso crítico, 3-Regular, 4-Carga/Privada).
  ✔ PASA

[CP-11] Vuelo revertido recupera su turno ANTES que otro P3 que llegó después
   Resultado: Cola tras revertir: P3A P3B P4A
  ✔ PASA

[CP-12] Volumen: 10 000 vuelos aleatorios (semilla 2026) → salida ordenada y estable
   Resultado: Extraídos = 10,000; prioridad no decreciente y secuencia creciente por nivel = True
  ✔ PASA

  ✔ RESULTADO: 12/12 casos de prueba aprobados.
```

### 6.1 Prueba manual del menú interactivo

Se ejecutó el menú con la entrada redirigida desde un *pipe*, porque `Consola.Leer` hace eco de lo tecleado. Pasos: registrar AM100 (P3, despegue), XA-UNO (P4, aterrizaje) y UA77 (P1, emergencia médica); ver la cola; despachar; consultar la última operación; revertir; ver la bitácora; despachar de nuevo; ver estadísticas.

```bash
printf '1\nAM100\nAeromexico\n2\n3\nMEX-MTY\n\n1\nXA-UNO\nPrivado\n1\n4\n\n\n1\nUA77\nUnited\n1\n1\nIAH-MEX\nEmergencia medica\n3\n2\n5\n6\n4\n2\n7\n0\n' | dotnet run
```

Fragmento de la salida real:

```text
(Las líneas de opciones del menú se omiten; se conservan el encabezado de estado y las respuestas.)

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 0 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 1

── Registrar solicitud de vuelo ────────────────────────────
Código de vuelo / matrícula: AM100
Aerolínea / operador: Aeromexico
Operación (1 = Aterrizaje, 2 = Despegue): 2
  Prioridad: 1 = Emergencia · 2 = Retraso crítico · 3 = Regular · 4 = Carga/Privada
Prioridad (1-4): 3
Ruta (ej. MTY→MEX, opcional): MEX-MTY
Motivo / observaciones (opcional): 
  ✔ 08:00 Registrado AM100 (3-REGULAR, ↑ DESPEGUE) → posición 1 de 1 en la cola.

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 1 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 1

── Registrar solicitud de vuelo ────────────────────────────
Código de vuelo / matrícula: XA-UNO
Aerolínea / operador: Privado
Operación (1 = Aterrizaje, 2 = Despegue): 1
  Prioridad: 1 = Emergencia · 2 = Retraso crítico · 3 = Regular · 4 = Carga/Privada
Prioridad (1-4): 4
Ruta (ej. MTY→MEX, opcional): 
Motivo / observaciones (opcional): 
  ✔ 08:00 Registrado XA-UNO (4-CARGA/PRIV., ↓ ATERRIZAJE) → posición 2 de 2 en la cola.

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 2 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 1

── Registrar solicitud de vuelo ────────────────────────────
Código de vuelo / matrícula: UA77
Aerolínea / operador: United
Operación (1 = Aterrizaje, 2 = Despegue): 1
  Prioridad: 1 = Emergencia · 2 = Retraso crítico · 3 = Regular · 4 = Carga/Privada
Prioridad (1-4): 1
Ruta (ej. MTY→MEX, opcional): IAH-MEX
Motivo / observaciones (opcional): Emergencia medica
  ✔ 08:00 Registrado UA77 (1-EMERGENCIA, ↓ ATERRIZAJE) → posición 1 de 3 en la cola.

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 3

── COLA DE PRIORIDAD · 3 vuelo(s) en espera · reloj 08:00 ───
  ┌────┬──────────┬───────────────┬──────────────┬─────────────────┬─────────────┬───────┬─────┬────────────────────────────┐
  │ #  │ Código   │ Aerolínea     │ Operación    │ Prioridad       │ Ruta        │ Solic.│ Seq │ Motivo                     │
  ├────┼──────────┼───────────────┼──────────────┼─────────────────┼─────────────┼───────┼─────┼────────────────────────────┤
  │  1 │ UA77     │ United        │ ↓ ATERRIZAJE │ 1-EMERGENCIA    │ IAH-MEX     │ 08:00 │   3 │ Emergencia medica          │
  │  2 │ AM100    │ Aeromexico    │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX-MTY     │ 08:00 │   1 │ —                          │
  │  3 │ XA-UNO   │ Privado       │ ↓ ATERRIZAJE │ 4-CARGA/PRIV.   │ —           │ 08:00 │   2 │ —                          │
  └────┴──────────┴───────────────┴──────────────┴─────────────────┴─────────────┴───────┴─────┴────────────────────────────┘
  FRENTE → UA77(P1) → AM100(P3) → XA-UNO(P4) → null
  Por prioridad: P1 = 1  P2 = 0  P3 = 1  P4 = 1

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 2
  ✔ OP-001 08:00 UA77 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 0 min).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 5
  ✔ Última operación (cima): OP-001 · 08:00 · UA77 · United · ↓ ATERRIZAJE · pista 27L · 1-EMERGENCIA · motivo: Emergencia medica · espera 0 min

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 6
  ✔ Última operación (cima): OP-001 · 08:00 · UA77 · United · ↓ ATERRIZAJE · pista 27L · 1-EMERGENCIA · motivo: Emergencia medica · espera 0 min
  ✔ Revertida OP-001: UA77 regresa a la cola al frente del grupo 1-EMERGENCIA (posición 1).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 4

── PILA BITÁCORA · 0 operación(es) · cima = más reciente ───
  (vacía)  CIMA → null

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 2
  ✔ OP-002 08:02 UA77 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 2 min).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:04 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 7

── ESTADÍSTICAS DE DESPACHO ────────────────────────────────
  ┌─────────────────┬────────────┬────────────────────┬────────────────┐
  │ Prioridad       │ Despachos  │ Espera promedio    │ Espera máxima  │
  ├─────────────────┼────────────┼────────────────────┼────────────────┤
  │ 1-EMERGENCIA    │          1 │            2.0 min │          2 min │
  │ 2-RETRASO CRÍT. │          0 │                  — │              — │
  │ 3-REGULAR       │          0 │                  — │              — │
  │ 4-CARGA/PRIV.   │          0 │                  — │              — │
  └─────────────────┴────────────┴────────────────────┴────────────────┘
  Total despachados: 1   Pendientes en cola: 2   Reloj: 08:04

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:04 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
Opción: 0
Torre fuera de servicio. Fin del programa.
```

---

## 7. Evidencia: simulación automática

`dotnet run -- --simulacion` ejecuta un escenario determinista de siete fases:

1. Llegan seis solicitudes mezcladas a las 08:00.
2. Se despachan dos vuelos.
3. A las 08:04 llegan un **MAYDAY**, un retraso crítico y un **intento de duplicado** (rechazado).
4. La emergencia se atiende de inmediato.
5. La emergencia hace un *go-around*: se **revierte** el último despacho y el vuelo recupera el primer lugar.
6. Se despacha el resto.
7. Se prueban los casos límite con las estructuras vacías y se muestran estadísticas.

Salida real completa:

```text
═══════════════════════════════════════════════════════════════════════
  SIMULACIÓN AUTOMÁTICA · Aeropuerto Internacional · Torre de Control
═══════════════════════════════════════════════════════════════════════
  ℹ Reloj simulado desde 08:00; cada operación ocupa la pista 2 min. Aterrizajes → 27L, despegues → 27R.

── Fase 1 · 08:00 · Llegan 6 solicitudes con prioridades mezcladas ───
  ✔ 08:00 Registrado AM401 (3-REGULAR, ↓ ATERRIZAJE) → posición 1 de 1 en la cola.
  ✔ 08:00 Registrado FX220 (4-CARGA/PRIV., ↑ DESPEGUE) → posición 2 de 2 en la cola.
  ✔ 08:00 Registrado VB1120 (3-REGULAR, ↑ DESPEGUE) → posición 2 de 3 en la cola.
  ✔ 08:00 Registrado Y4512 (2-RETRASO CRÍT., ↓ ATERRIZAJE) → posición 1 de 4 en la cola.
  ✔ 08:00 Registrado XA-JRM (4-CARGA/PRIV., ↓ ATERRIZAJE) → posición 5 de 5 en la cola.
  ✔ 08:00 Registrado AM077 (3-REGULAR, ↑ DESPEGUE) → posición 4 de 6 en la cola.

── COLA DE PRIORIDAD · 6 vuelo(s) en espera · reloj 08:00 ───
  ┌────┬──────────┬───────────────┬──────────────┬─────────────────┬─────────────┬───────┬─────┬────────────────────────────┐
  │ #  │ Código   │ Aerolínea     │ Operación    │ Prioridad       │ Ruta        │ Solic.│ Seq │ Motivo                     │
  ├────┼──────────┼───────────────┼──────────────┼─────────────────┼─────────────┼───────┼─────┼────────────────────────────┤
  │  1 │ Y4512    │ Volaris       │ ↓ ATERRIZAJE │ 2-RETRASO CRÍT. │ TIJ→MEX     │ 08:00 │   4 │ Retraso 95 min, conexiones │
  │  2 │ AM401    │ Aeroméxico    │ ↓ ATERRIZAJE │ 3-REGULAR       │ MTY→MEX     │ 08:00 │   1 │ Horario regular            │
  │  3 │ VB1120   │ Viva Aerobus  │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→CUN     │ 08:00 │   3 │ Horario regular            │
  │  4 │ AM077    │ Aeroméxico    │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→MAD     │ 08:00 │   6 │ Horario regular            │
  │  5 │ FX220    │ FedEx Cargo   │ ↑ DESPEGUE   │ 4-CARGA/PRIV.   │ MEX→MEM     │ 08:00 │   2 │ Carga programada           │
  │  6 │ XA-JRM   │ Privado       │ ↓ ATERRIZAJE │ 4-CARGA/PRIV.   │ TLC→MEX     │ 08:00 │   5 │ Aviación general           │
  └────┴──────────┴───────────────┴──────────────┴─────────────────┴─────────────┴───────┴─────┴────────────────────────────┘
  FRENTE → Y4512(P2) → AM401(P3) → VB1120(P3) → AM077(P3) → FX220(P4) → XA-JRM(P4) → null
  Por prioridad: P1 = 0  P2 = 1  P3 = 3  P4 = 2

── Fase 2 · Se despachan 2 vuelos (Y4512 por retraso crítico, luego AM401 por llegada) ───
  ✔ OP-001 08:00 Y4512 [2-RETRASO CRÍT.] autorizado a ATERRIZAR en pista 27L (esperó 0 min).
  ✔ OP-002 08:02 AM401 [3-REGULAR] autorizado a ATERRIZAR en pista 27L (esperó 2 min).

── Fase 3 · 08:04 · ¡MAYDAY! Emergencia por combustible + otro retraso crítico + un duplicado ───
  ✔ 08:04 Registrado UA990 (1-EMERGENCIA, ↓ ATERRIZAJE) → posición 1 de 5 en la cola.
  ✔ 08:04 Registrado VB3301 (2-RETRASO CRÍT., ↑ DESPEGUE) → posición 2 de 6 en la cola.
  ✘ Rechazado: el vuelo VB1120 ya está en la cola de espera.

── COLA DE PRIORIDAD · 6 vuelo(s) en espera · reloj 08:04 ───
  ┌────┬──────────┬───────────────┬──────────────┬─────────────────┬─────────────┬───────┬─────┬────────────────────────────┐
  │ #  │ Código   │ Aerolínea     │ Operación    │ Prioridad       │ Ruta        │ Solic.│ Seq │ Motivo                     │
  ├────┼──────────┼───────────────┼──────────────┼─────────────────┼─────────────┼───────┼─────┼────────────────────────────┤
  │  1 │ UA990    │ United        │ ↓ ATERRIZAJE │ 1-EMERGENCIA    │ IAH→MEX     │ 08:04 │   7 │ MAYDAY combustible mínimo  │
  │  2 │ VB3301   │ Viva Aerobus  │ ↑ DESPEGUE   │ 2-RETRASO CRÍT. │ MEX→GDL     │ 08:04 │   8 │ Límite de jornada tripula… │
  │  3 │ VB1120   │ Viva Aerobus  │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→CUN     │ 08:00 │   3 │ Horario regular            │
  │  4 │ AM077    │ Aeroméxico    │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→MAD     │ 08:00 │   6 │ Horario regular            │
  │  5 │ FX220    │ FedEx Cargo   │ ↑ DESPEGUE   │ 4-CARGA/PRIV.   │ MEX→MEM     │ 08:00 │   2 │ Carga programada           │
  │  6 │ XA-JRM   │ Privado       │ ↓ ATERRIZAJE │ 4-CARGA/PRIV.   │ TLC→MEX     │ 08:00 │   5 │ Aviación general           │
  └────┴──────────┴───────────────┴──────────────┴─────────────────┴─────────────┴───────┴─────┴────────────────────────────┘
  FRENTE → UA990(P1) → VB3301(P2) → VB1120(P3) → AM077(P3) → FX220(P4) → XA-JRM(P4) → null
  Por prioridad: P1 = 1  P2 = 1  P3 = 2  P4 = 2

── Fase 4 · La emergencia se atiende de inmediato, sin importar que llegó al último ───
  ✔ OP-003 08:04 UA990 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 0 min).
  ✔ Última operación (cima): OP-003 · 08:04 · UA990 · United · ↓ ATERRIZAJE · pista 27L · 1-EMERGENCIA · motivo: MAYDAY combustible mínimo · espera 0 min

── Fase 5 · UA990 ejecuta aproximación frustrada (go-around) → revertir último despacho ───
  ✔ Revertida OP-003: UA990 regresa a la cola al frente del grupo 1-EMERGENCIA (posición 1).

── COLA DE PRIORIDAD · 6 vuelo(s) en espera · reloj 08:06 ───
  ┌────┬──────────┬───────────────┬──────────────┬─────────────────┬─────────────┬───────┬─────┬────────────────────────────┐
  │ #  │ Código   │ Aerolínea     │ Operación    │ Prioridad       │ Ruta        │ Solic.│ Seq │ Motivo                     │
  ├────┼──────────┼───────────────┼──────────────┼─────────────────┼─────────────┼───────┼─────┼────────────────────────────┤
  │  1 │ UA990    │ United        │ ↓ ATERRIZAJE │ 1-EMERGENCIA    │ IAH→MEX     │ 08:04 │   7 │ MAYDAY combustible mínimo  │
  │  2 │ VB3301   │ Viva Aerobus  │ ↑ DESPEGUE   │ 2-RETRASO CRÍT. │ MEX→GDL     │ 08:04 │   8 │ Límite de jornada tripula… │
  │  3 │ VB1120   │ Viva Aerobus  │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→CUN     │ 08:00 │   3 │ Horario regular            │
  │  4 │ AM077    │ Aeroméxico    │ ↑ DESPEGUE   │ 3-REGULAR       │ MEX→MAD     │ 08:00 │   6 │ Horario regular            │
  │  5 │ FX220    │ FedEx Cargo   │ ↑ DESPEGUE   │ 4-CARGA/PRIV.   │ MEX→MEM     │ 08:00 │   2 │ Carga programada           │
  │  6 │ XA-JRM   │ Privado       │ ↓ ATERRIZAJE │ 4-CARGA/PRIV.   │ TLC→MEX     │ 08:00 │   5 │ Aviación general           │
  └────┴──────────┴───────────────┴──────────────┴─────────────────┴─────────────┴───────┴─────┴────────────────────────────┘
  FRENTE → UA990(P1) → VB3301(P2) → VB1120(P3) → AM077(P3) → FX220(P4) → XA-JRM(P4) → null
  Por prioridad: P1 = 1  P2 = 1  P3 = 2  P4 = 2

── PILA BITÁCORA · 2 operación(es) · cima = más reciente ───
  ┌────────┬────────┬───────┬──────────┬──────────────┬─────────────────┬───────┬─────────┐
  │        │ Folio  │ Hora  │ Código   │ Operación    │ Prioridad       │ Pista │ Espera  │
  ├────────┼────────┼───────┼──────────┼──────────────┼─────────────────┼───────┼─────────┤
  │CIMA →  │ OP-002 │ 08:02 │ AM401    │ ↓ ATERRIZAJE │ 3-REGULAR       │ 27L   │   2 min │
  │FONDO   │ OP-001 │ 08:00 │ Y4512    │ ↓ ATERRIZAJE │ 2-RETRASO CRÍT. │ 27L   │   0 min │
  └────────┴────────┴───────┴──────────┴──────────────┴─────────────────┴───────┴─────────┘
  ℹ El vuelo da un circuito de 3 min; reloj = 08:09. Se vuelve a autorizar:
  ✔ OP-004 08:09 UA990 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 5 min).

── Fase 6 · Se despachan todos los vuelos restantes ────────
  ✔ OP-005 08:11 VB3301 [2-RETRASO CRÍT.] autorizado a DESPEGAR en pista 27R (esperó 7 min).
  ✔ OP-006 08:13 VB1120 [3-REGULAR] autorizado a DESPEGAR en pista 27R (esperó 13 min).
  ✔ OP-007 08:15 AM077 [3-REGULAR] autorizado a DESPEGAR en pista 27R (esperó 15 min).
  ✔ OP-008 08:17 FX220 [4-CARGA/PRIV.] autorizado a DESPEGAR en pista 27R (esperó 17 min).
  ✔ OP-009 08:19 XA-JRM [4-CARGA/PRIV.] autorizado a ATERRIZAR en pista 27L (esperó 19 min).

── Fase 7 · Casos límite con estructuras vacías ────────────
  ✘ No hay vuelos en espera: nada que despachar (cola vacía).

── COLA DE PRIORIDAD · 0 vuelo(s) en espera · reloj 08:21 ───
  (vacía)  FRENTE → null

── PILA BITÁCORA · 8 operación(es) · cima = más reciente ───
  ┌────────┬────────┬───────┬──────────┬──────────────┬─────────────────┬───────┬─────────┐
  │        │ Folio  │ Hora  │ Código   │ Operación    │ Prioridad       │ Pista │ Espera  │
  ├────────┼────────┼───────┼──────────┼──────────────┼─────────────────┼───────┼─────────┤
  │CIMA →  │ OP-009 │ 08:19 │ XA-JRM   │ ↓ ATERRIZAJE │ 4-CARGA/PRIV.   │ 27L   │  19 min │
  │        │ OP-008 │ 08:17 │ FX220    │ ↑ DESPEGUE   │ 4-CARGA/PRIV.   │ 27R   │  17 min │
  │        │ OP-007 │ 08:15 │ AM077    │ ↑ DESPEGUE   │ 3-REGULAR       │ 27R   │  15 min │
  │        │ OP-006 │ 08:13 │ VB1120   │ ↑ DESPEGUE   │ 3-REGULAR       │ 27R   │  13 min │
  │        │ OP-005 │ 08:11 │ VB3301   │ ↑ DESPEGUE   │ 2-RETRASO CRÍT. │ 27R   │   7 min │
  │        │ OP-004 │ 08:09 │ UA990    │ ↓ ATERRIZAJE │ 1-EMERGENCIA    │ 27L   │   5 min │
  │        │ OP-002 │ 08:02 │ AM401    │ ↓ ATERRIZAJE │ 3-REGULAR       │ 27L   │   2 min │
  │FONDO   │ OP-001 │ 08:00 │ Y4512    │ ↓ ATERRIZAJE │ 2-RETRASO CRÍT. │ 27L   │   0 min │
  └────────┴────────┴───────┴──────────┴──────────────┴─────────────────┴───────┴─────────┘

── ESTADÍSTICAS DE DESPACHO ────────────────────────────────
  ┌─────────────────┬────────────┬────────────────────┬────────────────┐
  │ Prioridad       │ Despachos  │ Espera promedio    │ Espera máxima  │
  ├─────────────────┼────────────┼────────────────────┼────────────────┤
  │ 1-EMERGENCIA    │          1 │            5.0 min │          5 min │
  │ 2-RETRASO CRÍT. │          2 │            3.5 min │          7 min │
  │ 3-REGULAR       │          3 │           10.0 min │         15 min │
  │ 4-CARGA/PRIV.   │          2 │           18.0 min │         19 min │
  └─────────────────┴────────────┴────────────────────┴────────────────┘
  Total despachados: 8   Pendientes en cola: 0   Reloj: 08:21
```

**Lectura de las estadísticas.** Las esperas promedio fueron P1 = 5,0 min, P2 = 3,5 min, P3 = 10,0 min y P4 = 18,0 min.

- La emergencia UA990 se autorizó **en el mismo minuto en que llegó** (08:04, OP-003). Sus 5 min de espera se deben solo al *go-around* simulado de 3 min más la reautorización. Sin la reversión, su espera habría sido 0 min.
- Los niveles 2 → 3 → 4 muestran la tendencia creciente buscada.
- Ningún vuelo de menor prioridad se adelantó a uno más urgente que ya estuviera en espera.
- Dentro de cada nivel se respetó el orden de llegada: VB1120 (seq 3) antes que AM077 (seq 6), y FX220 (seq 2) antes que XA-JRM (seq 5).

---

## 8. Conclusiones

1. La combinación **cola de prioridad + pila** modela exactamente las dos preguntas de la torre: *¿quién sigue?* (urgencia con desempate por llegada) y *¿qué fue lo último que hice?* (LIFO para auditar y revertir). Cada estructura responde su pregunta en **O(1)**.
2. Implementar la cola como **lista enlazada ordenada** hace que el despacho sea O(1), que el orden sea **estable** sin claves auxiliares y que la vista en tiempo real sea un simple recorrido. El costo O(n) de la inserción es irrelevante para el tamaño real de una cola de aproximación.
3. Ambas estructuras son **dinámicas**: no existe Overflow y la memoria es proporcional a los vuelos realmente presentes. Los casos de Underflow (cola o bitácora vacía) se manejan con mensajes controlados, sin excepciones no capturadas.
4. La regla de negocio "solo se revierte la última operación" no necesita validaciones adicionales: **la pila la garantiza por diseño**.
5. **Trabajo futuro.** Si el sistema escalara a miles de solicitudes simultáneas (por ejemplo, un simulador de todo el espacio aéreo nacional), convendría reemplazar la lista por un *heap* binario con clave compuesta `(prioridad, secuencia)`: inserción O(log n) y estabilidad preservada. También podría agregarse *aging* (envejecimiento) para que los vuelos P4 no esperen indefinidamente en horas pico.

Los 12 casos de prueba pasan y la compilación termina con **0 advertencias y 0 errores** (`TreatWarningsAsErrors` activo).
