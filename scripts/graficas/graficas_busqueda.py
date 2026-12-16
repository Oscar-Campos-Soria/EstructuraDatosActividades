#!/usr/bin/env python3
"""
Gráficas EMPÍRICAS de la Tarea 6.2 (SVG vectorial con matplotlib) a partir de resultados_busqueda.json:

  grafica_comparaciones_n.svg      comparaciones promedio vs N (log-log), exitosas y fallidas, con referencias teóricas
  grafica_exitosas_fallidas.svg    exitosas vs fallidas por algoritmo (N máximo): comparaciones y tiempo
  grafica_factor_carga.svg         α vs sondas/comparaciones medidas (puntos) y teóricas (líneas)
  grafica_tiempos_n.svg            tiempo por búsqueda (ns) vs N

Uso:
    python3 scripts/graficas/graficas_busqueda.py \
        Tarea6_2_EvaluacionEmpiricaBusqueda/resultados/resultados_busqueda.json Tarea6_2_EvaluacionEmpiricaBusqueda/diagramas
"""
import json
import math
import os
import sys

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402
from matplotlib.ticker import FuncFormatter  # noqa: E402

plt.rcParams.update({"svg.fonttype": "none", "font.family": "DejaVu Sans", "font.size": 10, "axes.titleweight": "bold",
                     "axes.grid": True, "grid.alpha": 0.3, "axes.spines.top": False, "axes.spines.right": False,
                     "legend.frameon": False, "legend.fontsize": 8.5})

COL = {"secuencial": "#c0392b", "secuencial-centinela": "#e67e22", "binaria": "#1f6fb2",
       "hash-encadenamiento": "#1f7a4d", "hash-doble": "#7d3c98", "hash-lineal": "#148f9e"}
MAR = {"secuencial": "o", "secuencial-centinela": "v", "binaria": "s", "hash-encadenamiento": "D", "hash-doble": "^", "hash-lineal": "P"}
miles = FuncFormatter(lambda x, _=None: f"{int(x):,}".replace(",", " "))


def cargar(ruta):
    with open(ruta, encoding="utf-8") as f:
        d = json.load(f)
    return d["entorno"], d["resultados"]


def filas(rs, exp, esc):
    return [r for r in rs if r["experimento"] == exp and r["escenario"] == esc]


def comparaciones_n(rs, entorno, destino):
    fig, ejes = plt.subplots(1, 2, figsize=(13, 4.8), sharey=True)
    for eje, esc in zip(ejes, ["Exitosa", "Fallida"]):
        datos = filas(rs, "Tamano", esc)
        ns = sorted({r["n"] for r in datos})
        ids = list(dict.fromkeys(r["id"] for r in datos))
        for aid in ids:
            pts = sorted((r["n"], max(r["comparacionesProm"], 0.05)) for r in datos if r["id"] == aid)
            nombre = next(r["algoritmo"] for r in datos if r["id"] == aid)
            eje.plot(*zip(*pts), marker=MAR[aid], color=COL[aid], linewidth=1.8, label=nombre)
        ref_n = [n / 2 if esc == "Exitosa" else n for n in ns]
        ref_l = [math.log2(n + 1) - (1 if esc == "Exitosa" else 0) for n in ns]
        eje.plot(ns, ref_n, "--", color="#c0392b", alpha=.4, label="teoría " + ("n/2" if esc == "Exitosa" else "n"))
        eje.plot(ns, ref_l, "--", color="#1f6fb2", alpha=.4, label="teoría log₂(n+1)" + (" − 1" if esc == "Exitosa" else ""))
        eje.set_xscale("log")
        eje.set_yscale("log")
        eje.xaxis.set_major_formatter(miles)
        eje.xaxis.set_minor_formatter(FuncFormatter(lambda *_: ""))
        eje.set_title(f"Búsquedas {esc.lower()}s (K = {datos[0]['k']:,} por punto)".replace(",", " "))
        eje.set_xlabel("N (escala log)")
    ejes[0].set_ylabel("comparaciones promedio (escala log)")
    ejes[0].legend(loc="upper left", ncol=1)
    fig.suptitle(f"Comparaciones vs N: O(n) secuencial · O(log n) binaria · O(1) hash — {entorno['procesador']}", fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "grafica_comparaciones_n.svg"), format="svg")
    plt.close(fig)


