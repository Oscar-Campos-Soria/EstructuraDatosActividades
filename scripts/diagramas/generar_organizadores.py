#!/usr/bin/env python3
"""Genera los .dot de los organizadores gráficos de la Tarea 4.1."""
import sys, os
OUT = sys.argv[1]
F = "DejaVu Sans"
AZUL, AZUL2, AZUL3 = "#0b3d6e", "#164f86", "#d6e6f5"
VERDE, VERDE2 = "#1f7a4d", "#d5f0e0"
NAR, NAR2 = "#b9770e", "#fdebd0"
MOR, MOR2 = "#6c3483", "#ebdef0"
ROJO, ROJO2 = "#922b21", "#fadbd8"
GRIS = "#5d6d7e"

def esc(s):
    return s.replace('&', '&amp;').replace('<', '&lt;').replace('>', '&gt;')

def caja(titulo, lineas=(), fondo=AZUL3, borde=AZUL, ancho=None, tam=11, ttam=13, color_titulo=None):
    w = f' WIDTH="{ancho}"' if ancho else ''
    ct = color_titulo or borde
    filas = ''.join(f'<TR><TD ALIGN="LEFT" BALIGN="LEFT"><FONT POINT-SIZE="{tam}">{l}</FONT></TD></TR>' for l in lineas)
    return (f'<<TABLE BORDER="1.5" COLOR="{borde}" CELLBORDER="0" CELLSPACING="0" CELLPADDING="5" BGCOLOR="{fondo}" STYLE="ROUNDED"{w}>'
            f'<TR><TD ALIGN="CENTER"><FONT POINT-SIZE="{ttam}" COLOR="{ct}"><B>{titulo}</B></FONT></TD></TR>{filas}</TABLE>>')

def escribir(nombre, lineas):
    open(os.path.join(OUT, nombre), 'w').write('\n'.join(lineas) + '\n')

def cabecera(tipo, titulo, rankdir='LR', extra=''):
    return [f'{tipo} G {{',
            f'  graph [label=<<B>{titulo}</B>>, labelloc=t, fontsize=20, fontname="{F}", rankdir={rankdir}, bgcolor=white, nodesep=0.18, ranksep=0.45, pad=0.25{extra}];',
            f'  node [shape=plain, fontname="{F}"];',
            f'  edge [color="{GRIS}", penwidth=1.4, fontname="{F}", fontsize=10, fontcolor="#33475b", arrowsize=0.7];']

# ══════════════════ ORGANIZADOR 1A · Cuadro sinóptico: clasificación de árboles ══════════════════
L = cabecera('digraph', 'Organizador 1 · Cuadro sinóptico de ÁRBOLES: clasificación y aplicaciones',
             extra=', splines=ortho')
B = lambda s: f'<B>{s}</B>'
L.append('  raiz [label=' + caja('ÁRBOL', [
    'Estructura <B>no lineal jerárquica</B>:',
    'grafo conexo y acíclico con un nodo raíz.',
    'n nodos ⇒ exactamente n − 1 aristas.',
    'Camino único entre cualquier par de nodos.'], fondo=AZUL, borde=AZUL, color_titulo="white", ttam=18).replace(f'<FONT POINT-SIZE="11">', '<FONT POINT-SIZE="11" COLOR="white">') + '];')

