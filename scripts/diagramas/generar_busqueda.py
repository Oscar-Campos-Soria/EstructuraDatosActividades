#!/usr/bin/env python3
"""
Genera los diagramas DOT (Graphviz) de la Unidad 6:

  Tarea 6.1: reducción del espacio de búsqueda (binaria frente a secuencial) y resolución de colisiones
             (encadenamiento separado, sondeo lineal y doble dispersión) con las mismas claves.
  Tarea 6.2: diagrama de clases del sistema de evaluación empírica.

Los estados se CALCULAN ejecutando los algoritmos aquí mismo (mismas reglas que el código C#).

Uso:
    python3 scripts/diagramas/generar_busqueda.py Tarea6_1_CuadroComparativoBusqueda/diagramas \
                                                  Tarea6_2_EvaluacionEmpiricaBusqueda/diagramas
    for f in Tarea6_*/diagramas/*.dot; do dot -Tsvg "$f" -o "${f%.dot}.svg"; done
"""
import os
import sys

F = "DejaVu Sans"
AZUL, AZUL3 = "#0b3d6e", "#d6e6f5"
VERDE, VERDE2 = "#1f7a4d", "#d5f0e0"
NAR, NAR2 = "#b9770e", "#fdebd0"
ROJO, ROJO2 = "#922b21", "#fadbd8"
MOR, MOR2 = "#6c3483", "#ebdef0"
GRIS, GRIS2 = "#5d6d7e", "#eef0f2"


def cab(titulo, rankdir="TB", extra=""):
    return ["digraph G {",
            f'  graph [label=<<B>{titulo}</B>>, labelloc=t, fontsize=17, fontname="{F}", rankdir={rankdir}, bgcolor=white, nodesep=0.3, ranksep=0.3, pad=0.2{extra}];',
            f'  node [shape=plain, fontname="{F}", fontsize=11];',
            f'  edge [color="{GRIS}", penwidth=1.3, fontname="{F}", fontsize=10, fontcolor="#33475b", arrowsize=0.7];']


def guardar(carpeta, nombre, L):
    with open(os.path.join(carpeta, nombre), "w", encoding="utf-8") as f:
        f.write("\n".join(L + ["}"]) + "\n")


def fila_arreglo(valores, colores, titulo, color_titulo=AZUL, indices=True):
    idx = "".join(f'<TD BORDER="0"><FONT POINT-SIZE="8" COLOR="{GRIS}">{i}</FONT></TD>' for i in range(len(valores))) if indices else ""
    cel = "".join(f'<TD WIDTH="30" BGCOLOR="{colores.get(i, "white")}">{v}</TD>' for i, v in enumerate(valores))
    return (f'<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" COLOR="#7f8c8d">'
            f'<TR><TD COLSPAN="{len(valores)}" BORDER="0" ALIGN="LEFT"><FONT POINT-SIZE="10" COLOR="{color_titulo}"><B>{esc(titulo)}</B></FONT></TD></TR>'
            + (f"<TR>{idx}</TR>" if indices else "") + f"<TR>{cel}</TR></TABLE>>")


