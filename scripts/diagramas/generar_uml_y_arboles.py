#!/usr/bin/env python3
"""Genera los .dot de la Tarea 4.2 (árboles de los 3 casos de eliminación y diagrama de clases)."""
import sys, os

OUT = sys.argv[1]
FONT = "DejaVu Sans"

def arbol(valores):
    raiz = None
    def ins(n, v):
        if n is None:
            return [v, None, None]
        if v < n[0]:
            n[1] = ins(n[1], v)
        elif v > n[0]:
            n[2] = ins(n[2], v)
        return n
    for v in valores:
        raiz = ins(raiz, v)
    return raiz

def eliminar(n, v):
    if n is None: return None
    if v < n[0]: n[1] = eliminar(n[1], v); return n
    if v > n[0]: n[2] = eliminar(n[2], v); return n
    if n[1] is None: return n[2]
    if n[2] is None: return n[1]
    s = n[2]
    while s[1] is not None: s = s[1]
    n[0] = s[0]; n[2] = eliminar(n[2], s[0]); return n

import copy

def cluster(nombre, titulo, raiz, estilos, pref):
    lineas = [f'  subgraph cluster_{nombre} {{', f'    label="{titulo}"; fontsize=15; fontname="{FONT} Bold"; color="#c9d6e3"; style="rounded"; margin=14;']
    cont = [0]
    def nid(v): return f'{pref}{v}'
    def rec(n):
        v = n[0]
        st = estilos.get(v, '')
        lineas.append(f'    {nid(v)} [label="{v}"{st}];')
        for i, hijo in ((1, n[1]), (2, n[2])):
            if hijo is None:
                if n[1] is None and n[2] is None:
                    continue
                cont[0] += 1
                inv = f'{pref}x{cont[0]}'
                lineas.append(f'    {inv} [label="", style=invis, width=0.2];')
                lineas.append(f'    {nid(v)} -- {inv} [style=invis];')
            else:
                rec(hijo)
                lineas.append(f'    {nid(v)} -- {nid(hijo[0])};')
    if raiz: rec(raiz)
    lineas.append('  }')
    return lineas

ROJO = ', fillcolor="#c0392b", fontcolor=white, color="#7b241c"'
VERDE = ', fillcolor="#1f7a4d", fontcolor=white, color="#145a32"'
AMBAR = ', fillcolor="#f5cba7", color="#ca6f1e"'

def caso(archivo, titulo, eliminar_v, estilos_antes, estilos_despues, nota):
    base = arbol([50, 30, 70, 20, 40, 60, 80, 35, 45, 65])
    despues = eliminar(copy.deepcopy(base), eliminar_v)
    l = ['graph G {', f'  graph [label="{titulo}\\n{nota}", labelloc=t, fontsize=17, fontname="{FONT} Bold", nodesep=0.25, ranksep=0.45, bgcolor=white];',
         f'  node [shape=circle, style=filled, fillcolor="#eef5fc", color="#0b3d6e", penwidth=1.6, fontname="{FONT} Bold", fontsize=14, width=0.55, fixedsize=true];',
         '  edge [color="#33475b", penwidth=1.6];']
    l += cluster('a', 'ANTES', base, estilos_antes, 'a')
    l += cluster('b', 'DESPUÉS', despues, estilos_despues, 'b')
    l.append('}')
    open(os.path.join(OUT, archivo), 'w').write('\n'.join(l) + '\n')

caso('caso1_hoja.dot', 'Caso 1 · Eliminar un nodo HOJA: Eliminar(20)', 20,
     {20: ROJO}, {30: AMBAR}, 'El padre (30) pasa a apuntar a null en su referencia Izquierdo')
caso('caso2_un_hijo.dot', 'Caso 2 · Eliminar un nodo con UN hijo: Eliminar(60)', 60,
     {60: ROJO, 65: VERDE}, {65: VERDE, 70: AMBAR}, 'El único hijo (65) sube y ocupa su lugar: 70.Izquierdo = 65')
caso('caso3_dos_hijos.dot', 'Caso 3 · Eliminar un nodo con DOS hijos: Eliminar(30)', 30,
     {30: ROJO, 35: VERDE, 40: AMBAR}, {35: VERDE, 40: AMBAR},
     'Sucesor inorden = mín(subárbol derecho) = 35:\\nse copia su dato y se elimina el 35 original (caso 1)')