tipos = [
    ('gen', 'Árbol general (n-ario)', ['Cada nodo puede tener <B>cualquier número</B> de hijos.', 'Representación: hijo-izquierdo / hermano-derecho.'],
     ['Sistemas de archivos (directorios)', 'DOM de HTML/XML, organigramas', 'Árbol sintáctico (AST) de un compilador'], AZUL3, AZUL),
    ('bin', 'Árbol binario', ['Cada nodo tiene <B>a lo más 2 hijos</B> (izquierdo y derecho).', 'Nodos máx. en el nivel k: 2<SUP>k</SUP>.'],
     ['Árboles de expresiones aritméticas', 'Codificación de Huffman (compresión)', 'Árboles de decisión (IA)'], AZUL3, AZUL),
    ('abb', 'Árbol Binario de Búsqueda (ABB)', ['Izq. &lt; raíz &lt; der. en todo subárbol.', 'Buscar/insertar/eliminar O(h):', 'O(log n) balanceado · O(n) degenerado.', 'Inorden ⇒ datos ordenados.'],
     ['Tablas de símbolos de compiladores', 'Diccionarios y conjuntos ordenados', 'Índices en memoria, autocompletado'], VERDE2, VERDE),
    ('bal', 'Árboles balanceados (autobalanceados)', ['Garantizan altura O(log n)', 'reestructurándose con <B>rotaciones</B>', 'después de insertar o eliminar.'],
     [], VERDE2, VERDE),
    ('mul', 'Árboles multicamino (m-vías)', ['Nodos con <B>muchas claves e hijos</B> (orden m).', 'Poca altura ⇒ pocos accesos a disco.', 'Todas las hojas en el mismo nivel.'],
     [], NAR2, NAR),
    ('heap', 'Heap (montículo)', ['Árbol binario <B>completo</B> con orden padre–hijo:', 'max-heap: padre ≥ hijos · min-heap: padre ≤ hijos.', 'Se guarda en arreglo: hijos de i → 2i+1, 2i+2.', 'Insertar/extraer O(log n) · ver tope O(1).'],
     ['Colas de prioridad (PriorityQueue&lt;T&gt; de .NET)', 'Heapsort; Dijkstra y Prim', 'Planificadores de procesos del SO'], MOR2, MOR),
]
L.append('  clasif [label=' + caja('CLASIFICACIÓN', ['por número de hijos, orden y balance'], fondo="white", borde=AZUL2) + '];')
L.append('  raiz -> clasif;')
for nid, t, d, apps, fondo, borde in tipos:
    L.append(f'  {nid} [label=' + caja(t, d, fondo=fondo, borde=borde, ancho=290) + '];')
    L.append(f'  clasif -> {nid};')
    if apps:
        L.append(f'  {nid}_app [label=' + caja('Aplicaciones', ['• ' + a for a in apps], fondo="white", borde=borde, tam=10, ttam=11) + '];')
        L.append(f'  {nid} -> {nid}_app [style=dashed];')

sub = [
    ('bin', 'lleno', 'Lleno (estricto)', ['Cada nodo tiene 0 o 2 hijos.', 'hojas = internos + 1']),
    ('bin', 'comp', 'Completo', ['Niveles llenos salvo el último,', 'que se llena de izquierda a derecha.', 'Es la forma de un heap.']),
    ('bin', 'perf', 'Perfecto', ['Todas las hojas en el mismo nivel', 'y todo interno con 2 hijos:', 'n = 2<SUP>h+1</SUP> − 1.']),
    ('bin', 'deg', 'Degenerado', ['Cada nodo tiene un solo hijo:', 'se comporta como una lista,', 'h = n − 1 ⇒ búsqueda O(n).']),
    ('bal', 'avl', 'AVL (Adelson-Velsky y Landis, 1962)', ['|FE(x)| ≤ 1 en todo nodo,', 'FE = h(der) − h(izq).', 'Rotaciones simples y dobles.', 'h ≤ 1.44·log<SUB>2</SUB> n.',
                                                  '<I>Apps:</I> búsquedas intensivas,', 'bases de datos en memoria.']),
    ('bal', 'rn', 'Rojo-Negro', ['Nodos rojos/negros; raíz negra;', 'sin dos rojos consecutivos;', 'igual nº de negros en cada camino.', 'h ≤ 2·log<SUB>2</SUB>(n+1); menos rotaciones.',
                                 '<I>Apps:</I> std::map (C++), TreeMap (Java),', 'SortedDictionary (.NET), planificador CFS de Linux.']),
    ('mul', 'b', 'Árbol B', ['Orden m: cada nodo tiene entre ⌈m/2⌉−1', 'y m−1 claves; crece por la raíz.', '<I>Apps:</I> índices de bases de datos,', 'sistemas de archivos (NTFS, Btrfs).']),
    ('mul', 'bmas', 'Árbol B+', ['Datos solo en las hojas;', 'hojas enlazadas ⇒ consultas por rango.', '<I>Apps:</I> índices de InnoDB (MySQL),', 'PostgreSQL, SQL Server.']),
    ('mul', 'bast', 'Árbol B*', ['Nodos llenos al menos 2/3;', 'redistribuye con hermanos antes de dividir.', '<I>Apps:</I> SGBD con alta ocupación,', 'catálogos de HFS/HFS+ (Apple).']),
]
for padre, nid, t, d in sub:
    fondo = {'bin': "white", 'bal': "white", 'mul': "white"}[padre]
    borde = {'bin': AZUL, 'bal': VERDE, 'mul': NAR}[padre]
    L.append(f'  {nid} [label=' + caja(t, d, fondo=fondo, borde=borde, tam=10, ttam=11) + '];')
    L.append(f'  {padre} -> {nid};')