# ───────────── 1. Binaria frente a secuencial ─────────────
def binaria_vs_secuencial(carpeta):
    a = [3, 8, 12, 17, 21, 26, 30, 34, 39, 43, 47, 52, 58, 61, 66, 72]
    x = 58
    n = len(a)
    L = cab(f"Reducción del espacio de búsqueda: buscar {x} en n = {n} elementos ordenados", rankdir="TB", extra=", newrank=true, nodesep=0.6")
    # Secuencial
    L.append(f'  subgraph cluster_s {{ label=<<B>Búsqueda secuencial</B><BR/><FONT POINT-SIZE="10">descarta 1 elemento por comparación → {a.index(x) + 1} comparaciones (peor caso n = {n})</FONT>>; '
             f'fontname="{F}"; fontsize=13; style=rounded; color="{ROJO}"; margin=12;')
    pasos = [0, 1, 2, 3, a.index(x)]
    previo = None
    for k, i in enumerate(pasos):
        col = {j: GRIS2 for j in range(i)}
        col[i] = VERDE2 if a[i] == x else ROJO2
        etiqueta = f"comparación {i + 1}: a[{i}] = {a[i]} {'= ' + str(x) + ' ✔' if a[i] == x else '≠ ' + str(x)}"
        if k == len(pasos) - 1 and i > pasos[-2] + 1:
            etiqueta = f"… comparaciones 5 a {i}: a[4..{i - 1}] ≠ {x} …  comparación {i + 1}: a[{i}] = {x} ✔"
        L.append(f'    s{k} [label={fila_arreglo(a, col, etiqueta, VERDE if a[i] == x else ROJO, indices=(k == 0))}];')
        if previo:
            L.append(f"    {previo} -> s{k};")
        previo = f"s{k}"
    L.append("  }")
    # Binaria
    L.append(f'  subgraph cluster_b {{ label=<<B>Búsqueda binaria</B><BR/><FONT POINT-SIZE="10">descarta la MITAD por comparación → ⌊log₂ {n}⌋ + 1 = 5 comparaciones como máximo</FONT>>; '
             f'fontname="{F}"; fontsize=13; style=rounded; color="{AZUL}"; margin=12;')
    bajo, alto, k, previo = 0, n - 1, 0, None
    while bajo <= alto:
        medio = bajo + (alto - bajo) // 2
        col = {j: GRIS2 for j in range(n) if j < bajo or j > alto}
        for j in range(bajo, alto + 1):
            col[j] = AZUL3
        col[medio] = VERDE2 if a[medio] == x else NAR2
        rel = "=" if a[medio] == x else ("<" if a[medio] < x else ">")
        decision = "¡encontrado!" if rel == "=" else ("→ mitad derecha" if rel == "<" else "→ mitad izquierda")
        L.append(f'    b{k} [label={fila_arreglo(a, col, f"iteración {k + 1}: [{bajo}, {alto}] ({alto - bajo + 1} candidatos) · medio = {medio}: {a[medio]} {rel} {x} {decision}", VERDE if rel == "=" else AZUL, indices=(k == 0))}];')
        if previo:
            L.append(f"    {previo} -> b{k};")
        previo = f"b{k}"
        k += 1
        if rel == "=":
            break
        if rel == "<":
            bajo = medio + 1
        else:
            alto = medio - 1
    L.append("  }")
    L.append(f'  nota [label=<<FONT POINT-SIZE="10" COLOR="{GRIS}">gris = descartado · azul = intervalo vigente · naranja = elemento central comparado · verde = encontrado<BR/>'
             f'Con n = 100 000: secuencial ≈ 50 000 comparaciones (exitosa) y 100 000 (fallida); binaria ≈ 16 y 17.</FONT>>];')
    L.append(f"  s{len(pasos) - 1} -> nota [style=invis]; {previo} -> nota [style=invis];")
    guardar(carpeta, "binaria_vs_secuencial.dot", L)


# ───────────── 2. Resolución de colisiones ─────────────
CLAVES = [5, 16, 27, 38, 3, 14, 9, 21]
M = 11