def exitosas_fallidas(rs, destino):
    nmax = max(r["n"] for r in rs if r["experimento"] == "Tamano")
    ex = {r["id"]: r for r in filas(rs, "Tamano", "Exitosa") if r["n"] == nmax}
    fa = {r["id"]: r for r in filas(rs, "Tamano", "Fallida") if r["n"] == nmax}
    ids = [i for i in ex if i in fa]
    nombres = [ex[i]["algoritmo"].replace("Hash · ", "Hash\n").replace(" con ", "\ncon ").replace(" iterativa", "\niterativa") for i in ids]
    fig, (e1, e2) = plt.subplots(1, 2, figsize=(13, 4.6))
    x = range(len(ids))
    for eje, clave, titulo, unidad in [(e1, "comparacionesProm", "Comparaciones promedio", ""), (e2, "nsReloj", "Tiempo por búsqueda", " ns")]:
        b1 = eje.bar([i - .2 for i in x], [max(ex[i][clave], .05) for i in ids], .4, color=[COL[i] for i in ids], label="Exitosa")
        b2 = eje.bar([i + .2 for i in x], [max(fa[i][clave], .05) for i in ids], .4, color=[COL[i] for i in ids], alpha=.45, hatch="//", label="Fallida")
        for b in list(b1) + list(b2):
            v = b.get_height()
            eje.text(b.get_x() + b.get_width() / 2, v * 1.12, (f"{v:,.0f}" if v >= 100 else f"{v:.2f}").replace(",", " "), ha="center", fontsize=7.5, rotation=90)
        eje.set_yscale("log")
        eje.set_ylim(top=eje.get_ylim()[1] * 12)
        eje.set_xticks(list(x))
        eje.set_xticklabels(nombres, fontsize=8)
        eje.set_title(f"{titulo} · N = {nmax:,}".replace(",", " ") + (" (escala log)"))
        eje.set_ylabel(titulo.lower() + unidad + " (log)")
        eje.legend(loc="upper right")
    fig.suptitle("Búsquedas exitosas vs fallidas: la secuencial duplica su costo al fallar; binaria y hash casi no cambian", fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "grafica_exitosas_fallidas.svg"), format="svg")
    plt.close(fig)


def factor_carga(rs, destino):
    fig, ejes = plt.subplots(1, 2, figsize=(13, 4.8))
    for eje, esc in zip(ejes, ["Exitosa", "Fallida"]):
        datos = filas(rs, "FactorCarga", esc)
        for aid in ["hash-encadenamiento", "hash-doble", "hash-lineal"]:
            pts = sorted((r["alfaReal"], r["iteracionesProm"] if r["metricaTeoria"] == "sondas" else r["comparacionesProm"]) for r in datos if r["id"] == aid)
            if not pts:
                continue
            nombre = next(r["algoritmo"] for r in datos if r["id"] == aid)
            metrica = "sondas" if aid != "hash-encadenamiento" else "comparaciones"
            eje.plot(*zip(*pts), linestyle="none", marker=MAR[aid], markersize=8, color=COL[aid], label=f"{nombre} · medido ({metrica})")
            alfas = [i / 200 * 0.92 + 0.01 for i in range(201)]
            if aid == "hash-encadenamiento":
                teo = [1 + a / 2 if esc == "Exitosa" else a for a in alfas]
            elif aid == "hash-doble":
                teo = [(1 / a) * math.log(1 / (1 - a)) if esc == "Exitosa" else 1 / (1 - a) for a in alfas]
            else:
                teo = [0.5 * (1 + 1 / (1 - a)) if esc == "Exitosa" else 0.5 * (1 + 1 / (1 - a) ** 2) for a in alfas]
            eje.plot(alfas, teo, color=COL[aid], linewidth=1.4, alpha=.7, label="teoría")
            for a, v in pts:
                eje.annotate(f"{v:.2f}", (a, v), textcoords="offset points", xytext=(6, -4), fontsize=7.5, color=COL[aid])
        if esc == "Fallida":
            eje.set_yscale("log")
        eje.set_xlabel("factor de carga α real = n / m (N = 50 000)")
        eje.set_ylabel("promedio por búsqueda" + (" (log)" if esc == "Fallida" else ""))
        eje.set_title(f"Búsquedas {esc.lower()}s")
        h, l = eje.get_legend_handles_labels()
        visto = {}
        for hh, ll in zip(h, l):
            if ll == "teoría" and "teoría" in visto:
                continue
            visto[ll] = hh
        eje.legend(visto.values(), [k.replace("teoría", "línea = teoría (mismo color)") for k in visto.keys()], loc="upper left")
    fig.suptitle("Impacto del factor de carga α: medición (puntos) frente a la teoría de la Tarea 6.1 (líneas)", fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "grafica_factor_carga.svg"), format="svg")
    plt.close(fig)


def tiempos_n(rs, destino):
    fig, ejes = plt.subplots(1, 2, figsize=(13, 4.6), sharey=True)
    for eje, esc in zip(ejes, ["Exitosa", "Fallida"]):
        datos = filas(rs, "Tamano", esc)
        for aid in dict.fromkeys(r["id"] for r in datos):
            pts = sorted((r["n"], r["nsReloj"]) for r in datos if r["id"] == aid)
            eje.plot(*zip(*pts), marker=MAR[aid], color=COL[aid], linewidth=1.8, label=next(r["algoritmo"] for r in datos if r["id"] == aid))
        eje.set_xscale("log")
        eje.set_yscale("log")
        eje.xaxis.set_major_formatter(miles)
        eje.xaxis.set_minor_formatter(FuncFormatter(lambda *_: ""))
        eje.set_xlabel("N (escala log)")
        eje.set_title(f"Tiempo de reloj por búsqueda · {esc.lower()}s")
    ejes[0].set_ylabel("ns por búsqueda (escala log)")
    ejes[0].legend(loc="upper left")
    fig.suptitle("Tiempo real por búsqueda vs N (lotes de K consultas repetidos hasta ≥ 25 ms)", fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "grafica_tiempos_n.svg"), format="svg")
    plt.close(fig)


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    entorno, resultados = cargar(sys.argv[1])
    os.makedirs(sys.argv[2], exist_ok=True)
    comparaciones_n(resultados, entorno, sys.argv[2])
    exitosas_fallidas(resultados, sys.argv[2])
    factor_carga(resultados, sys.argv[2])
    tiempos_n(resultados, sys.argv[2])
    print("SVG generados en", sys.argv[2])