L.append('}')
escribir('org1_arboles_clasificacion.dot', L)

# ══════════════════ ORGANIZADOR 1B · Terminología ══════════════════
L = cabecera('digraph', 'Organizador 1 (cont.) · Terminología técnica de árboles sobre un ejemplo', rankdir='TB',
             extra=', newrank=true, compound=true')
L.append(f'  node [shape=circle, style=filled, fontname="{F} Bold", fontsize=15, width=0.6, fixedsize=true, color="{AZUL}", penwidth=1.6];')
L.append(f'  edge [arrowhead=none, penwidth=1.8, color="#33475b"];')
L.append(f'  subgraph cluster_niveles {{ style=invis; node [shape=plaintext, style="", fontname="{F}", fontsize=12, fontcolor="{GRIS}", width=1.1];'
         ' n0 [label="Nivel 0"]; n1 [label="Nivel 1"]; n2 [label="Nivel 2"]; n3 [label="Nivel 3"]; n0 -> n1 -> n2 -> n3 [style=invis]; }')
L.append(f'  A [fillcolor="{AZUL}", fontcolor=white, xlabel=<<FONT POINT-SIZE="10" COLOR="{AZUL}">raíz</FONT>>];')
for n in "BCDE":
    L.append(f'  {n} [fillcolor="{AZUL3}"];')
for n in "FGHK":
    L.append(f'  {n} [fillcolor="{VERDE2}", color="{VERDE}"];')
L.append(f'  subgraph cluster_sub {{ label=<<FONT COLOR="{NAR}"><B>Subárbol con raíz B</B></FONT>>; fontname="{F}"; fontsize=11; style="dashed,rounded"; color="{NAR}"; penwidth=1.6; B; E; F; K; }}')
L.append('  A -> B; A -> C; A -> D; B -> E; B -> F; C -> G; D -> H; E -> K;')
L.append('  {rank=same; n0; A;} {rank=same; n1; B; C; D;} {rank=same; n2; E; F; G; H;} {rank=same; n3; K;}')

# Árbol binario con factor de equilibrio
L.append(f'  subgraph cluster_fe {{ label=<<B>Factor de equilibrio en un árbol binario (AVL)</B><BR/><FONT POINT-SIZE="10">FE(x) = altura(subárbol der.) − altura(subárbol izq.) · altura(vacío) = −1</FONT>>; '
         f'fontname="{F}"; fontsize=12; style="rounded"; color="{MOR}"; penwidth=1.4; margin=12;')
fe = {'p50': ('50', '−1'), 'p30': ('30', '−1'), 'p70': ('70', '0'), 'p20': ('20', '0')}
for k, (v, f) in fe.items():
    L.append(f'    {k} [label="{v}", fillcolor="{MOR2}", color="{MOR}", xlabel=<<FONT POINT-SIZE="11" COLOR="{MOR}"><B>FE={f}</B></FONT>>];')
