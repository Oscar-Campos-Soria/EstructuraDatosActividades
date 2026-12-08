#!/usr/bin/env python3
"""
Genera los diagramas DOT (Graphviz) de la Unidad 5:

  Tarea 5.1: burbuja, partición de Quicksort, brechas de ShellSort, cubetas de Radix LSD,
             intercalación, mezcla directa y mezcla natural (flujo de archivos F, F1, F2).
  Tarea 5.2: diagrama de clases del banco de pruebas.

Los estados intermedios se CALCULAN ejecutando los algoritmos aquí mismo, así que los diagramas
siempre son consistentes con los ejemplos.

Uso:
    python3 scripts/diagramas/generar_ordenamiento.py Tarea5_1_CuadroComparativoOrdenamiento/diagramas \
                                                      Tarea5_2_BancoPruebasOrdenamiento/diagramas
    for f in Tarea5_*/diagramas/*.dot; do dot -Tsvg "$f" -o "${f%.dot}.svg"; done
"""
import os
import sys

F = "DejaVu Sans"
AZUL, AZUL3 = "#0b3d6e", "#d6e6f5"
VERDE, VERDE2 = "#1f7a4d", "#d5f0e0"
NAR, NAR2 = "#b9770e", "#fdebd0"
ROJO, ROJO2 = "#922b21", "#fadbd8"
MOR, MOR2 = "#6c3483", "#ebdef0"
GRIS = "#5d6d7e"


def celdas(valores, colores=None, ancho=26):
    colores = colores or {}
    return "".join(f'<TD WIDTH="{ancho}" BGCOLOR="{colores.get(i, "white")}">{v}</TD>' for i, v in enumerate(valores))


def tabla_arreglo(valores, colores=None, titulo=None, color_titulo=AZUL):
    t = f'<TR><TD COLSPAN="{max(1, len(valores))}" BORDER="0"><FONT POINT-SIZE="10" COLOR="{color_titulo}"><B>{titulo}</B></FONT></TD></TR>' if titulo else ""
    cuerpo = celdas(valores, colores) if valores else '<TD BORDER="0"><I>(vacío)</I></TD>'
    return f'<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" COLOR="#7f8c8d">{t}<TR>{cuerpo}</TR></TABLE>>'


def cabecera(titulo, rankdir="TB", extra=""):
    return ["digraph G {",
            f'  graph [label=<<B>{titulo}</B>>, labelloc=t, fontsize=17, fontname="{F}", rankdir={rankdir}, bgcolor=white, nodesep=0.25, ranksep=0.35, pad=0.2{extra}];',
            f'  node [shape=plain, fontname="{F}", fontsize=11];',
            f'  edge [color="{GRIS}", penwidth=1.3, fontname="{F}", fontsize=10, fontcolor="#33475b", arrowsize=0.7];']


def guardar(carpeta, nombre, lineas):
    with open(os.path.join(carpeta, nombre), "w", encoding="utf-8") as f:
        f.write("\n".join(lineas + ["}"]) + "\n")


# ─────────────────────────── 1. Burbuja ───────────────────────────
def burbuja(carpeta):
    a = [5, 1, 4, 2, 8, 3]
    L = cabecera("Burbuja optimizada: cada pasada lleva el mayor a su lugar · la bandera detiene el algoritmo al no haber intercambios")
    L.append(f'  ini [label={tabla_arreglo(a, titulo="Inicial")}];')
    previo, limite, pasada = "ini", len(a) - 1, 0
    while limite > 0:
        pasada += 1
        ultimo, swaps = 0, 0
        for j in range(limite):
            if a[j] > a[j + 1]:
                a[j], a[j + 1] = a[j + 1], a[j]
                ultimo, swaps = j, swaps + 1
        colores = {i: VERDE2 for i in range(ultimo + 1 if ultimo else 0, len(a))} if swaps else {i: VERDE2 for i in range(len(a))}
        nodo = f"p{pasada}"
        msg = f"Pasada {pasada}: {swaps} intercambio(s), {limite} comparaciones" + ("" if swaps else " ⇒ bandera = falso: FIN")
        L.append(f'  {nodo} [label={tabla_arreglo(a, colores, msg, VERDE if not swaps else AZUL)}];')
        L.append(f'  {previo} -> {nodo};')
        previo, limite = nodo, ultimo
    L.append(f'  nota [label=<<FONT POINT-SIZE="10" COLOR="{GRIS}">verde = posición definitiva (después del último intercambio)</FONT>>];')
    L.append(f'  {previo} -> nota [style=invis];')
    guardar(carpeta, "burbuja_pasadas.dot", L)


