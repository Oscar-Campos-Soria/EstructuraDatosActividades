#!/usr/bin/env python3
"""
Genera las gráficas vectoriales (SVG) del reporte de la Tarea 5.2 a partir de los resultados reales
del banco de pruebas (resultados_benchmark.json).

Uso:
    python3 scripts/graficas/graficas_benchmark.py \
        Tarea5_2_BancoPruebasOrdenamiento/resultados/resultados_benchmark.json \
        Tarea5_2_BancoPruebasOrdenamiento/diagramas

Requiere matplotlib (sudo dnf install python3-matplotlib). El texto se conserva como texto
(svg.fonttype = 'none'), así que el SVG es 100 % vectorial y WeasyPrint lo dibuja nítido.
Además imprime una tabla de exponentes empíricos (pendiente log-log entre el N menor y el mayor).
"""
import json
import math
import os
import sys

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402
from matplotlib.ticker import FuncFormatter  # noqa: E402

plt.rcParams.update({
    "svg.fonttype": "none",
    "font.family": "DejaVu Sans",
    "font.size": 10,
    "axes.titlesize": 11.5,
    "axes.titleweight": "bold",
    "axes.grid": True,
    "grid.alpha": 0.3,
    "axes.spines.top": False,
    "axes.spines.right": False,
    "legend.fontsize": 8.5,
    "legend.frameon": False,
})

COLORES = {
    "burbuja": "#c0392b", "quicksort": "#1f6fb2", "shellsort": "#1f7a4d", "radix": "#7d3c98",
    "intercalacion": "#b9770e", "mezcla-directa": "#d35400", "mezcla-natural": "#148f9e",
}
MARCAS = {"burbuja": "o", "quicksort": "s", "shellsort": "^", "radix": "D",
          "intercalacion": "v", "mezcla-directa": "P", "mezcla-natural": "X"}
CONDICIONES = ["Aleatorio", "Ordenado", "Inverso"]


def miles(x, _=None):
    return f"{int(x):,}".replace(",", " ")


def cargar(ruta):
    with open(ruta, encoding="utf-8") as f:
        datos = json.load(f)
    return datos["entorno"], datos["resultados"]


def series(resultados, condicion, metrica):
    salida = {}
    for r in resultados:
        if r["condicion"] == condicion:
            salida.setdefault(r["id"], {"nombre": r["algoritmo"], "puntos": []})["puntos"].append((r["n"], max(r[metrica], 1e-3)))
    for s in salida.values():
        s["puntos"].sort()
    return salida