L.append('    px [style=invis, label=""];')
L.append('    p50 -> p30; p50 -> p70; p30 -> p20; p30 -> px [style=invis];')
L.append('  }')
L.append('  {rank=same; n1; p50;} {rank=same; n2; p30; p70;} {rank=same; n3; p20; px;}')

terminos = [
    ('Nodo raíz', 'Único nodo sin padre; origen de todo camino.', 'A'),
    ('Padre / Hijo', 'x es padre de y si existe la arista x → y.', 'B es padre de E y F'),
    ('Hermanos', 'Nodos con el mismo padre.', 'E y F; B, C y D'),
    ('Hoja (nodo externo)', 'Nodo sin hijos (grado 0).', 'F, G, H, K'),
    ('Nodo interno', 'Nodo con al menos un hijo.', 'A, B, C, D, E'),
    ('Grado', 'Nº de hijos de un nodo; el grado del árbol es el máximo.', 'grado(A) = 3 = grado del árbol'),
    ('Nivel', 'Nº de aristas desde la raíz (la raíz está en el nivel 0).', 'nivel(E) = 2'),
    ('Profundidad', 'Longitud del camino raíz → nodo (= su nivel).', 'profundidad(K) = 3'),
    ('Altura', 'Camino más largo del nodo a una hoja; altura del árbol = altura(raíz).', 'altura(B) = 2 · altura(árbol) = 3'),
    ('Subárbol', 'Un nodo junto con todos sus descendientes.', '{B, E, F, K}'),
    ('Factor de equilibrio', 'h(der) − h(izq); en un AVL debe ser −1, 0 o 1.', 'FE(50) = 0 − 1 = −1 ⇒ balanceado'),
]
filas = ''.join(f'<TR><TD ALIGN="LEFT" BGCOLOR="{AZUL3 if i % 2 == 0 else "white"}"><B>{esc(t)}</B></TD><TD ALIGN="LEFT" BGCOLOR="{AZUL3 if i % 2 == 0 else "white"}">{esc(d)}</TD>'
                f'<TD ALIGN="LEFT" BGCOLOR="{AZUL3 if i % 2 == 0 else "white"}"><FONT COLOR="{VERDE}">{esc(e)}</FONT></TD></TR>' for i, (t, d, e) in enumerate(terminos))
tabla = (f'<<TABLE BORDER="1" COLOR="{AZUL}" CELLBORDER="0" CELLSPACING="0" CELLPADDING="4"><TR><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Término</B></FONT></TD>'
         f'<TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Definición</B></FONT></TD><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>En el ejemplo</B></FONT></TD></TR>{filas}</TABLE>>')
L.append(f'  glosario [shape=plain, style="", fixedsize=false, fontname="{F}", fontsize=11, label={tabla}];')
L.append('  n3 -> glosario [style=invis, minlen=1];')
L.append('  K -> glosario [style=invis];')
L.append('}')
escribir('org1_arboles_terminologia.dot', L)

# ══════════════════ ORGANIZADOR 2A · Mapa conceptual: tipos de grafos ══════════════════
L = cabecera('digraph', 'Organizador 2 · Mapa conceptual de GRAFOS: definición y tipos', rankdir='LR', extra=', ranksep=0.5, nodesep=0.15')
L.append('  grafo [label=' + caja('GRAFO  G = (V, E)', ['V: conjunto de <B>vértices</B> (nodos)', 'E ⊆ V × V: conjunto de <B>aristas</B> (relaciones)',
                                                      'Modela relaciones <B>muchos a muchos</B>: generaliza al árbol'], fondo=AZUL, borde=AZUL, color_titulo="white", ttam=17).replace('<FONT POINT-SIZE="11">', '<FONT POINT-SIZE="11" COLOR="white">') + '];')
