# Tarea 3.3 — Caso Real: Control de Tráfico Aéreo

**Sistema de Despacho y Control de Tráfico Aéreo (aterrizajes y despegues)** · .NET 10 · C# · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 3:** Estructuras lineales

Aplicación de consola que resuelve un caso real combinando dos estructuras lineales **dinámicas implementadas desde cero**:

| Estructura | Rol | Implementación |
|---|---|---|
| **`ColaPrioridadVuelos`** | Vuelos **pendientes**, ordenados por urgencia (1 = Emergencia … 4 = Carga/Privada) y por orden de llegada dentro de cada nivel | Lista simplemente enlazada **ordenada** con `NodoVuelo`; **sin** `PriorityQueue` |
| **`PilaBitacoraOperaciones`** | Vuelos **despachados**: consultar la última operación y revertirla o auditarla | Pila enlazada con `NodoOperacion` |

El reporte formal está en [`Reporte_Practica_3_3.md`](Reporte_Practica_3_3.md) y [`Reporte_Practica_3_3.pdf`](Reporte_Practica_3_3.pdf). Incluye portada, planteamiento, justificación técnica, diagramas de clases (Mermaid y ASCII), análisis de complejidad y la tabla de casos de prueba con la salida real.

---

## Requisitos

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 (`dotnet --version` → `10.0.400`) |
| Paquetes NuGet | Ninguno |
| Terminal | UTF-8, ancho ≥ 125 columnas recomendado para la tabla de la cola |

## Uso

```bash
cd Tarea3_3_CasoRealEstructurasLineales
dotnet build                     # 0 Advertencia(s), 0 Errores (TreatWarningsAsErrors = true)
dotnet run                       # Menú interactivo
dotnet run -- --simulacion       # Simulación automática con múltiples vuelos y prioridades
dotnet run -- --pruebas          # Casos de prueba CP-01…CP-12 (exit code 0 = todos pasan)
dotnet run -- --ayuda
```

### Menú

| Opción | Acción | Estructura y costo |
|---|---|---|
| 1. Registrar vuelo | Código, aerolínea, aterrizaje/despegue, prioridad 1-4, ruta y motivo. Rechaza duplicados y datos inválidos. | Cola · `Encolar` O(n) |
| 2. Despachar siguiente | Autoriza el vuelo más urgente, asigna pista (27L aterrizajes / 27R despegues) y avanza el reloj 2 min | Cola `Desencolar` O(1) + Pila `Apilar` O(1) |
| 3. Ver cola en tiempo real | Tabla en orden de despacho + cadena `FRENTE → … → null` + conteo por prioridad | Recorrido O(n) |
| 4. Historial | Tabla de la pila de la **cima** al **fondo** | Recorrido O(m) |
| 5. Última operación | Consulta la cima sin modificarla (auditoría) | `VerCima` O(1) |
| 6. Revertir último despacho | Ante un *go-around* o despegue abortado: `Desapilar` y reinsertar el vuelo **al frente de su grupo de prioridad** | O(1) + O(n) |
| 7. Estadísticas | Despachos y espera promedio/máxima por prioridad | O(m) |
| 8. Simulación automática | Igual que `--simulacion` | — |
| 9. Casos de prueba | Igual que `--pruebas` | — |

### Niveles de prioridad

| Nivel | Significado |
|:---:|---|
| 1 | Emergencia (combustible / médica / técnica) |
| 2 | Vuelo comercial con retraso crítico |
| 3 | Vuelo comercial regular |
| 4 | Vuelo de carga / aviación privada |

---

## Arquitectura

```text
Tarea3_3_CasoRealEstructurasLineales/
├── Program.cs                       # menú | --simulacion | --pruebas | --ayuda
├── Modelo/
│   ├── Enumeraciones.cs             # NivelPrioridad, TipoOperacion, etiquetas
│   ├── Vuelo.cs                     # Solicitud validada + Secuencia (desempate FIFO)
│   └── RegistroOperacion.cs         # Folio, pista, hora, espera calculada
├── Estructuras/
│   ├── ColaPrioridadVuelos.cs       # NodoVuelo + cola de prioridad enlazada ordenada y estable
│   └── PilaBitacoraOperaciones.cs   # NodoOperacion + pila enlazada
├── Servicios/
│   └── TorreDeControl.cs            # Reglas: registrar, despachar, revertir; reloj simulado
├── UI/
│   ├── Consola.cs · Vistas.cs · MenuPrincipal.cs · Simulacion.cs · PruebasAutomatizadas.cs
├── Reporte_Practica_3_3.md
└── Reporte_Practica_3_3.pdf
```

