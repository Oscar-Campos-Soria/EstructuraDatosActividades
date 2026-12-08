#!/usr/bin/env bash
# ─────────────────────────────────────────────────────────────────────────────
# md2pdf.sh — Convierte un reporte Markdown (GFM) en PDF con la hoja de estilos
# común del repositorio: Markdown → (pandoc) HTML5 autocontenido → (WeasyPrint) PDF.
#
# Uso:
#   scripts/md2pdf.sh RUTA/entrada.md [RUTA/salida.pdf] ["Título del documento"]
#
# - Si se omite la salida, se usa el mismo nombre con extensión .pdf.
# - Las imágenes relativas (p. ej. diagramas/*.svg) se resuelven desde la carpeta
#   del .md y se incrustan; WeasyPrint dibuja los SVG como vectores.
# - Ejecutable WeasyPrint: variable WEASYPRINT, o `weasyprint` en el PATH, o
#   `python3 -m weasyprint`.
#
# Requisitos (Fedora):  sudo dnf install pandoc weasyprint
#   alternativa sin root:  python3 -m venv ~/.venvs/pdf && ~/.venvs/pdf/bin/pip install weasyprint
#                          export WEASYPRINT=~/.venvs/pdf/bin/weasyprint
# ─────────────────────────────────────────────────────────────────────────────
set -euo pipefail

if [[ $# -lt 1 ]]; then
  sed -n '2,20p' "$0"
  exit 1
fi

SCRIPTS="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
CSS="$SCRIPTS/pdf.css"
ENTRADA="$(realpath "$1")"
SALIDA="$(realpath -m "${2:-${1%.md}.pdf}")"
TITULO="${3:-$(basename "${ENTRADA%.md}" | tr '_' ' ')}"

command -v pandoc >/dev/null || { echo "Error: falta pandoc (sudo dnf install pandoc)" >&2; exit 1; }

if [[ -n "${WEASYPRINT:-}" ]]; then
  WP=("$WEASYPRINT")
elif command -v weasyprint >/dev/null; then
  WP=(weasyprint)
elif python3 -c "import weasyprint" 2>/dev/null; then
  WP=(python3 -m weasyprint)
else
  echo "Error: no se encontró WeasyPrint (sudo dnf install weasyprint, o define WEASYPRINT=/ruta/al/ejecutable)" >&2
  exit 1
fi

HTML="$(mktemp --suffix=.html)"
trap 'rm -f "$HTML"' EXIT

# pandoc se ejecuta desde la carpeta del .md para que las rutas relativas funcionen.
(
  cd "$(dirname "$ENTRADA")"
  pandoc "$(basename "$ENTRADA")" -f gfm -t html5 --standalone --embed-resources \
    --metadata pagetitle="$TITULO" --metadata lang=es-MX --css "$CSS" -o "$HTML"
)

# WeasyPrint avisa de propiedades CSS que ignora (overflow-x, user-select…); se filtran.
"${WP[@]}" "$HTML" "$SALIDA" 2>&1 | grep -v "Ignored" || true
[[ -s "$SALIDA" ]] || { echo "Error: no se generó $SALIDA" >&2; exit 1; }
echo "PDF generado: $SALIDA"