criterios = [
    ('c_dir', 'Orientación de las aristas', [
        ('dir', 'Dirigido (dígrafo)', ['Aristas con sentido: (u, v) ≠ (v, u)', 'grado de entrada y de salida', '<I>Ej.:</I> seguidores de X/Twitter, calles de un sentido'], AZUL3, AZUL),
        ('nodir', 'No dirigido', ['Aristas simétricas: {u, v}', 'Σ grados = 2|E|', '<I>Ej.:</I> amistad en Facebook, carreteras'], AZUL3, AZUL)]),
    ('c_peso', 'Peso de las aristas', [
        ('pond', 'Ponderado', ['Función w: E → ℝ', '(km, tiempo, costo, latencia, capacidad)', '<I>Ej.:</I> red carretera, red de datos'], VERDE2, VERDE),
        ('nopond', 'No ponderado', ['Todas las aristas valen 1', 'camino más corto = menos aristas (BFS)', '<I>Ej.:</I> grados de separación'], VERDE2, VERDE)]),
    ('c_ciclo', 'Existencia de ciclos', [
        ('cic', 'Cíclico', ['Existe un camino v → … → v', '<I>Ej.:</I> rutas de reparto circulares'], NAR2, NAR),
        ('dag', 'Acíclico · DAG', ['Dirigido y sin ciclos', 'admite <B>orden topológico</B>', '<I>Ej.:</I> dependencias (NuGet, Make),', 'historial de Git, planes de estudio'], NAR2, NAR)]),
    ('c_con', 'Conectividad', [
        ('con', 'Conexo', ['Hay camino entre todo par de vértices', '(dígrafo: fuerte o débilmente conexo)'], MOR2, MOR),
        ('discon', 'Disconexo', ['Formado por 2 o más componentes', 'conexas; se detectan con BFS o DFS'], MOR2, MOR)]),
    ('c_den', 'Densidad  |E| frente a |V|²', [
        ('denso', 'Denso', ['|E| ≈ V² (cercano a completo K<SUB>n</SUB>)', '⇒ conviene la <B>matriz de adyacencia</B>'], ROJO2, ROJO),
        ('disp', 'Disperso', ['|E| ≈ V  (la mayoría de redes reales)', '⇒ conviene la <B>lista de adyacencia</B>'], ROJO2, ROJO)]),
]
L.append('  tipos [label=' + caja('TIPOS DE GRAFOS', ['según 5 criterios independientes'], fondo="white", borde=AZUL2) + '];')
L.append('  grafo -> tipos [label="  se clasifica por"];')
for cid, ct, hojas in criterios:
    L.append(f'  {cid} [label=' + caja(ct, [], fondo="white", borde=GRIS, ttam=12) + '];')
    L.append(f'  tipos -> {cid} [label=" según"];')
    for nid, t, d, fondo, borde in hojas:
        L.append(f'  {nid} [label=' + caja(t, d, fondo=fondo, borde=borde, tam=10, ttam=12) + '];')
        L.append(f'  {cid} -> {nid};')
L.append('  dag -> dir [style=dashed, constraint=false, label=" es un caso\\n especial de", color="#b9770e", fontcolor="#b9770e"];')
L.append('  denso -> disp [dir=both, style=dotted, constraint=false, label=" se oponen"];')
L.append('}')
escribir('org2_grafos_tipos.dot', L)

