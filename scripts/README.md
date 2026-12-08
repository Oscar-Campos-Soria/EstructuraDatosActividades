# scripts/ — Herramientas para generar los PDF y diagramas

Herramientas compartidas por los reportes de las Unidades 3 y 4. Sirven para regenerar cualquier PDF después de editar un `.md`, por ejemplo los datos de una portada.

| Archivo | Función |
|---|---|
| `pdf.css` | Hoja de estilos común de los PDF: tamaño carta, portada, tablas, bloques de código, figuras SVG y páginas doble carta (`hoja-h`, `hoja-v`) para los organizadores |
| `md2pdf.sh` | Convierte **un** `.md` en PDF: pandoc (GFM → HTML5 autocontenido) y luego WeasyPrint |
| `regenerar_pdfs.sh` | Regenera **todos** los PDF de reportes y el ZIP de entrega de la Tarea 4.3. Con `--diagramas` también vuelve a renderizar los SVG desde los `.dot` |
| `diagramas/generar_organizadores.py` | Genera los `.dot` de los organizadores de la Tarea 4.1 |
| `diagramas/generar_uml_y_arboles.py` | Genera los `.dot` de la Tarea 4.2 (diagrama de clases, árbol de ejemplo, casos de eliminación) y `clases_grafo.dot` de la Tarea 4.3 |
| `diagramas/generar_ordenamiento.py` | Genera los `.dot` de la Tarea 5.1 (burbuja, partición de Quicksort, brechas de Shell, cubetas de Radix, intercalación, mezcla directa y natural) y `clases_banco.dot` de la Tarea 5.2 |
| `graficas/graficas_benchmark.py` | Lee `resultados_benchmark.json` (Tarea 5.2) y genera 5 gráficas **SVG vectoriales** con matplotlib, además de los exponentes empíricos |
| `graficas/tablas_markdown.py` | Convierte `resultados_benchmark.json` en las tablas Markdown del reporte 5.2 |

Los diagramas del grafo de la Tarea 4.3 (red, árbol de caminos mínimos, ruta) los exporta el propio programa con `dotnet run -- --dot [ORIGEN [DESTINO]]`.

## Requisitos (Fedora)

```bash
sudo dnf install pandoc weasyprint graphviz zip python3-matplotlib
```

Si no se quiere instalar WeasyPrint en el sistema, se puede usar un entorno virtual:

```bash
python3 -m venv ~/.venvs/pdf && ~/.venvs/pdf/bin/pip install weasyprint
export WEASYPRINT=~/.venvs/pdf/bin/weasyprint
```

## Uso

```bash
# Un solo reporte (desde cualquier carpeta)
scripts/md2pdf.sh Tarea4_2_ArbolBinarioBusqueda/Reporte_Pruebas_ABB.md

# Todos los reportes + Tarea4_3_Solucion_Oscar_Campos.zip
scripts/regenerar_pdfs.sh

# Además, regenerar los diagramas
python3 scripts/diagramas/generar_organizadores.py Tarea4_1_OrganizadoresGraficos/diagramas
python3 scripts/diagramas/generar_uml_y_arboles.py Tarea4_2_ArbolBinarioBusqueda/diagramas \
  && mv Tarea4_2_ArbolBinarioBusqueda/diagramas/clases_grafo.dot Tarea4_3_ModeladoRecorridoGrafos/diagramas/
scripts/regenerar_pdfs.sh --diagramas

# Unidad 5: diagramas conceptuales, banco de pruebas y gráficas a partir de los datos reales
python3 scripts/diagramas/generar_ordenamiento.py Tarea5_1_CuadroComparativoOrdenamiento/diagramas Tarea5_2_BancoPruebasOrdenamiento/diagramas
(cd Tarea5_2_BancoPruebasOrdenamiento && dotnet run -c Release -- --benchmark)
python3 scripts/graficas/graficas_benchmark.py Tarea5_2_BancoPruebasOrdenamiento/resultados/resultados_benchmark.json Tarea5_2_BancoPruebasOrdenamiento/diagramas
```

## Portadas

Los datos de la portada están en el bloque `<div class="portada">` al inicio de cada reporte:

- `Tarea3_3_CasoRealEstructurasLineales/Reporte_Practica_3_3.md`
- `Tarea4_1_OrganizadoresGraficos/Organizadores_Arboles_y_Grafos.md`
- `Tarea4_2_ArbolBinarioBusqueda/Reporte_Pruebas_ABB.md`
- `Tarea4_3_ModeladoRecorridoGrafos/Reporte_Practica_4_3.md`
- `Tarea5_1_CuadroComparativoOrdenamiento/Cuadro_Comparativo_Ordenamiento.md`
- `Tarea5_2_BancoPruebasOrdenamiento/Reporte_Practica_5_2.md`

Después de editarlos, ejecuta `scripts/regenerar_pdfs.sh`.
