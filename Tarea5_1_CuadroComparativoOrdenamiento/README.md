# Tarea 5.1 — Cuadro Comparativo de Métodos de Ordenamiento

**Investigación y cuadro comparativo de métodos internos y externos, con diagramas vectoriales** · Graphviz · pandoc · WeasyPrint · Linux (Fedora)

**Materia:** Estructura de Datos · **Unidad 5:** Métodos de ordenamiento · **Alumno:** Oscar Uriel Campos Soria

| Archivo | Contenido |
|---|---|
| [`Cuadro_Comparativo_Ordenamiento.md`](Cuadro_Comparativo_Ordenamiento.md) | Documento fuente |
| [`Cuadro_Comparativo_Ordenamiento.pdf`](Cuadro_Comparativo_Ordenamiento.pdf) | Versión compilada (14 páginas). El cuadro general ocupa una hoja carta horizontal. Es 100 % vectorial: `pdfimages -list` no reporta imágenes raster |
| `diagramas/*.dot` / `*.svg` | 7 diagramas conceptuales generados con Graphviz |

## Contenido del documento

1. **Conceptos base:** interno frente a externo, Ω/Θ/O, memoria auxiliar, estabilidad, adaptatividad, tipo de acceso y la cota inferior Ω(n log n) de los métodos comparativos.
2. **Cuadro comparativo general** de los 7 métodos. Para cada uno: tipo, paradigma, **mejor Ω, promedio Θ y peor O**, memoria auxiliar, **estabilidad (sí/no y por qué)** y **acceso secuencial o aleatorio**. Se complementa con una tabla de comportamiento práctico (comparaciones, movimientos, adaptatividad, si trabaja *in situ*, ventajas y debilidades).
3. **Métodos internos:**
   - **Burbuja**, con bandera de corte y frontera.
   - **Quicksort**: Lomuto, Hoare y 3 vías; pivote fijo, mediana de tres, aleatorio e introsort; recursión sobre la parte menor.
   - **ShellSort**: secuencias de Shell, Hibbard, **Knuth**, Pratt y **Ciura**.
   - **Radix Sort**: **LSD y MSD**, cubetas y manejo de negativos.
4. **Métodos externos:**
   - **Intercalación** de 2 y de *k* vías (montículo, mezcla polifásica, selección por reemplazo).
   - **Mezcla Directa**: particiones de 1, 2, 4, …, 2ᵏ sobre F₁ y F₂.
   - **Mezcla Natural**: rachas, ⌈log₂ r⌉ pasadas y "soldadura" de rachas.
5. **Discusión crítica:** tabla de 11 escenarios reales (N pequeño, datos casi ordenados, RAM limitada, estabilidad, claves enteras, archivos masivos…) con el método recomendado y su justificación, más observaciones sobre los algoritmos híbridos de los sistemas reales (introsort, Timsort, `GNU sort`).
6. Conclusiones y referencias (Knuth vol. 3, Wirth, Cormen, Sedgewick, artículos originales de Hoare, Shell, Ciura y Musser).

## Diagramas

Los estados intermedios de cada diagrama se **calculan ejecutando el algoritmo** en el generador, así que son exactos.

| Diagrama | Ilustra |
|---|---|
| [`burbuja_pasadas.svg`](diagramas/burbuja_pasadas.svg) | Pasadas de Burbuja con posiciones definitivas y detención por bandera |
| [`quicksort_particion.svg`](diagramas/quicksort_particion.svg) | Árbol de llamadas con pivote mediana de tres y partición de Hoare |
| [`shellsort_brechas.svg`](diagramas/shellsort_brechas.svg) | h-ordenamiento con h = 4 y 1, más la tabla de secuencias de brechas |
| [`radix_cubetas.svg`](diagramas/radix_cubetas.svg) | Distribución y recolección en 10 cubetas por unidades, decenas y centenas |
| [`intercalacion.svg`](diagramas/intercalacion.svg) | F1 + F2 → F3, con el origen de cada elemento |
| [`mezcla_directa.svg`](diagramas/mezcla_directa.svg) | F → F1, F2 → F con bloques 1, 2, 4 y 8 (4 pasadas) |
| [`mezcla_natural.svg`](diagramas/mezcla_natural.svg) | Mismos datos: 6 rachas naturales → 3 pasadas |

<p align="center"><img src="diagramas/quicksort_particion.svg" alt="Quicksort" width="85%"></p>
<p align="center"><img src="diagramas/mezcla_natural.svg" alt="Mezcla natural" width="60%"></p>

## Regenerar (desde la raíz del repositorio)

```bash
python3 scripts/diagramas/generar_ordenamiento.py Tarea5_1_CuadroComparativoOrdenamiento/diagramas Tarea5_2_BancoPruebasOrdenamiento/diagramas
for f in Tarea5_1_CuadroComparativoOrdenamiento/diagramas/*.dot; do dot -Tsvg "$f" -o "${f%.dot}.svg"; done
scripts/md2pdf.sh Tarea5_1_CuadroComparativoOrdenamiento/Cuadro_Comparativo_Ordenamiento.md
```

La implementación y las mediciones empíricas de estos 7 métodos están en la [Tarea 5.2](../Tarea5_2_BancoPruebasOrdenamiento/).