# ══════════════════ ORGANIZADOR 2B · Representación computacional ══════════════════
L = cabecera('digraph', 'Organizador 2 (cont.) · Representación computacional de un mismo grafo', rankdir='TB', extra=', ranksep=0.35, nodesep=0.35')
L.append(f'  subgraph cluster_g {{ label=<<B>Grafo no dirigido ponderado</B><BR/><FONT POINT-SIZE="10">V = 4, E = 5</FONT>>; fontname="{F}"; fontsize=13; style=rounded; color="{AZUL}"; margin=14;')
L.append(f'    node [shape=circle, style=filled, fillcolor="{AZUL3}", color="{AZUL}", fontname="{F} Bold", fontsize=15, width=0.55, fixedsize=true];')
L.append(f'    edge [arrowhead=none, color="#33475b", penwidth=1.8, fontname="{F} Bold", fontsize=12];')
L.append('    A -> B [label=" e1:4"]; A -> C [label=" e2:2"]; B -> C [label=" e3:1"]; B -> D [label=" e4:5"]; C -> D [label=" e5:8"]; {rank=same; B; C;}')
L.append('  }')
inf = '∞'
mat = [['0', '4', '2', inf], ['4', '0', '1', '5'], ['2', '1', '0', '8'], [inf, '5', '8', '0']]
vs = 'ABCD'
def celda(t, bg="white", b=False):
    t2 = f'<B>{t}</B>' if b else t
    return f'<TD BGCOLOR="{bg}">{t2}</TD>'
filas = '<TR>' + celda('', AZUL3) + ''.join(celda(v, AZUL3, True) for v in vs) + '</TR>'
for i, v in enumerate(vs):
    filas += '<TR>' + celda(v, AZUL3, True) + ''.join(celda(mat[i][j], "#fef9e7" if mat[i][j] not in ('0', inf) else "white") for j in range(4)) + '</TR>'
def bloque(titulo, contenido, pie, borde):
    return (f'<<TABLE BORDER="1.5" COLOR="{borde}" CELLBORDER="0" CELLSPACING="0" CELLPADDING="6" STYLE="ROUNDED" BGCOLOR="white">'
            f'<TR><TD><FONT POINT-SIZE="13" COLOR="{borde}"><B>{titulo}</B></FONT></TD></TR><TR><TD>{contenido}</TD></TR>'
            f'<TR><TD ALIGN="LEFT" BALIGN="LEFT"><FONT POINT-SIZE="10">{pie}</FONT></TD></TR></TABLE>>')
matriz = f'<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="5" COLOR="#aab7c4">{filas}</TABLE>'
L.append('  mat [label=' + bloque('Matriz de adyacencia (V × V)', matriz,
         'M[i][j] = w(i, j); ∞ (o 0) si no hay arista.<BR/>Simétrica si el grafo es no dirigido.<BR/>'
         '<B>Espacio O(V²)</B> · ¿existe (u,v)? <B>O(1)</B><BR/>vecinos de u: O(V) · agregar vértice: O(V²)<BR/>Ideal para grafos <B>densos</B> y para Floyd–Warshall.', AZUL) + '];')
lista_rows = ''
ady = {'A': [('B', 4), ('C', 2)], 'B': [('A', 4), ('C', 1), ('D', 5)], 'C': [('A', 2), ('B', 1), ('D', 8)], 'D': [('B', 5), ('C', 8)]}
for v in vs:
    nodos = ''.join(f'<TD BGCOLOR="{VERDE2}" BORDER="1">{d} | {w}</TD><TD>→</TD>' for d, w in ady[v])
    lista_rows += f'<TR><TD BGCOLOR="{AZUL3}" BORDER="1"><B>{v}</B></TD><TD>→</TD>{nodos}<TD>null</TD></TR>'
lista = f'<TABLE BORDER="0" CELLBORDER="0" CELLSPACING="3" CELLPADDING="3" COLOR="#7f8c8d">{lista_rows}</TABLE>'
L.append('  lista [label=' + bloque('Lista de adyacencia', lista,
         'Arreglo de V listas con (vecino | peso).<BR/>No dirigido: cada arista aparece 2 veces.<BR/>'
         '<B>Espacio O(V + E)</B> · ¿existe (u,v)? <B>O(grado(u))</B><BR/>vecinos de u: <B>O(grado(u))</B> · agregar arista: O(1)<BR/>Ideal para grafos <B>dispersos</B>, BFS, DFS y Dijkstra.', VERDE) + '];')