# Árbol de ejemplo con anotaciones de recorrido
base = arbol([50, 30, 70, 20, 40, 60, 80, 35, 45, 65])
l = ['graph G {', f'  graph [label="ABB de ejemplo · inserción: 50 30 70 20 40 60 80 35 45 65", labelloc=t, fontsize=16, fontname="{FONT} Bold", nodesep=0.3, ranksep=0.5];',
     f'  node [shape=circle, style=filled, fillcolor="#eef5fc", color="#0b3d6e", penwidth=1.6, fontname="{FONT} Bold", fontsize=14, width=0.55, fixedsize=true];',
     '  edge [color="#33475b", penwidth=1.6];']
l += cluster('e', 'Preorden: 50 30 20 40 35 45 70 60 65 80 · Inorden: 20 30 35 40 45 50 60 65 70 80 · Postorden: 20 35 45 40 30 65 60 80 70 50', base,
             {50: ', fillcolor="#0b3d6e", fontcolor=white', 20: AMBAR, 35: AMBAR, 45: AMBAR, 65: AMBAR, 80: AMBAR}, 'e')
l.append('}')
open(os.path.join(OUT, 'abb_ejemplo.dot'), 'w').write('\n'.join(l) + '\n')

# ───────────── Diagrama de clases UML ─────────────
def clase(nid, nombre, estereotipo, atributos, metodos, color="#eef5fc"):
    def filas(items):
        if not items: return '<TR><TD ALIGN="LEFT"> </TD></TR>'
        return ''.join(f'<TR><TD ALIGN="LEFT">{i}</TD></TR>' for i in items)
    est = f'<FONT POINT-SIZE="10">«{estereotipo}»</FONT><BR/>' if estereotipo else ''
    return (f'  {nid} [label=<<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="4" BGCOLOR="white">'
            f'<TR><TD BGCOLOR="{color}">{est}<B>{nombre}</B></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{filas(atributos)}</TABLE></TD></TR>'
            f'<TR><TD><TABLE BORDER="0" CELLSPACING="0" CELLPADDING="1">{filas(metodos)}</TABLE></TD></TR>'
            f'</TABLE>>];')

def esc(s): return s.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')

def uml(archivo, titulo, clases, relaciones, rankdir='TB'):
    l = ['digraph UML {', f'  graph [label="{titulo}", labelloc=t, fontsize=17, fontname="{FONT} Bold", rankdir={rankdir}, nodesep=0.35, ranksep=0.55, bgcolor=white];',
         f'  node [shape=plain, fontname="{FONT}", fontsize=10];',
         f'  edge [fontname="{FONT}", fontsize=9, color="#33475b"];']
    for c in clases:
        nid, nombre, est, at, me = c[:5]
        color = c[5] if len(c) > 5 else "#eef5fc"
        l.append(clase(nid, esc(nombre), esc(est), [esc(a) for a in at], [esc(m) for m in me], color))
    for r in relaciones:
        l.append('  ' + r)
    l.append('}')
    open(os.path.join(OUT, archivo), 'w').write('\n'.join(l) + '\n')

