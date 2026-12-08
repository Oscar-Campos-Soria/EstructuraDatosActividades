# Tarea 4.1 — Organizadores Gráficos de Árboles y Grafos

**Cuadro sinóptico de árboles + mapa conceptual de grafos en SVG vectorial** · Graphviz · pandoc · WeasyPrint · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 4:** Estructuras no lineales · **Alumno:** Oscar Uriel Campos Soria

Entregables:

| Archivo | Contenido |
|---|---|
| [`Organizadores_Arboles_y_Grafos.md`](Organizadores_Arboles_y_Grafos.md) | Documento explicativo: portada, introducción, explicación de ambos organizadores, relación árbol–grafo, conclusiones y referencias |
| [`Organizadores_Arboles_y_Grafos.pdf`](Organizadores_Arboles_y_Grafos.pdf) | Versión compilada (16 páginas). Las páginas 1–11 son tamaño carta y el anexo (págs. 12–16) usa **doble carta (11 × 17 in)** para cada organizador a página completa. **100 % vectorial**: `pdfimages -list` no reporta ninguna imagen raster |
| `diagramas/*.dot` | Código fuente de cada organizador (lenguaje DOT de Graphviz) |
| `diagramas/*.svg` | Diagramas renderizados (SVG nítido a cualquier escala; GitHub los muestra directamente) |

---

## Organizador 1 · Cuadro sinóptico de árboles

| Lámina | Contenido |
|---|---|
| [`org1_arboles_clasificacion.svg`](diagramas/org1_arboles_clasificacion.svg) | **Clasificación:** general (n-ario); binario (lleno, completo, perfecto, degenerado); ABB; balanceados (AVL, Rojo-Negro); multicamino (B, B+, B\*); heaps. Incluye las **aplicaciones reales** de cada tipo: sistemas de archivos, DOM, AST, Huffman, tablas de símbolos, `SortedDictionary`, CFS de Linux, índices de MySQL/PostgreSQL, colas de prioridad, Heapsort, Dijkstra y Prim |
| [`org1_arboles_terminologia.svg`](diagramas/org1_arboles_terminologia.svg) | **Terminología** sobre un árbol de ejemplo con niveles marcados: raíz, padre, hijo, hermano, hoja (externo), nodo interno, grado, nivel, profundidad, altura y subárbol. Al lado, un árbol binario con su **factor de equilibrio** (AVL) y un glosario con definición y ejemplo de cada término |

<p align="center"><img src="diagramas/org1_arboles_clasificacion.svg" alt="Cuadro sinóptico de árboles" width="80%"></p>
<p align="center"><img src="diagramas/org1_arboles_terminologia.svg" alt="Terminología de árboles" width="100%"></p>

## Organizador 2 · Mapa conceptual de grafos

| Lámina | Contenido |
|---|---|
| [`org2_grafos_tipos.svg`](diagramas/org2_grafos_tipos.svg) | **Tipos**, con frases de enlace: dirigido vs. no dirigido; ponderado vs. no ponderado; cíclico vs. acíclico (DAG); conexo vs. disconexo; denso vs. disperso. Cada tipo trae un ejemplo real |
| [`org2_grafos_representacion.svg`](diagramas/org2_grafos_representacion.svg) | El **mismo grafo** en **matriz de adyacencia**, **lista de adyacencia** y **matriz de incidencia**, más una tabla comparativa: espacio O(V²), O(V + E) y O(V·E); costo de consultar una arista y de recorrer vecinos; ejemplo de escala con una red vial |
| [`org2_grafos_algoritmos.svg`](diagramas/org2_grafos_algoritmos.svg) | **Algoritmos y casos de uso:** BFS, DFS, Dijkstra, Floyd–Warshall, Kruskal y Prim, con su estructura auxiliar, complejidad y aplicaciones (GPS, OSPF, redes sociales, dependencias NuGet/npm, redes eléctricas…) |

<p align="center"><img src="diagramas/org2_grafos_tipos.svg" alt="Tipos de grafos" width="90%"></p>
<p align="center"><img src="diagramas/org2_grafos_representacion.svg" alt="Representaciones de grafos" width="90%"></p>
<p align="center"><img src="diagramas/org2_grafos_algoritmos.svg" alt="Algoritmos sobre grafos" width="100%"></p>

---

## Cómo regenerar los diagramas y el PDF (Fedora)

Desde la raíz del repositorio (ver [`scripts/README.md`](../scripts/README.md)):

```bash
sudo dnf install graphviz pandoc weasyprint      # herramientas (una sola vez)

python3 scripts/diagramas/generar_organizadores.py Tarea4_1_OrganizadoresGraficos/diagramas   # .dot
for f in Tarea4_1_OrganizadoresGraficos/diagramas/*.dot; do dot -Tsvg "$f" -o "${f%.dot}.svg"; done
scripts/md2pdf.sh Tarea4_1_OrganizadoresGraficos/Organizadores_Arboles_y_Grafos.md            # PDF
```

`md2pdf.sh` ejecuta pandoc con `--embed-resources`, que incrusta los SVG en el HTML, y WeasyPrint los dibuja como **trazos vectoriales** en el PDF, no como imágenes.

La hoja de estilos [`scripts/pdf.css`](../scripts/pdf.css) es la misma de todos los reportes. Define además las páginas `hoja-h` y `hoja-v` (doble carta) que usa el anexo de organizadores a página completa.

## Verificación

```text
$ pdfinfo Organizadores_Arboles_y_Grafos.pdf | grep Pages
Pages:           16
$ pdfinfo -f 12 -l 16 Organizadores_Arboles_y_Grafos.pdf | grep size
Page   12 size:  792 x 1224 pts          ← doble carta vertical (cuadro sinóptico)
Page   13 size:  1224 x 792 pts          ← doble carta horizontal
Page   14 size:  1224 x 792 pts
Page   15 size:  1224 x 792 pts
Page   16 size:  1224 x 792 pts
$ pdfimages -list Organizadores_Arboles_y_Grafos.pdf
page   num  type   width height color comp bpc  enc interp  object ID x-ppi y-ppi size ratio
--------------------------------------------------------------------------------------------
                                          ← sin imágenes raster: todo es vectorial
```