inc = {'A': ['1', '1', '0', '0', '0'], 'B': ['1', '0', '1', '1', '0'], 'C': ['0', '1', '1', '0', '1'], 'D': ['0', '0', '0', '1', '1']}
filas = '<TR>' + celda('', NAR2) + ''.join(celda(f'e{k}', NAR2, True) for k in range(1, 6)) + '</TR>'
for v in vs:
    filas += '<TR>' + celda(v, NAR2, True) + ''.join(celda(x, "#fef9e7" if x == '1' else "white") for x in inc[v]) + '</TR>'
incid = f'<TABLE BORDER="0" CELLBORDER="1" CELLSPACING="0" CELLPADDING="5" COLOR="#aab7c4">{filas}</TABLE>'
L.append('  inc [label=' + bloque('Matriz de incidencia (V × E)', incid,
         'B[v][e] = 1 si v es extremo de e<BR/>(dígrafo: −1 origen, +1 destino).<BR/>'
         '<B>Espacio O(V · E)</B> · ¿existe (u,v)? <B>O(E)</B><BR/>Cada columna tiene exactamente 2 entradas no nulas.<BR/>Útil en hipergrafos, flujo en redes y análisis de circuitos.', NAR) + '];')
L.append('  D -> lista [style=invis]; ')
L.append(f'  cmp [label=<<TABLE BORDER="1" COLOR="{AZUL}" CELLBORDER="1" CELLSPACING="0" CELLPADDING="5">'
         f'<TR><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Operación</B></FONT></TD><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Matriz de adyacencia</B></FONT></TD>'
         f'<TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Lista de adyacencia</B></FONT></TD><TD BGCOLOR="{AZUL}"><FONT COLOR="white"><B>Matriz de incidencia</B></FONT></TD></TR>'
         '<TR><TD ALIGN="LEFT">Espacio</TD><TD>O(V²)</TD><TD>O(V + E)</TD><TD>O(V · E)</TD></TR>'
         '<TR><TD ALIGN="LEFT">¿Existe la arista (u, v)?</TD><TD>O(1)</TD><TD>O(grado(u))</TD><TD>O(E)</TD></TR>'
         '<TR><TD ALIGN="LEFT">Recorrer vecinos de u</TD><TD>O(V)</TD><TD>O(grado(u))</TD><TD>O(E)</TD></TR>'
         '<TR><TD ALIGN="LEFT">Agregar arista</TD><TD>O(1)</TD><TD>O(1)</TD><TD>O(V · E) (nueva columna)</TD></TR>'
         '<TR><TD ALIGN="LEFT">BFS / DFS completos</TD><TD>O(V²)</TD><TD>O(V + E)</TD><TD>O(V · E)</TD></TR>'
         '<TR><TD ALIGN="LEFT">Ejemplo V = 10<SUP>6</SUP>, E = 5·10<SUP>6</SUP> (red vial)</TD><TD>10<SUP>12</SUP> celdas (inviable)</TD><TD>≈ 1.1·10<SUP>7</SUP> entradas</TD><TD>5·10<SUP>12</SUP> celdas</TD></TR>'
         '</TABLE>>];')
L.append('  {rank=same; mat; lista; inc;}')
L.append('  mat -> cmp [style=invis]; lista -> cmp [style=invis]; inc -> cmp [style=invis];')
L.append('}')
escribir('org2_grafos_representacion.dot', L)