AZUL = "#d6e6f5"; GRIS = "#eeeeee"; VERDEC = "#d5f0e0"
uml('clases_abb.dot', 'Diagrama de clases · Tarea 4.2 Árbol Binario de Búsqueda', [
    ('arbol', 'ArbolBinarioBusqueda<T>', 'sealed · T : IComparable<T>',
     ['+ Raiz : NodoABB<T>?', '+ Count : int', '+ EstaVacio : bool'],
     ['+ Insertar(dato: T) : ResultadoInsercion', '+ InsertarVarios(datos) : int', '+ Buscar(dato: T) : ResultadoBusqueda<T>',
      '+ Contiene(dato: T) : bool', '+ Eliminar(dato: T, estrategia) : ResultadoEliminacion<T>', '+ Minimo() / Maximo() : T',
      '+ Preorden() / Inorden() / Postorden() : List<T>', '+ PorNiveles() : List<T>', '+ Altura() : int', '+ ContarNodos() / ContarHojas() : int',
      '+ VerificarPropiedadABB() : bool', '+ DibujarJerarquico() : string', '+ DibujarVertical(anchoMaximo) : string?', '+ Limpiar() : void',
      '- ReemplazarEnPadre(padre, hijo, nuevo) : void'], AZUL),
    ('nodo', 'NodoABB<T>', 'sealed · T : IComparable<T>',
     ['+ Dato : T', '+ Izquierdo : NodoABB<T>?', '+ Derecho : NodoABB<T>?', '+ EsHoja : bool', '+ Grado : int'], ['+ NodoABB(dato: T)', '+ ToString() : string'], AZUL),
    ('rins', 'ResultadoInsercion', 'record struct', ['+ Insertado : bool', '+ Comparaciones : int', '+ Nivel : int', '+ Padre : string', '+ Lado : string'], []),
    ('rbus', 'ResultadoBusqueda<T>', 'record', ['+ Nodo : NodoABB<T>?', '+ Ruta : IReadOnlyList<T>', '+ Comparaciones : int', '+ Encontrado : bool', '+ Nivel : int'], []),
    ('reli', 'ResultadoEliminacion<T>', 'record', ['+ Caso : CasoEliminacion', '+ Reemplazo : T?', '+ Comparaciones : int', '+ Eliminado : bool'], []),
    ('caso', 'CasoEliminacion', 'enumeration', ['NoEncontrado', 'Hoja', 'UnHijoIzquierdo', 'UnHijoDerecho', 'DosHijos'], [], GRIS),
    ('estr', 'EstrategiaReemplazo', 'enumeration', ['SucesorInorden', 'PredecesorInorden'], [], GRIS),
    ('prog', 'Program', 'static', [], ['+ Main(args) : int'], VERDEC),
    ('menu', 'MenuPrincipal', 'static', [], ['+ Ejecutar() : void'], VERDEC),
    ('pru', 'PruebasABB', 'static', ['- _total, _aprobadas : int'], ['+ Ejecutar() : bool'], VERDEC),
    ('vis', 'Vistas', 'static', ['+ Ejemplo : int[]'], ['+ MostrarArbol(arbol)', '+ MostrarRecorridos(arbol)', '+ MostrarEstadisticas(arbol)'], VERDEC),
], [
    'arbol -> nodo [arrowtail=diamond, dir=back, label="  raíz 0..1"];',
    'nodo -> nodo [label=" Izquierdo / Derecho\\n 0..2", arrowhead=vee];',
    'arbol -> rins [style=dashed, arrowhead=vee, label=" crea"];',
    'arbol -> rbus [style=dashed, arrowhead=vee, label=" crea"];',
    'arbol -> reli [style=dashed, arrowhead=vee, label=" crea"];',
    'reli -> caso [arrowhead=vee];',
    'arbol -> estr [style=dashed, arrowhead=vee, label=" usa"];',
    'rbus -> nodo [arrowhead=vee];',
    'prog -> menu [style=dashed, arrowhead=vee];',
    'prog -> pru [style=dashed, arrowhead=vee];',
    'menu -> vis [style=dashed, arrowhead=vee];',
    'menu -> arbol [style=dashed, arrowhead=vee, label=" usa"];',
    'pru -> arbol [style=dashed, arrowhead=vee, label=" prueba"];',
    '{rank=same; prog;}', '{rank=same; menu; pru; vis;}',
])