# ─────────────────────────── 2. Quicksort (Hoare + mediana de tres) ───────────────────────────
def quicksort(carpeta):
    a = [7, 2, 9, 4, 1, 8, 3, 6, 5, 10, 0]
    L = cabecera("Quicksort: pivote mediana de tres + partición de Hoare (árbol de llamadas)", extra=", ranksep=0.45")
    contador = [0]

    def hoare(lo, hi):
        m = (lo + hi) // 2
        if a[m] < a[lo]:
            a[m], a[lo] = a[lo], a[m]
        if a[hi] < a[lo]:
            a[hi], a[lo] = a[lo], a[hi]
        if a[hi] < a[m]:
            a[hi], a[m] = a[m], a[hi]
        piv = a[m]
        i, j = lo - 1, hi + 1
        while True:
            i += 1
            while a[i] < piv:
                i += 1
            j -= 1
            while a[j] > piv:
                j -= 1
            if i >= j:
                return j, piv
            a[i], a[j] = a[j], a[i]

    def rec(lo, hi, padre, lado):
        contador[0] += 1
        nid = f"n{contador[0]}"
        if hi - lo + 1 <= 1:
            L.append(f'  {nid} [label={tabla_arreglo(a[lo:hi + 1], {0: VERDE2}, "caso base")}];')
            if padre:
                L.append(f'  {padre} -> {nid} [label="{lado}"];')
            return
        antes = a[lo:hi + 1]
        trio = sorted([a[lo], a[(lo + hi) // 2], a[hi]])
        p, piv = hoare(lo, hi)
        despues = a[lo:hi + 1]
        col = {i: (AZUL3 if i <= p - lo else NAR2) for i in range(len(despues))}
        etiqueta = (f'<<TABLE BORDER="1" COLOR="{AZUL}" CELLBORDER="0" CELLSPACING="0" CELLPADDING="3" STYLE="ROUNDED">'
                    f'<TR><TD><FONT POINT-SIZE="9" COLOR="{GRIS}">entrada: {" ".join(map(str, antes))}</FONT></TD></TR>'
                    f'<TR><TD><FONT POINT-SIZE="9">mediana de ({trio[0]}, {trio[1]}, {trio[2]}) → <B>pivote = {piv}</B></FONT></TD></TR>'
                    f'<TR><TD><TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" COLOR="#7f8c8d"><TR>{celdas(despues, col)}</TR></TABLE></TD></TR>'
                    f'<TR><TD><FONT POINT-SIZE="9" COLOR="{GRIS}">azul ≤ {piv} ≤ naranja</FONT></TD></TR></TABLE>>')
        L.append(f'  {nid} [label={etiqueta}];')
        if padre:
            L.append(f'  {padre} -> {nid} [label="{lado}"];')
        rec(lo, p, nid, "izq.")
        rec(p + 1, hi, nid, "der.")

    rec(0, len(a) - 1, None, "")
    L.append(f'  fin [label={tabla_arreglo(a, {i: VERDE2 for i in range(len(a))}, "Resultado (las hojas, leídas de izquierda a derecha)", VERDE)}];')
    L.append("  {rank=sink; fin;}")
    L.append(f'  n{contador[0]} -> fin [style=invis];')
    guardar(carpeta, "quicksort_particion.dot", L)


# ─────────────────────────── 3. ShellSort ───────────────────────────
def shellsort(carpeta):
    a = [35, 33, 42, 10, 14, 19, 27, 44, 26, 31]
    n = len(a)
    L = cabecera(f"ShellSort con brechas de Knuth h = 4, 1 (n = {n}): inserción entre elementos separados h posiciones")
    paleta = [AZUL3, VERDE2, NAR2, MOR2]
    L.append(f'  ini [label={tabla_arreglo(a, {i: paleta[i % 4] for i in range(n)}, "Inicial · color = subsecuencia i mod 4")}];')
    previo = "ini"
    for h in (4, 1):
        for i in range(h, n):
            x, j = a[i], i
            while j >= h and a[j - h] > x:
                a[j] = a[j - h]
                j -= h
            a[j] = x
        col = {i: paleta[i % 4] for i in range(n)} if h == 4 else {i: VERDE2 for i in range(n)}
        msg = ("Tras h = 4: cada subsecuencia de color quedó ordenada; el arreglo está «casi ordenado»" if h == 4
               else "Tras h = 1 (inserción normal): pocos desplazamientos porque ya estaba casi ordenado")
        L.append(f'  h{h} [label={tabla_arreglo(a, col, msg)}];')
        L.append(f'  {previo} -> h{h} [label=" h = {h}"];')
        previo = f"h{h}"
    tabla = (f'<<TABLE BORDER="1" COLOR="{AZUL}" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4">'
             f'<TR><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Secuencia</B></FONT></TD><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Brechas (n = 100 000)</B></FONT></TD>'
             f'<TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Peor caso</B></FONT></TD></TR>'
             '<TR><TD>Shell (1959)</TD><TD>50000, 25000, 12500, …, 3, 1  (n/2ᵏ)</TD><TD>Θ(n²)</TD></TR>'
             '<TR><TD>Knuth (1973)</TD><TD>29524, 9841, 3280, 1093, 364, 121, 40, 13, 4, 1  (3h+1)</TD><TD>O(n^1.5)</TD></TR>'
             '<TR><TD>Ciura (2001)</TD><TD>44842, 19930, 8858, 3937, 1750, 701, 301, 132, 57, 23, 10, 4, 1</TD><TD>empírica ≈ n^1.2</TD></TR></TABLE>>')
    L.append(f'  sec [label={tabla}];')
    L.append(f'  {previo} -> sec [style=invis];')
    guardar(carpeta, "shellsort_brechas.dot", L)


# ─────────────────────────── 4. Radix LSD ───────────────────────────
def radix(carpeta):
    a = [170, 45, 75, 90, 802, 24, 2, 66]
    L = cabecera("Radix Sort LSD (base 10): una distribución estable en 10 cubetas por dígito, del menos al más significativo",
                 extra=", ranksep=0.3")
    L.append(f'  ini [label={tabla_arreglo(a, titulo="Entrada (d = 3 dígitos)")}];')
    previo = "ini"
    for k, nombre in enumerate(["unidades", "decenas", "centenas"]):
        div = 10 ** k
        cubetas = [[] for _ in range(10)]
        for x in a:
            cubetas[(x // div) % 10].append(x)
        filas = "".join(
            f'<TD BGCOLOR="{AZUL3 if c else "white"}"><FONT POINT-SIZE="9" COLOR="{GRIS}">{d}</FONT><BR/>{"<BR/>".join(str(x) for x in c) if c else "·"}</TD>'
            for d, c in enumerate(cubetas))
        etiqueta = (f'<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" COLOR="#7f8c8d">'
                    f'<TR><TD COLSPAN="10" BORDER="0"><FONT POINT-SIZE="10" COLOR="{AZUL}"><B>Pasada {k + 1}: cubetas por {nombre}</B></FONT></TD></TR><TR>{filas}</TR></TABLE>>')
        L.append(f'  c{k} [label={etiqueta}];')
        L.append(f'  {previo} -> c{k} [label=" distribuir"];')
        a = [x for c in cubetas for x in c]
        L.append(f'  r{k} [label={tabla_arreglo(a, {i: VERDE2 for i in range(len(a))} if k == 2 else None, f"Recolectar cubetas 0…9 en orden (estable)")}];')
        L.append(f'  c{k} -> r{k} [label=" recolectar"];')
        previo = f"r{k}"
    L.append(f'  nota [label=<<FONT POINT-SIZE="10" COLOR="{GRIS}">0 comparaciones entre claves · Θ(d·(n + b)) · el programa usa base b = 256 (4 pasadas por int de 32 bits)<BR/>y el bit de signo invertido (offset 2³¹) para ordenar negativos</FONT>>];')
    L.append(f'  {previo} -> nota [style=invis];')
    guardar(carpeta, "radix_cubetas.dot", L)


# ─────────────────────────── 5. Intercalación ───────────────────────────
def intercalacion(carpeta):
    f1, f2 = [1, 4, 7, 9], [2, 3, 8, 10, 12]
    L = cabecera("Intercalación de dos archivos ordenados: lectura secuencial, en RAM solo el elemento actual de cada archivo", rankdir="LR")
    L.append(f'  f1 [label={tabla_arreglo(f1, titulo="F1 (ordenado)")}];')
    L.append(f'  f2 [label={tabla_arreglo(f2, titulo="F2 (ordenado)")}];')
    L.append(f'  ram [label=<<TABLE BORDER="1.5" COLOR="{NAR}" CELLBORDER="0" STYLE="ROUNDED" BGCOLOR="{NAR2}" CELLPADDING="6">'
             f'<TR><TD><B>RAM</B></TD></TR><TR><TD>actual(F1) ⟷ actual(F2)</TD></TR><TR><TD>escribir el menor</TD></TR><TR><TD>avanzar en ese archivo</TD></TR>'
             f'<TR><TD><FONT POINT-SIZE="9">empate → F1 (estable)</FONT></TD></TR></TABLE>>];')
    salida, i, j, origen = [], 0, 0, []
    while i < len(f1) or j < len(f2):
        if j >= len(f2) or (i < len(f1) and f1[i] <= f2[j]):
            salida.append(f1[i]); origen.append(1); i += 1
        else:
            salida.append(f2[j]); origen.append(2); j += 1
    L.append(f'  f3 [label={tabla_arreglo(salida, {k: (AZUL3 if o == 1 else NAR2) for k, o in enumerate(origen)}, "F3 = intercalación (azul: de F1 · naranja: de F2)", VERDE)}];')
    L.append('  f1 -> ram [label=" lectura secuencial"]; f2 -> ram [label=" lectura secuencial"]; ram -> f3 [label=" escritura secuencial"];')
    guardar(carpeta, "intercalacion.dot", L)


# ─────────────────────────── 6 y 7. Mezcla directa y natural ───────────────────────────
DATOS_MEZCLA = [44, 55, 12, 42, 94, 18, 6, 67, 30, 21]


def bloques_colores(valores, tam):
    pal = [AZUL3, NAR2]
    return {i: pal[(i // tam) % 2] for i in range(len(valores))}


def mezcla_directa(carpeta):
    f = list(DATOS_MEZCLA)
    n = len(f)
    L = cabecera(f"Mezcla Directa: pasadas con bloques de longitud k = 1, 2, 4, 8 (n = {n} ⇒ ⌈log₂ n⌉ = 4 pasadas)",
                 extra=", ranksep=0.3, nodesep=0.5")
    L.append(f'  f0 [label={tabla_arreglo(f, titulo="F (archivo original)")}];')
    previo, k, p = "f0", 1, 0
    while k < n:
        p += 1
        b = [f[i:i + k] for i in range(0, n, k)]
        f1 = [x for idx, blk in enumerate(b) if idx % 2 == 0 for x in blk]
        f2 = [x for idx, blk in enumerate(b) if idx % 2 == 1 for x in blk]
        nuevo = []
        for idx in range(0, len(b), 2):
            nuevo += sorted(b[idx] + (b[idx + 1] if idx + 1 < len(b) else []))
        f = nuevo
        L.append(f'  subgraph cluster_p{p} {{ label=<<B>Pasada {p} · k = {k}</B>>; fontname="{F}"; fontsize=11; style="rounded,dashed"; color="{GRIS}";')
        L.append(f'    a{p} [label={tabla_arreglo(f1, bloques_colores(f1, k), "F1 (bloques pares)", AZUL)}];')
        L.append(f'    b{p} [label={tabla_arreglo(f2, bloques_colores(f2, k), "F2 (bloques impares)", NAR)}];')
        L.append("  }")
        L.append(f'  m{p} [label={tabla_arreglo(f, bloques_colores(f, 2 * k) if 2 * k < n else {i: VERDE2 for i in range(n)}, f"F tras fusionar: bloques ordenados de {min(2 * k, n)}", VERDE if 2 * k >= n else AZUL)}];')
        L.append(f'  {previo} -> a{p} [label=" partir en bloques de {k}"]; {previo} -> b{p};')
        L.append(f'  a{p} -> m{p} [label=" fusionar pares de bloques"]; b{p} -> m{p};')
        previo, k = f"m{p}", k * 2
    guardar(carpeta, "mezcla_directa.dot", L)


def rachas(v):
    r, actual = [], [v[0]]
    for x in v[1:]:
        if x >= actual[-1]:
            actual.append(x)
        else:
            r.append(actual)
            actual = [x]
    r.append(actual)
    return r


def colores_rachas(v):
    pal, col, k = [AZUL3, NAR2, MOR2, VERDE2], {}, 0
    for idx, r in enumerate(rachas(v)):
        for _ in r:
            col[k] = pal[idx % 4]
            k += 1
    return col


def mezcla_natural(carpeta):
    f = list(DATOS_MEZCLA)
    L = cabecera("Mezcla Natural: se distribuyen y fusionan las rachas (runs) que YA existen en los datos",
                 extra=", ranksep=0.3, nodesep=0.5")
    r = rachas(f)
    L.append(f'  f0 [label={tabla_arreglo(f, colores_rachas(f), f"F original: {len(r)} rachas naturales (color = racha)")}];')
    previo, p = "f0", 0
    while len(rachas(f)) > 1:
        p += 1
        r = rachas(f)
        f1 = [x for i, c in enumerate(r) if i % 2 == 0 for x in c]
        f2 = [x for i, c in enumerate(r) if i % 2 == 1 for x in c]
        r1, r2 = rachas(f1), rachas(f2)   # rachas reales dentro de cada archivo (pueden soldarse)
        nuevo = []
        for i in range(max(len(r1), len(r2))):
            nuevo += sorted((r1[i] if i < len(r1) else []) + (r2[i] if i < len(r2) else []))
        f = nuevo
        L.append(f'  subgraph cluster_p{p} {{ label=<<B>Pasada {p}</B>>; fontname="{F}"; fontsize=11; style="rounded,dashed"; color="{GRIS}";')
        L.append(f'    a{p} [label={tabla_arreglo(f1, colores_rachas(f1), f"F1: {len(r1)} racha(s)", AZUL)}];')
        L.append(f'    b{p} [label={tabla_arreglo(f2, colores_rachas(f2), f"F2: {len(r2)} racha(s)", NAR)}];')
        L.append("  }")
        nr = len(rachas(f))
        L.append(f'  m{p} [label={tabla_arreglo(f, colores_rachas(f) if nr > 1 else {i: VERDE2 for i in range(len(f))}, f"F tras fusionar: {nr} racha(s)" + (" ⇒ ORDENADO" if nr == 1 else ""), VERDE if nr == 1 else AZUL)}];')
        L.append(f'  {previo} -> a{p} [label=" distribuir rachas alternadas"]; {previo} -> b{p};')
        L.append(f'  a{p} -> m{p} [label=" fusionar racha i de F1 con racha i de F2"]; b{p} -> m{p};')
        previo = f"m{p}"
    L.append(f'  nota [label=<<FONT POINT-SIZE="10" COLOR="{GRIS}">Mismos datos que la mezcla directa: {p} pasadas en lugar de 4. Si F ya estuviera ordenado (1 racha), terminaría tras una sola lectura: Ω(n).</FONT>>];')
    L.append(f'  {previo} -> nota [style=invis];')
    guardar(carpeta, "mezcla_natural.dot", L)


# ─────────────────────────── Tarea 5.2: diagrama de clases ───────────────────────────
def esc(s):
    return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")


def clase(nid, nombre, est, atributos, metodos, color=AZUL3):
    def filas(items):
        return "".join(f'<TR><TD ALIGN="LEFT">{esc(i)}</TD></TR>' for i in items) or '<TR><TD> </TD></TR>'
    e = f'<FONT POINT-SIZE="9">«{esc(est)}»</FONT><BR/>' if est else ""
    return (f'  {nid} [label=<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="3" BGCOLOR="white">'
            f'<TR><TD BGCOLOR="{color}">{e}<B>{esc(nombre)}</B></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{filas(atributos)}</TABLE></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{filas(metodos)}</TABLE></TD></TR></TABLE>>];')


def clases_banco(carpeta):
    UI, DOM, EXT, DAT = "#d5f0e0", "#d6e6f5", "#fdebd0", "#eeeeee"
    L = ["digraph UML {",
         f'  graph [label=<<B>Diagrama de clases · Tarea 5.2 Banco de pruebas de ordenamiento</B>>, labelloc=t, fontsize=17, fontname="{F}", rankdir=TB, nodesep=0.3, ranksep=0.5, bgcolor=white, newrank=true];',
         f'  node [shape=plain, fontname="{F}", fontsize=9.5];',
         f'  edge [fontname="{F}", fontsize=8.5, color="#33475b"];']
    L += [
        clase("prog", "Program", "static", [], ["+ Main(args) : int"], UI),
        clase("tui", "AplicacionTui", "static · Spectre.Console", [], ["+ Ejecutar()  (SelectionPrompt)", "+ Correr(config) : List<ResultadoEjecucion>", "+ Demo()"], UI),
        clase("vista", "VistaResultados", "static", [], ["+ MostrarTablas()  (Table, verde/rojo)", "+ MostrarGraficas()  (BarChart)", "+ MostrarFichas()"], UI),
        clase("web", "ServidorDashboard", "IDisposable · HttpListener", ["- _resultados : List<ResultadoEjecucion>", "- _tarea : Task?"],
              ["+ Iniciar(abrirNavegador)", "GET / · /api/algoritmos · /api/estado", "POST /api/ejecutar · /api/cancelar", "GET /api/resultados.csv|json"], UI),
        clase("banco", "BancoPruebas", "", ["- _config : ConfiguracionBanco"],
              ["+ Ejecutar(progreso, alTerminar, ct) : List<…>", "+ EjecutarUno(id, cond, datos, ref) : ResultadoEjecucion", "- Medir(accion) : (reloj, CPU)", "+ Entorno() : EntornoEjecucion"], DOM),
        clase("conf", "ConfiguracionBanco", "", ["+ TamanosInternos / TamanosExternos", "+ Condiciones · Algoritmos · Semilla"], [], DAT),
        clase("res", "ResultadoEjecucion", "record", ["+ Algoritmo · Condicion · N", "+ TiempoRelojMs · TiempoCpuMs", "+ Comparaciones · Escrituras", "+ LecturasDisco · Pasadas · Verificado"], [], DAT),
        clase("gen", "GeneradorDatos", "static", [], ["+ Generar(condicion, n, semilla) : int[]"], DOM),
        clase("cat", "Catalogo", "static", ["+ Internos : Dictionary<string, IOrdenamientoInterno>", "+ Externos : Dictionary<string, IOrdenamientoExterno>", "+ Intercalacion"], [], DOM),
        clase("exp", "Exportador", "static", [], ["+ Guardar(informe) → .csv + .json", "+ Cargar() : InformeBanco?"], DOM),
        clase("pru", "PruebasCorreccion", "static", [], ["+ Ejecutar() : bool  (92 casos)"], DOM),
        clase("cont", "Contadores", "", ["+ Comparaciones · Escrituras · Intercambios", "+ LecturasDisco · Pasadas · ProfundidadMaximaPila"], [], DAT),
        clase("ii", "IOrdenamientoInterno", "interface", ["+ Ficha : FichaAlgoritmo"], ["+ Ordenar(int[] datos, Contadores c)"], "#ffffff"),
        clase("ie", "IOrdenamientoExterno", "interface", ["+ Ficha : FichaAlgoritmo"], ["+ Ordenar(entrada, salida, dirTrabajo, c)"], "#ffffff"),
        clase("bur", "BurbujaSort", "", [], ["bandera de corte + frontera"], DOM),
        clase("qs", "QuickSort", "", ["+ UmbralInsercion = 16"], ["mediana de 3 + Hoare", "pila explícita (menor primero)"], DOM),
        clase("sh", "ShellSort", "", ["+ Secuencia : Shell | Knuth | Ciura"], ["+ Brechas(sec, n) : int[]"], DOM),
        clase("rx", "RadixSort", "", [], ["LSD base 256, x ^ 0x80000000"], DOM),
        clase("int", "IntercalacionExterna", "", [], ["+ Intercalar(f1, f2, salida, c)", "+ IntercalarVarios(k archivos)"], EXT),
        clase("md", "MezclaDirectaExterna", "", [], ["- Particionar(F → F1, F2, k)", "- Fusionar(F1, F2 → F, k)"], EXT),
        clase("mn", "MezclaNaturalExterna", "", ["+ RachasIniciales : long"], ["- Distribuir(F → F1, F2) : rachas", "- Fusionar(F1, F2 → F)"], EXT),
        clase("io", "LectorEnteros / EscritorEnteros", "IDisposable", ["búfer = ConfiguracionES.TamanoBufer (4 KiB)", "+ Actual · Fin (anticipación de 1)"], ["+ Avanzar() · Escribir(x)"], EXT),
    ]
    L += [
        "  prog -> tui [style=dashed, arrowhead=vee]; prog -> web [style=dashed, arrowhead=vee]; prog -> pru [style=dashed, arrowhead=vee];",
        "  tui -> vista [style=dashed, arrowhead=vee]; tui -> banco [style=dashed, arrowhead=vee, label=\" usa\"]; web -> banco [style=dashed, arrowhead=vee, label=\" Task.Run\"];",
        "  banco -> conf [arrowhead=vee]; banco -> res [style=dashed, arrowhead=vee, label=\" crea\"]; banco -> gen [style=dashed, arrowhead=vee];",
        "  banco -> cat [style=dashed, arrowhead=vee]; banco -> exp [style=dashed, arrowhead=vee]; banco -> cont [style=dashed, arrowhead=vee];",
        "  cat -> ii [arrowhead=vee, label=\" 4\"]; cat -> ie [arrowhead=vee, label=\" 2\"]; cat -> int [arrowhead=vee];",
        "  bur -> ii [style=dashed, arrowhead=onormal]; qs -> ii [style=dashed, arrowhead=onormal]; sh -> ii [style=dashed, arrowhead=onormal]; rx -> ii [style=dashed, arrowhead=onormal];",
        "  md -> ie [style=dashed, arrowhead=onormal]; mn -> ie [style=dashed, arrowhead=onormal];",
        "  int -> io [style=dashed, arrowhead=vee]; md -> io [style=dashed, arrowhead=vee]; mn -> io [style=dashed, arrowhead=vee];",
        "  {rank=same; tui; web; pru;} {rank=same; ii; ie;} {rank=same; bur; qs;} {rank=same; sh; rx;} {rank=same; md; mn;}",
        "  bur -> sh [style=invis]; qs -> rx [style=invis]; md -> int [style=invis, minlen=0];",
    ]
    guardar(carpeta, "clases_banco.dot", L)


def main():
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    d1, d2 = sys.argv[1], sys.argv[2]
    os.makedirs(d1, exist_ok=True)
    os.makedirs(d2, exist_ok=True)
    for fn in (burbuja, quicksort, shellsort, radix, intercalacion, mezcla_directa, mezcla_natural):
        fn(d1)
    clases_banco(d2)
    print("DOT generados en", d1, "y", d2)


if __name__ == "__main__":
    main()