def colisiones(carpeta):
    L = cab(f"Resolución de colisiones · m = {M}, h₁(k) = k mod {M}, h₂(k) = 1 + k mod {M - 1} · claves: {', '.join(map(str, CLAVES))}",
            rankdir="TB", extra=", nodesep=0.45, ranksep=0.25")
    # Encadenamiento (inserción al inicio)
    cub = [[] for _ in range(M)]
    col_enc = 0
    for k in CLAVES:
        if cub[k % M]:
            col_enc += 1
        cub[k % M].insert(0, k)
    filas = ""
    for i, c in enumerate(cub):
        nodos = "".join(f'<TD BGCOLOR="{AZUL3}" BORDER="1">{v}</TD><TD BORDER="0">→</TD>' for v in c)
        filas += (f'<TR><TD BGCOLOR="{NAR2 if len(c) > 1 else ("white" if not c else VERDE2)}" BORDER="1"><B>{i}</B></TD><TD BORDER="0">→</TD>{nodos}'
                  f'<TD BORDER="0" ALIGN="LEFT"><FONT COLOR="{GRIS}">null</FONT></TD></TR>')
    enc = (f'<<TABLE BORDER="1.5" COLOR="{VERDE}" CELLBORDER="0" CELLSPACING="2" CELLPADDING="3" STYLE="ROUNDED">'
           f'<TR><TD COLSPAN="12"><FONT COLOR="{VERDE}" POINT-SIZE="12"><B>Encadenamiento separado</B></FONT></TD></TR>{filas}'
           f'<TR><TD COLSPAN="12" ALIGN="LEFT"><FONT POINT-SIZE="9">{col_enc} colisiones · cadena más larga = {max(map(len, cub))}<BR/>'
           f'la colisión se resuelve FUERA del arreglo (nodo nuevo al inicio)<BR/>α puede superar 1 · exitosa 1 + α/2 · fallida α</FONT></TD></TR></TABLE>>')
    L.append(f"  enc [label={enc}];")

    def abierto(paso_fn, nombre, color, fondo):
        celdas = [None] * M
        cols, sondeos = 0, []
        for k in CLAVES:
            i, paso, ruta = k % M, paso_fn(k), []
            while celdas[i] is not None:
                ruta.append(i)
                cols += 1
                i = (i + paso) % M
            celdas[i] = k
            sondeos.append((k, ruta + [i]))
        idx = "".join(f'<TD BORDER="0"><FONT POINT-SIZE="8" COLOR="{GRIS}">{i}</FONT></TD>' for i in range(M))
        cel = "".join(f'<TD WIDTH="30" BGCOLOR="{fondo if v is not None else "white"}">{"" if v is None else v}</TD>' for v in celdas)
        rutas = "<BR/>".join(f"{k}: " + " → ".join(map(str, r)) for k, r in sondeos if len(r) > 1)
        # agrupamientos: rachas de celdas ocupadas contiguas
        mayor, actual = 0, 0
        for v in celdas + celdas:
            actual = actual + 1 if v is not None else 0
            mayor = max(mayor, min(actual, M))
        return (f'<<TABLE BORDER="1.5" COLOR="{color}" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" STYLE="ROUNDED">'
                f'<TR><TD COLSPAN="{M}" BORDER="0"><FONT COLOR="{color}" POINT-SIZE="12"><B>{nombre}</B></FONT></TD></TR>'
                f'<TR>{idx}</TR><TR>{cel}</TR>'
                f'<TR><TD COLSPAN="{M}" BORDER="0" ALIGN="LEFT" BALIGN="LEFT"><FONT POINT-SIZE="9">{cols} colisiones · bloque contiguo ocupado más largo = {mayor}<BR/>'
                f'secuencias de sondeo con colisión:<BR/>{rutas}</FONT></TD></TR></TABLE>>')

    L.append(f'  lin [label={abierto(lambda k: 1, "Direccionamiento abierto · sondeo lineal (paso 1)", ROJO, ROJO2)}];')
    L.append(f'  dob [label={abierto(lambda k: 1 + k % (M - 1), "Direccionamiento abierto · doble dispersión (paso h₂)", MOR, MOR2)}];')
    L.append('  enc -> lin [style=invis]; lin -> dob [style=invis];')
    L.append(f'  nota [label=<<FONT POINT-SIZE="10" COLOR="{GRIS}">Sondeo lineal: las claves de h₁ = 5 y h₁ = 3 llenan celdas consecutivas y forman un bloque (agrupamiento primario):<BR/>'
             f'cualquier clave que caiga en el bloque recorre hasta su final. Doble dispersión: cada clave salta con su propio paso h₂(k), así que las secuencias no se alinean.</FONT>>];')
    L.append("  {rank=same; enc;} dob -> nota [style=invis];")
    guardar(carpeta, "colisiones_hash.dot", L)