uml('clases_grafo.dot', 'Diagrama de clases · Tarea 4.3 Modelado y recorrido de grafos (Dijkstra)', rankdir='TB', clases=[
    ('grafo', 'GrafoPonderado', 'sealed',
     ['- _vertices : List<Vertice>', '- _adyacencia : List<List<Arista>>', '- _indicePorClave : Dictionary<string,int>', '+ EsDirigido : bool',
      '+ CantidadVertices : int', '+ CantidadAristas : int', '+ Densidad : double'],
     ['+ AgregarVertice(nombre, clave) : int', '+ AgregarArista(origen, destino, peso) : void', '+ IndiceDe(claveONombre) : int',
      '+ Vecinos(v) : IReadOnlyList<Arista>', '+ Grado(v) : int', '+ ExisteArista(u, v) : bool', '+ Peso(u, v) : double',
      '+ ObtenerMatrizAdyacencia() : double[,]', '+ Aristas() : IEnumerable<Arista>'], AZUL),
    ('vert', 'Vertice', 'record', ['+ Indice : int', '+ Nombre : string', '+ Clave : string'], []),
    ('ari', 'Arista', 'record struct', ['+ Origen : int', '+ Destino : int', '+ Peso : double'], []),
    ('dij', 'AlgoritmoDijkstra', 'static',
     [], ['+ Ejecutar(grafo, origen, destino?) : ResultadoDijkstra', '+ DistanciasConMonticulo(grafo, origen) : double[]', '+ FloydWarshall(grafo) : double[,]'], AZUL),
    ('res', 'ResultadoDijkstra', 'sealed',
     ['+ Origen : int', '+ Distancias : IReadOnlyList<double>', '+ Predecesores : IReadOnlyList<int>', '+ Pasos : IReadOnlyList<PasoDijkstra>',
      '+ DistanciasIniciales', '+ ParadaTemprana : bool'], ['+ EsAlcanzable(destino) : bool', '+ ReconstruirRuta(destino) : List<int>'], AZUL),
    ('paso', 'PasoDijkstra', 'record', ['+ Iteracion : int', '+ Seleccionado : int', '+ DistanciaSeleccionado : double', '+ Relajaciones', '+ Distancias : double[]',
                                         '+ Predecesores : int[]', '+ Visitados : bool[]'], []),
    ('rel', 'Relajacion', 'record', ['+ Vecino : int', '+ Peso : double', '+ DistanciaAnterior : double', '+ Candidata : double', '+ Mejoro : bool', '+ YaVisitado : bool'], []),
    ('dot', 'ExportadorDot', 'static', [], ['+ Exportar(g, titulo, ruta?, arbol?) : string']),
    ('red', 'RedLogistica', 'static', ['+ Ciudades', '+ Tramos', '+ VelocidadPromedioKmH = 80', '+ MapaAscii : string'], ['+ Construir() : GrafoPonderado', '+ Tiempo(km) : string'], VERDEC),
    ('prog', 'Program', 'static', [], ['+ Main(args) : int'], VERDEC),
    ('menu', 'MenuPrincipal', 'static', [], ['+ Ejecutar() : void', '+ Demo() : void'], VERDEC),
    ('vis', 'VistasGrafo', 'static', [], ['+ MostrarTopologia / ListaAdyacencia / MatrizAdyacencia', '+ MostrarTraza / TablaIteraciones', '+ MostrarRuta / TodasLasRutas / TodosLosPares'], VERDEC),
    ('pru', 'PruebasGrafo', 'static', [], ['+ Ejecutar() : bool'], VERDEC),
], relaciones=[
    'grafo -> vert [arrowtail=diamond, dir=back, label=" 1..*"];',
    'grafo -> ari [arrowtail=diamond, dir=back, label=" 0..*"];',
    'dij -> grafo [style=dashed, arrowhead=vee, label=" lee"];',
    'dij -> res [style=dashed, arrowhead=vee, label=" crea"];',
    'res -> paso [arrowtail=diamond, dir=back, label=" 1..V"];',
    'paso -> rel [arrowtail=diamond, dir=back, label=" 0..grado"];',
    'dot -> grafo [style=dashed, arrowhead=vee];',
    'dot -> res [style=dashed, arrowhead=vee];',
    'red -> grafo [style=dashed, arrowhead=vee, label=" construye"];',
    'prog -> menu [style=dashed, arrowhead=vee];', 'prog -> pru [style=dashed, arrowhead=vee];', 'prog -> dot [style=dashed, arrowhead=vee];',
    'menu -> vis [style=dashed, arrowhead=vee];', 'menu -> red [style=dashed, arrowhead=vee];',
    'vis -> dij [style=dashed, arrowhead=vee];', 'pru -> dij [style=dashed, arrowhead=vee];',
    '{rank=same; prog; menu; vis; pru;}', '{rank=same; red; dij; dot;}', '{rank=same; grafo; res;}', '{rank=same; vert; ari; paso;}',
])
print("ok")
