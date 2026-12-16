# Tarea 6.1 — Cuadro Comparativo de Métodos de Búsqueda

**Investigación y cuadro comparativo analítico: búsqueda secuencial, binaria y por funciones hash** · Graphviz · matplotlib · pandoc · WeasyPrint · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 6:** Métodos de búsqueda · **Alumno:** Oscar Uriel Campos Soria

| Archivo | Contenido |
|---|---|
| [`Cuadro_Comparativo_Busqueda.md`](Cuadro_Comparativo_Busqueda.md) | Documento fuente |
| [`Cuadro_Comparativo_Busqueda.pdf`](Cuadro_Comparativo_Busqueda.pdf) | Versión compilada (11 páginas). El cuadro analítico está en hoja carta horizontal. Es 100 % vectorial: no contiene imágenes raster |
| `diagramas/*.dot`, `*.svg` | 2 diagramas Graphviz y 2 gráficas matplotlib |

## Contenido

1. **Conceptos base:** búsqueda exitosa y fallida, comparaciones y sondas, eficiencia en caché, cotas inferiores Ω(n) (sin orden) y Ω(log n) (por comparaciones).
2. **Cuadro comparativo analítico** de 10 variantes:
   - secuencial estándar, con centinela y con corte anticipado;
   - binaria iterativa, binaria recursiva y `lower_bound`/`upper_bound`;
   - hash con encadenamiento, sondeo lineal, sondeo cuadrático y doble dispersión.

   Para cada una: **prerrequisitos**, mejor Ω, promedio Θ (exitosa y fallida), peor O, **espacio**, **comportamiento ante colisiones**, **eficiencia en caché** y soporte de consultas de rango.
3. **Búsqueda secuencial:** pseudocódigo de las 3 variantes, costos exactos y el centinela (algoritmo Q de Knuth).
4. **Búsqueda binaria:**
   - versiones iterativa y recursiva;
   - **punto medio seguro** `bajo + (alto − bajo) / 2` y el error de desbordamiento del JDK;
   - `lower_bound`/`upper_bound` y consultas de rango;
   - **costo amortizado de ordenar**, con punto de equilibrio K* ≈ 2c·log₂ n.
5. **Hashing:**
   - funciones de dispersión (división con m primo, multiplicación de Knuth, plegamiento, mitad del cuadrado y polinómica), con ejemplos numéricos;
   - **factor de carga α** y *rehashing* amortizado;
   - **encadenamiento separado** y **direccionamiento abierto** (lineal con agrupamiento primario, cuadrático con agrupamiento secundario y doble dispersión);
   - lápidas;
   - tabla de sondas esperadas para α = 0.25 a 0.95.
6. **Análisis crítico de escenarios:** 12 casos de uso (conjuntos pequeños, una sola consulta, flujos, datos estáticos, rangos, memoria limitada, diccionarios, cachés, *hash join*, tablas modernas, claves adversarias).
7. Conclusiones y referencias (Knuth vol. 3, Cormen, Sedgewick, Bloch 2006, Weiss).

## Diagramas vectoriales

| Archivo | Tipo | Ilustra |
|---|---|---|
| [`binaria_vs_secuencial.svg`](diagramas/binaria_vs_secuencial.svg) | Graphviz | **Reducción del espacio de búsqueda**: buscar 58 en 16 elementos. La secuencial descarta 1 por paso (13 comparaciones); la binaria descarta la mitad (4 iteraciones) |
| [`colisiones_hash.svg`](diagramas/colisiones_hash.svg) | Graphviz | Las mismas 8 claves en m = 11 con **encadenamiento separado**, **sondeo lineal** (bloque de 8 celdas: agrupamiento primario) y **doble dispersión** |
| [`curva_sondas_alfa.svg`](diagramas/curva_sondas_alfa.svg) | matplotlib | **Sondas esperadas vs α ∈ [0, 0.95]** para las tres estrategias (exitosa y fallida) |
| [`calidad_dispersion.svg`](diagramas/calidad_dispersion.svg) | matplotlib | Reparto de 5 000 claves con patrón: división con m = 2¹⁰ (cadena de 313) frente a m primo y multiplicación (máximo 5–8) |

<p align="center"><img src="diagramas/binaria_vs_secuencial.svg" alt="Binaria vs secuencial" width="95%"></p>
<p align="center"><img src="diagramas/colisiones_hash.svg" alt="Colisiones" width="80%"></p>
<p align="center"><img src="diagramas/curva_sondas_alfa.svg" alt="Curva de sondas" width="95%"></p>

## Regenerar (desde la raíz del repositorio)

```bash
python3 scripts/diagramas/generar_busqueda.py Tarea6_1_CuadroComparativoBusqueda/diagramas Tarea6_2_EvaluacionEmpiricaBusqueda/diagramas
for f in Tarea6_1_CuadroComparativoBusqueda/diagramas/*.dot; do dot -Tsvg "$f" -o "${f%.dot}.svg"; done
python3 scripts/graficas/curvas_busqueda.py Tarea6_1_CuadroComparativoBusqueda/diagramas
scripts/md2pdf.sh Tarea6_1_CuadroComparativoBusqueda/Cuadro_Comparativo_Busqueda.md
```

Las fórmulas de este cuadro se verifican empíricamente en la [Tarea 6.2](../Tarea6_2_EvaluacionEmpiricaBusqueda/).