def figura_tiempos(resultados, metrica, titulo, archivo, entorno):
    fig, ejes = plt.subplots(1, 3, figsize=(13, 4.4), sharey=True)
    for eje, cond in zip(ejes, CONDICIONES):
        for aid, s in series(resultados, cond, metrica).items():
            xs, ys = zip(*s["puntos"])
            eje.plot(xs, ys, marker=MARCAS[aid], color=COLORES[aid], label=s["nombre"], linewidth=1.8, markersize=5)
        eje.set_xscale("log")
        eje.set_yscale("log")
        eje.set_title(f"Datos: {cond.lower()}")
        eje.set_xlabel("N (elementos, escala log)")
        eje.xaxis.set_major_formatter(FuncFormatter(miles))
        eje.xaxis.set_minor_formatter(FuncFormatter(lambda *_: ""))
    ejes[0].set_ylabel(f"{titulo} [ms, escala log]")
    ejes[0].legend(loc="upper left")
    fig.suptitle(f"{titulo} por algoritmo y condición inicial · {entorno['procesador']} · {entorno['runtime']}", fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(archivo, format="svg")
    plt.close(fig)


def figura_comparaciones(resultados, archivo):
    fig, eje = plt.subplots(figsize=(8.5, 5))
    ns = sorted({r["n"] for r in resultados})
    for aid, s in series(resultados, "Aleatorio", "comparaciones").items():
        if aid == "radix":
            continue
        xs, ys = zip(*s["puntos"])
        eje.plot(xs, ys, marker=MARCAS[aid], color=COLORES[aid], label=s["nombre"], linewidth=1.8)
    base = ns[0]
    ref = {r["id"]: r for r in resultados if r["n"] == base and r["condicion"] == "Aleatorio"}
    if "burbuja" in ref:
        c = ref["burbuja"]["comparaciones"] / base ** 2
        eje.plot(ns, [c * n * n for n in ns], "--", color="#c0392b", alpha=.45, label="referencia ∝ n²")
    if "quicksort" in ref:
        c = ref["quicksort"]["comparaciones"] / (base * math.log2(base))
        eje.plot(ns, [c * n * math.log2(n) for n in ns], "--", color="#1f6fb2", alpha=.45, label="referencia ∝ n·log₂ n")
    eje.set_xscale("log")
    eje.set_yscale("log")
    eje.xaxis.set_major_formatter(FuncFormatter(miles))
    eje.xaxis.set_minor_formatter(FuncFormatter(lambda *_: ""))
    eje.set_xlabel("N (escala log)")
    eje.set_ylabel("Comparaciones (escala log)")
    eje.set_title("Comparaciones con datos aleatorios frente a curvas teóricas\n(Radix Sort no aparece: realiza 0 comparaciones)")
    eje.legend(loc="upper left", ncol=2)
    fig.tight_layout()
    fig.savefig(archivo, format="svg")
    plt.close(fig)


def figura_barras_nmax(resultados, archivo):
    nmax = max(r["n"] for r in resultados)
    ids = list(dict.fromkeys(r["id"] for r in resultados))
    nombres = {r["id"]: r["algoritmo"] for r in resultados}
    fig, eje = plt.subplots(figsize=(11, 4.8))
    ancho = 0.26
    tonos = {"Aleatorio": 1.0, "Ordenado": 0.6, "Inverso": 0.35}
    for k, cond in enumerate(CONDICIONES):
        valores = []
        for aid in ids:
            r = next((x for x in resultados if x["id"] == aid and x["n"] == nmax and x["condicion"] == cond), None)
            valores.append(max(r["tiempoRelojMs"], 1e-3) if r else 0)
        pos = [i + (k - 1) * ancho for i in range(len(ids))]
        barras = eje.bar(pos, valores, ancho, label=cond, color=[COLORES[a] for a in ids], alpha=tonos[cond], edgecolor="#333", linewidth=.4)
        for b, v in zip(barras, valores):
            texto = f"{v / 1000:.1f} s" if v >= 1000 else (f"{v:.0f}" if v >= 10 else f"{v:.2f}")
            eje.text(b.get_x() + b.get_width() / 2, v * 1.15, texto, ha="center", va="bottom", fontsize=7, rotation=90)
    eje.set_yscale("log")
    eje.set_xticks(range(len(ids)))
    eje.set_xticklabels([nombres[a] for a in ids], rotation=0, fontsize=8.5)
    eje.set_ylabel("Tiempo de reloj [ms, escala log]")
    eje.set_ylim(top=eje.get_ylim()[1] * 8)
    eje.set_title(f"Tiempo de reloj con N = {miles(nmax)} · barra intensa = aleatorio, media = ordenado, tenue = inverso")
    from matplotlib.patches import Patch
    eje.legend(handles=[Patch(facecolor="#555", alpha=tonos[c], edgecolor="#333", label=c) for c in CONDICIONES],
               loc="upper right", ncol=3, title="Condición (intensidad)")
    fig.tight_layout()
    fig.savefig(archivo, format="svg")
    plt.close(fig)


def figura_reloj_vs_cpu(resultados, archivo):
    nmax = max(r["n"] for r in resultados)
    filas = [r for r in resultados if r["n"] == nmax and r["tipo"] == "Externo"]
    etiquetas = [f"{r['algoritmo']}\n{r['condicion']}" for r in filas]
    fig, eje = plt.subplots(figsize=(11, 4.2))
    pos = range(len(filas))
    eje.bar([p - .2 for p in pos], [r["tiempoRelojMs"] for r in filas], .4, label="Reloj (Stopwatch)", color="#1f6fb2")
    eje.bar([p + .2 for p in pos], [r["tiempoCpuMs"] for r in filas], .4, label="CPU (TotalProcessorTime)", color="#b9770e")
    eje.set_xticks(list(pos))
    eje.set_xticklabels(etiquetas, fontsize=8)
    eje.set_ylabel("ms")
    eje.set_title(f"Algoritmos externos, N = {miles(nmax)}: reloj frente a CPU (la diferencia es espera de E/S y del sistema)")
    eje.legend()
    fig.tight_layout()
    fig.savefig(archivo, format="svg")
    plt.close(fig)


def exponentes(resultados):
    ns = sorted({r["n"] for r in resultados})
    n0, n1 = ns[0], ns[-1]
    print(f"\nExponente empírico b en T ∝ N^b (pendiente log-log entre N = {n0:,} y N = {n1:,}, tiempo de reloj):")
    print(f"{'Algoritmo':22} " + " ".join(f"{c:>10}" for c in CONDICIONES))
    for aid in dict.fromkeys(r["id"] for r in resultados):
        fila = []
        for cond in CONDICIONES:
            a = next((r for r in resultados if r["id"] == aid and r["n"] == n0 and r["condicion"] == cond), None)
            b = next((r for r in resultados if r["id"] == aid and r["n"] == n1 and r["condicion"] == cond), None)
            fila.append(f"{math.log(b['tiempoRelojMs'] / a['tiempoRelojMs']) / math.log(n1 / n0):10.2f}" if a and b and a["tiempoRelojMs"] > 0 else f"{'—':>10}")
        nombre = next(r["algoritmo"] for r in resultados if r["id"] == aid)
        print(f"{nombre:22} " + " ".join(fila))


def main():
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    entorno, resultados = cargar(sys.argv[1])
    os.makedirs(sys.argv[2], exist_ok=True)
    d = sys.argv[2]
    figura_tiempos(resultados, "tiempoRelojMs", "Tiempo de reloj", os.path.join(d, "grafica_tiempo_reloj.svg"), entorno)
    figura_tiempos(resultados, "tiempoCpuMs", "Tiempo de CPU", os.path.join(d, "grafica_tiempo_cpu.svg"), entorno)
    figura_comparaciones(resultados, os.path.join(d, "grafica_comparaciones.svg"))
    figura_barras_nmax(resultados, os.path.join(d, "grafica_barras_nmax.svg"))
    figura_reloj_vs_cpu(resultados, os.path.join(d, "grafica_externos_reloj_cpu.svg"))
    print("SVG generados en", d)
    exponentes(resultados)


if __name__ == "__main__":
    main()