# ══════════════════ ORGANIZADOR 2C · Algoritmos y aplicaciones ══════════════════
L = cabecera('digraph', 'Organizador 2 (cont.) · Algoritmos sobre grafos y casos de uso', rankdir='LR', extra=', ranksep=0.45, nodesep=0.2')
L.append('  grafo [label=' + caja('ALGORITMOS SOBRE GRAFOS', ['se eligen según el problema y el tipo de grafo'], fondo=AZUL, borde=AZUL, color_titulo="white", ttam=16).replace('<FONT POINT-SIZE="11">', '<FONT POINT-SIZE="11" COLOR="white">') + '];')
fam = [
    ('rec', 'Recorridos', 'visitar todos los vértices alcanzables', AZUL3, AZUL, [
        ('bfs', 'BFS · búsqueda en anchura', ['Explora por niveles con una <B>cola</B> (FIFO).', 'O(V + E) con lista de adyacencia.', 'Camino mínimo en grafos <B>no ponderados</B>.'],
         ['Grados de separación en redes sociales', 'Rastreadores web (crawlers)', 'Difusión (broadcast) en redes']),
        ('dfs', 'DFS · búsqueda en profundidad', ['Avanza hasta el fondo con una <B>pila</B> o recursión.', 'O(V + E).', 'Detecta ciclos, componentes y orden topológico.'],
         ['Resolver dependencias (npm, NuGet, Make)', 'Laberintos y backtracking', 'Componentes fuertemente conexas'])]),
    ('cm', 'Caminos mínimos', 'ruta de menor costo acumulado', VERDE2, VERDE, [
        ('dij', 'Dijkstra (1959)', ['<B>Una fuente</B>, pesos ≥ 0, estrategia voraz.', 'O(V²) con arreglo; O((V+E) log V) con heap.', 'Relajación: d[v] = min(d[v], d[u] + w(u,v)).'],
         ['GPS y navegación (Google Maps, Waze)', 'Enrutamiento IP: OSPF e IS-IS', 'Logística: optimización de rutas (Tarea 4.3)']),
        ('fw', 'Floyd–Warshall (1962)', ['<B>Todos los pares</B>, programación dinámica.', 'O(V³) tiempo, O(V²) espacio.', 'Admite pesos negativos sin ciclos negativos.'],
         ['Tablas de distancias entre ciudades', 'Cierre transitivo (alcanzabilidad)', 'Análisis de redes pequeñas o densas'])]),
    ('mst', 'Árbol de expansión mínima (MST)', 'conectar todo con costo total mínimo; no dirigido, conexo', NAR2, NAR, [
        ('kru', 'Kruskal (1956)', ['Ordena aristas y agrega la menor que', 'no forme ciclo (estructura <B>Union-Find</B>).', 'O(E log E). Bueno en grafos dispersos.'],
         ['Diseño de redes eléctricas y de fibra óptica', 'Clustering jerárquico', 'Aproximación del problema del viajante (TSP)']),
        ('prim', 'Prim (1957)', ['Crece un solo árbol desde un vértice,', 'tomando la arista mínima de la frontera (<B>heap</B>).', 'O(E log V). Bueno en grafos densos.'],
         ['Redes de distribución de agua y gas', 'Cableado de circuitos impresos', 'Generación de laberintos'])]),
]
for fid, ft, fd, fondo, borde, algos in fam:
    L.append(f'  {fid} [label=' + caja(ft, [fd], fondo=fondo, borde=borde, ttam=14) + '];')
    L.append(f'  grafo -> {fid} [label=" para"];')
    for aid, at, ad, apps in algos:
        L.append(f'  {aid} [label=' + caja(at, ad, fondo="white", borde=borde, tam=10, ttam=12, ancho=250) + '];')
        L.append(f'  {fid} -> {aid} [label=" p. ej."];')
        L.append(f'  {aid}_a [label=' + caja('Casos de uso', ['• ' + a for a in apps], fondo=fondo, borde=borde, tam=10, ttam=11, ancho=250) + '];')
        L.append(f'  {aid} -> {aid}_a [label=" se aplica en", style=dashed];')
L.append(f'  bfs -> dij [style=dotted, constraint=false, color="{VERDE}", fontcolor="{VERDE}", label=" generaliza a\\n pesos ≥ 0"];')
L.append('}')
escribir('org2_grafos_algoritmos.dot', L)
print('ok')
