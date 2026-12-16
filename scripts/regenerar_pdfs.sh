#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────────────
# regenerar_pdfs.sh — Regenera todos los PDF de reportes del repositorio y el
# paquete de entrega de la Tarea 4.3.
#
# Uso (desde cualquier carpeta):
#   scripts/regenerar_pdfs.sh            # todos los PDF + ZIP de la Tarea 4.3
#   scripts/regenerar_pdfs.sh --diagramas  # además regenera los SVG desde los .dot
#
# Tras editar una portada basta con volver a ejecutar este script.
# ─────────────────────────────────────────────────────────────────────────────
set -euo pipefail
RAIZ="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$RAIZ"
MD2PDF="$RAIZ/scripts/md2pdf.sh"

if [[ "${1:-}" == "--diagramas" ]]; then
  command -v dot >/dev/null || { echo "Error: falta Graphviz (sudo dnf install graphviz)" >&2; exit 1; }
  for f in Tarea4_*/diagramas/*.dot Tarea5_*/diagramas/*.dot Tarea6_*/diagramas/*.dot; do
    case "$f" in
      */red_logistica.dot|*/arbol_caminos_minimos_*.dot|*/ruta_*.dot) neato -Tsvg "$f" -o "${f%.dot}.svg" ;;
      *) dot -Tsvg "$f" -o "${f%.dot}.svg" ;;
    esac
  done
  echo "SVG regenerados desde los .dot"
fi

# entrada.md | título
REPORTES=(
  "Tarea3_2_EstructurasDinamicas/Documento_Comparativo_Estatico_vs_Dinamico.md|Documento comparativo Estático vs Dinámico"
  "Tarea3_3_CasoRealEstructurasLineales/Reporte_Practica_3_3.md|Reporte Práctica 3.3"
  "Tarea4_1_OrganizadoresGraficos/Organizadores_Arboles_y_Grafos.md|Organizadores gráficos de Árboles y Grafos"
  "Tarea4_2_ArbolBinarioBusqueda/Reporte_Pruebas_ABB.md|Reporte de pruebas ABB"
  "Tarea4_3_ModeladoRecorridoGrafos/Reporte_Practica_4_3.md|Reporte Práctica 4.3"
  "Tarea5_1_CuadroComparativoOrdenamiento/Cuadro_Comparativo_Ordenamiento.md|Cuadro comparativo de métodos de ordenamiento"
  "Tarea5_2_BancoPruebasOrdenamiento/Reporte_Practica_5_2.md|Reporte Práctica 5.2"
  "Tarea6_1_CuadroComparativoBusqueda/Cuadro_Comparativo_Busqueda.md|Cuadro comparativo de métodos de búsqueda"
  "Tarea6_2_EvaluacionEmpiricaBusqueda/Reporte_Practica_6_2.md|Reporte Práctica 6.2"
)
for r in "${REPORTES[@]}"; do
  md="${r%%|*}"
  titulo="${r#*|}"
  "$MD2PDF" "$md" "${md%.md}.pdf" "$titulo"
done

# ── Paquete de entrega de la Tarea 4.3: código fuente limpio + README + PDF ──
P=Tarea4_3_ModeladoRecorridoGrafos
ZIP="$P/Tarea4_3_Solucion_Oscar_Campos.zip"
mapfile -t ARCHIVOS < <(
  {
    find "$P" -name '*.cs' -not -path '*/bin/*' -not -path '*/obj/*'
    echo "$P/$P.csproj"
    echo "$P/README.md"
    echo "$P/Reporte_Practica_4_3.pdf"
  } | sort
)
rm -f "$ZIP"
zip -q -X "$ZIP" "${ARCHIVOS[@]}"
echo "ZIP generado: $ZIP (${#ARCHIVOS[@]} archivos)"
unzip -l "$ZIP"