`ImplicitUsings` está desactivado: ningún archivo importa `System.Collections.Generic`. Comprobación:

```bash
grep -rnE "PriorityQueue|System\.Collections|List<|Stack<|Queue<" --include=*.cs . | grep -v "///"
# (sin resultados)
```

### Inserción estable en la cola de prioridad

```text
si frente = null  o  nuevo.P < frente.P  →  insertar al frente
si no: avanzar mientras siguiente.P ≤ nuevo.P  →  insertar después   (≤ ⇒ FIFO entre iguales)
```

Al revertir un despacho se usa `<` en lugar de `≤`: el vuelo vuelve **antes** que los de su mismo nivel, porque ya había ganado ese turno.

---

## Evidencia de pruebas (salida real)

Capturada en Fedora Linux 44 x86-64, .NET SDK 10.0.400 (runtime 10.0.11).

### Compilación

```text
$ dotnet build
  Tarea3_3_CasoRealEstructurasLineales -> ./Tarea3_3_CasoRealEstructurasLineales/bin/Debug/net10.0/Tarea3_3_CasoRealEstructurasLineales.dll
Compilación correcta.
    0 Advertencia(s)
    0 Errores
```

### Casos de prueba (`dotnet run -- --pruebas`)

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
$ echo $?
0
```

### Simulación automática (`dotnet run -- --simulacion`)

<details open>
<summary>Ver salida completa</summary>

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

</details>

### Sesión interactiva (entrada redirigida)

Registro de AM100 (P3), XA-UNO (P4) y UA77 (P1) → ver cola → despachar → última operación → revertir → historial → despachar → estadísticas.

```bash
printf '1\nAM100\nAeromexico\n2\n3\nMEX-MTY\n\n1\nXA-UNO\nPrivado\n1\n4\n\n\n1\nUA77\nUnited\n1\n1\nIAH-MEX\nEmergencia medica\n3\n2\n5\n6\n4\n2\n7\n0\n' | dotnet run
```

<details>
<summary>Ver salida completa</summary>

```text
═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:00 · en espera: 0 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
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
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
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
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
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
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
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
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 2
  ✔ OP-001 08:00 UA77 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 0 min).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 5
  ✔ Última operación (cima): OP-001 · 08:00 · UA77 · United · ↓ ATERRIZAJE · pista 27L · 1-EMERGENCIA · motivo: Emergencia medica · espera 0 min

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 6
  ✔ Última operación (cima): OP-001 · 08:00 · UA77 · United · ↓ ATERRIZAJE · pista 27L · 1-EMERGENCIA · motivo: Emergencia medica · espera 0 min
  ✔ Revertida OP-001: UA77 regresa a la cola al frente del grupo 1-EMERGENCIA (posición 1).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 4

── PILA BITÁCORA · 0 operación(es) · cima = más reciente ───
  (vacía)  CIMA → null

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:02 · en espera: 3 · bitácora: 0
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 2
  ✔ OP-002 08:02 UA77 [1-EMERGENCIA] autorizado a ATERRIZAR en pista 27L (esperó 2 min).

═══════════════════════════════════════════════════════════════════════════════════════════════
  TORRE DE CONTROL · Despacho de aterrizajes y despegues · 08:04 · en espera: 2 · bitácora: 1
═══════════════════════════════════════════════════════════════════════════════════════════════
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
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
  1. Registrar vuelo
  2. Despachar siguiente vuelo (según prioridad)
  3. Ver cola de prioridad en tiempo real
  4. Consultar historial (pila bitácora)
  5. Consultar última operación (cima de la pila)
  6. Revertir / auditar último despacho
  7. Estadísticas de despacho
  8. Simulación automática (múltiples vuelos y prioridades)
  9. Ejecutar casos de prueba automatizados
  0. Salir
Opción: 0
Torre fuera de servicio. Fin del programa.
```

</details>