# ───────────── 3. Diagrama de clases de la Tarea 6.2 ─────────────
def esc(s):
    return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;")


def clase(nid, nombre, est, atr, met, color=AZUL3):
    def f(items):
        return "".join(f'<TR><TD ALIGN="LEFT">{esc(i)}</TD></TR>' for i in items) or "<TR><TD> </TD></TR>"
    e = f'<FONT POINT-SIZE="9">«{esc(est)}»</FONT><BR/>' if est else ""
    return (f'  {nid} [label=<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="3" BGCOLOR="white">'
            f'<TR><TD BGCOLOR="{color}">{e}<B>{esc(nombre)}</B></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{f(atr)}</TABLE></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{f(met)}</TABLE></TD></TR></TABLE>>];')


def clases(carpeta):
    UI, DOM, HASH, DAT = "#d5f0e0", "#d6e6f5", "#ebdef0", "#eeeeee"
    L = ["digraph UML {",
         f'  graph [label=<<B>Diagrama de clases · Tarea 6.2 Evaluación empírica de métodos de búsqueda</B>>, labelloc=t, fontsize=17, fontname="{F}", rankdir=TB, nodesep=0.3, ranksep=0.5, bgcolor=white, newrank=true];',
         f'  node [shape=plain, fontname="{F}", fontsize=9.5];',
         f'  edge [fontname="{F}", fontsize=8.5, color="#33475b"];']
    L += [
        clase("prog", "Program", "static", [], ["+ Main(args) : int"], UI),
        clase("tui", "AplicacionTui", "static · Spectre.Console", [], ["+ Ejecutar()  (SelectionPrompt)", "+ Correr(config)  (Progress)", "+ PasoAPaso(conjunto, clave)", "+ DemostracionHash()"], UI),
        clase("vista", "VistaResultados", "static", [], ["+ MostrarTamano() · MostrarFactorCarga()", "+ MostrarGraficas()  (BarChart)"], UI),
        clase("web", "ServidorDashboard", "HttpListener :5066", [], ["POST /api/buscar (pasos en vivo)", "GET /api/demo-hash", "POST /api/ejecutar · GET /api/estado", "GET /api/resultados.csv|json"], UI),
        clase("exp", "ExperimentoBusqueda", "", ["+ MinimoMs = 25 · RepeticionesMaximas"], ["+ Ejecutar(progreso, alTerminar, ct)", "+ MedirMetodo(exp, id, conjunto, α)", "- MedirLote(…) : conteo + tiempo"], DOM),
        clase("cat", "Catalogo", "static", ["+ Fichas : FichaBusqueda[6]"], ["+ Construir(id, datos, α, out est) : IBuscador", "+ Teoria(id, escenario, n, α)", "+ CrearTabla(id, n, α)"], DOM),
        clase("gen", "GeneradorClaves", "static", [], ["+ Generar(n, k, semilla) : ConjuntoPrueba"], DOM),
        clase("exp2", "Exportador", "static", [], ["+ Guardar → resultados_busqueda.csv / .json"], DOM),
        clase("ib", "IBuscador", "interface", [], ["+ Buscar(clave) : ResultadoBusqueda", "+ Correcto(clave, r, debeExistir)", "+ Pasos(clave)"], "#ffffff"),
        clase("res", "ResultadoBusqueda", "record struct", ["+ Encontrado · IndiceOCuba", "+ Comparaciones · Iteraciones", "+ ComparacionesLimite · Ticks"], [], DAT),
        clase("rex", "ResultadoExperimento", "record", ["+ N · Escenario · α", "+ Comparaciones prom/máx/mín", "+ Iteraciones · Teoría · ns"], [], DAT),
        clase("sec", "BusquedaSecuencial", "static", [], ["+ Estandar(datos, clave)", "+ ConCentinela(datos[n+1], clave)", "+ OrdenadaConCorte(ordenados, clave)"], DOM),
        clase("bin", "BusquedaBinaria", "static", [], ["+ Iterativa(ordenados, clave)", "+ Recursiva(ordenados, clave)", "+ LimiteInferior / LimiteSuperior", "+ PuntoMedio(bajo, alto)"], DOM),
        clase("ith", "ITablaHash<TClave, TValor>", "interface", ["+ Count · Capacidad · FactorCarga", "+ ColisionesTotales · Redimensionamientos"], ["+ Insertar(k, v) : ResultadoInsercion", "+ Buscar(k, out v) : ResultadoBusqueda", "+ Eliminar(k) · Pasos(k) · Instantanea()"], "#ffffff"),
        clase("enc", "TablaHashEncadenamiento<TClave, TValor>", "", ["- _cubetas : NodoHash[] (m primo)", "+ FactorCargaMaximo (1.0)"], ["- Redimensionar(primo ≥ 2m)", "+ LongitudMaximaCadena"], HASH),
        clase("nodo", "NodoHash<TClave, TValor>", "", ["+ Clave · Valor · Codigo", "+ Siguiente : NodoHash?"], [], HASH),
        clase("abi", "TablaHashDireccionamientoAbierto<TClave, TValor>", "", ["- _estados : EstadoCelda[] (Vacia/Ocupada/Borrada)", "- _claves · _valores · _codigos", "+ Sondeo : Lineal | DobleDispersion"], ["+ Paso(codigo) = 1 | 1 + k mod (m−1)", "- Redimensionar (limpia lápidas)"], HASH),
        clase("fh", "FuncionesHash", "static", [], ["+ CodigoClave<T>(k) · Polinomica(s)", "+ Division · Multiplicacion (Knuth)", "+ Plegamiento · MitadCuadrado", "+ SiguientePrimo(n)"], HASH),
    ]
    L += [
        "  prog -> tui [style=dashed, arrowhead=vee]; prog -> web [style=dashed, arrowhead=vee]; tui -> vista [style=dashed, arrowhead=vee];",
        "  tui -> exp [style=dashed, arrowhead=vee]; web -> exp [style=dashed, arrowhead=vee, label=\" Task.Run\"]; web -> cat [style=dashed, arrowhead=vee];",
        "  exp -> cat [style=dashed, arrowhead=vee]; exp -> gen [style=dashed, arrowhead=vee]; exp -> exp2 [style=dashed, arrowhead=vee]; exp -> rex [style=dashed, arrowhead=vee, label=\" crea\"];",
        "  cat -> ib [style=dashed, arrowhead=vee, label=\" crea 6 adaptadores\"]; ib -> sec [style=dashed, arrowhead=vee]; ib -> bin [style=dashed, arrowhead=vee]; ib -> ith [style=dashed, arrowhead=vee];",
        "  sec -> res [style=dashed, arrowhead=vee]; bin -> res [style=dashed, arrowhead=vee];",
        "  enc -> ith [style=dashed, arrowhead=onormal]; abi -> ith [style=dashed, arrowhead=onormal]; enc -> nodo [arrowtail=diamond, dir=back, label=\" 0..*\"];",
        "  enc -> fh [style=dashed, arrowhead=vee]; abi -> fh [style=dashed, arrowhead=vee];",
        "  {rank=same; tui; web;} {rank=same; sec; bin; ith;} {rank=same; enc; abi;}",
    ]
    with open(os.path.join(carpeta, "clases_busqueda.dot"), "w", encoding="utf-8") as f:
        f.write("\n".join(L + ["}"]) + "\n")


def main():
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    d1, d2 = sys.argv[1], sys.argv[2]
    os.makedirs(d1, exist_ok=True)
    os.makedirs(d2, exist_ok=True)
    binaria_vs_secuencial(d1)
    colisiones(d1)
    clases(d2)
    print("DOT generados en", d1, "y", d2)


if __name__ == "__main__":
    main()
