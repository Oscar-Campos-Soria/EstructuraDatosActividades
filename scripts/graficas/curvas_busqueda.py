#!/usr/bin/env python3
"""
Gráficas TEÓRICAS de la Tarea 6.1 (SVG vectorial con matplotlib):

  curva_sondas_alfa.svg     número esperado de sondas/comparaciones en función de α ∈ [0, 0.95]
                            para encadenamiento, sondeo lineal y doble dispersión (exitosa y fallida).
  calidad_dispersion.svg    reparto de 5 000 claves "con patrón" (múltiplos de 64) según la función hash:
                            división con m potencia de 2 frente a m primo, multiplicación, plegamiento y mitad del cuadrado.

Uso:
    python3 scripts/graficas/curvas_busqueda.py Tarea6_1_CuadroComparativoBusqueda/diagramas
"""
import math
import os
import sys

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402

plt.rcParams.update({"svg.fonttype": "none", "font.family": "DejaVu Sans", "font.size": 10, "axes.titleweight": "bold",
                     "axes.grid": True, "grid.alpha": 0.3, "axes.spines.top": False, "axes.spines.right": False,
                     "legend.frameon": False, "legend.fontsize": 9})

ENC, LIN, DOB = "#1f7a4d", "#c0392b", "#7d3c98"


def curvas(destino):
    alfas = [i / 400 * 0.95 for i in range(401)]
    exito = {
        "Encadenamiento: 1 + α/2": (ENC, [1 + a / 2 for a in alfas]),
        "Sondeo lineal: ½(1 + 1/(1−α))": (LIN, [0.5 * (1 + 1 / (1 - a)) for a in alfas]),
        "Doble dispersión: (1/α)·ln(1/(1−α))": (DOB, [1.0 if a == 0 else (1 / a) * math.log(1 / (1 - a)) for a in alfas]),
    }
    fallo = {
        "Encadenamiento: α (nodos comparados)": (ENC, alfas),
        "Encadenamiento: 1 + α (incluye acceso a la cubeta)": (ENC, [1 + a for a in alfas]),
        "Sondeo lineal: ½(1 + 1/(1−α)²)": (LIN, [0.5 * (1 + 1 / (1 - a) ** 2) for a in alfas]),
        "Doble dispersión: 1/(1−α)": (DOB, [1 / (1 - a) for a in alfas]),
    }
    fig, (e1, e2) = plt.subplots(1, 2, figsize=(12.5, 4.8))
    for nombre, (color, ys) in exito.items():
        e1.plot(alfas, ys, color=color, linewidth=2.2, label=nombre)
    e1.set_title("Búsqueda EXITOSA")
    e1.set_ylim(0.9, 11)
    for nombre, (color, ys) in fallo.items():
        e2.plot(alfas, [max(y, 1e-2) for y in ys], color=color, linewidth=2.2, label=nombre,
                linestyle=":" if "nodos comparados" in nombre else "-")
    e2.set_yscale("log")
    e2.set_title("Búsqueda FALLIDA (escala logarítmica)")
    for eje in (e1, e2):
        eje.set_xlabel("factor de carga α = n / m")
        eje.set_ylabel("sondas / comparaciones esperadas")
        eje.set_xlim(0, 0.95)
        for a in (0.5, 0.75, 0.9):
            eje.axvline(a, color="#999", linewidth=0.8, linestyle="--")
        eje.legend(loc="upper left")
    e2.annotate("α = 0.95: lineal ≈ 200.5 sondas\ndoble ≈ 20 · encadenamiento ≈ 1.95",
                xy=(0.95, 200.5), xytext=(0.36, 0.025), fontsize=9, arrowprops=dict(arrowstyle="->", color="#555"))
    e1.annotate("α = 0.9: lineal 5.5 · doble 2.56 · encad. 1.45", xy=(0.9, 5.5), xytext=(0.30, 8.5), fontsize=9,
                arrowprops=dict(arrowstyle="->", color="#555"))
    fig.suptitle("Número esperado de sondas en función del factor de carga (hashing uniforme; Knuth para sondeo lineal)",
                 fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "curva_sondas_alfa.svg"), format="svg")
    plt.close(fig)


def calidad(destino):
    claves = [64 * i for i in range(5_000)]
    A = 2_654_435_769

    def division(k, m):
        return k % m

    def multiplicacion(k, m):
        return (((k * A) & 0xFFFFFFFF) * m) >> 32

    def plegamiento(k, m):
        s = 0
        while k:
            s += k % 1000
            k //= 1000
        return s % m

    def mitad_cuadrado(k, m):
        return (((k * k) >> 16) & 0xFFFFFFFF) % m

    metodos = [
        ("División, m = 1024 (potencia de 2)", 1024, division, "#c0392b"),
        ("División, m = 1031 (primo)", 1031, division, "#1f7a4d"),
        ("Multiplicación (Knuth), m = 1024", 1024, multiplicacion, "#1f6fb2"),
        ("Plegamiento (grupos de 3 dígitos), m = 1031", 1031, plegamiento, "#b9770e"),
        ("Mitad del cuadrado, m = 1031", 1031, mitad_cuadrado, "#7d3c98"),
    ]
    fig, (e1, e2) = plt.subplots(1, 2, figsize=(12.5, 4.6), gridspec_kw={"width_ratios": [1.6, 1]})
    nombres, maximos, ocupadas = [], [], []
    for nombre, m, f, color in metodos:
        carga = [0] * m
        for k in claves:
            carga[f(k, m)] += 1
        orden = sorted(carga, reverse=True)
        e1.plot(range(m), orden, color=color, linewidth=1.8, label=f"{nombre}: máx. {orden[0]}, ocupadas {sum(c > 0 for c in carga)}")
        nombres.append(nombre.split(",")[0] + ("\n(m potencia de 2)" if m == 1024 and f is division else ("\n(m primo)" if f is division else "")))
        maximos.append(orden[0])
        ocupadas.append(sum(c > 0 for c in carga))
    e1.set_yscale("log")
    e1.set_xlabel("cubetas ordenadas de mayor a menor carga")
    e1.set_ylabel("claves por cubeta (escala log)")
    e1.set_title("Perfil de carga: 5 000 claves k = 64·i (ideal ≈ 4.9 por cubeta)")
    e1.axhline(5000 / 1031, color="#999", linestyle="--", linewidth=1)
    e1.legend(loc="upper right", fontsize=8)
    barras = e2.barh(range(len(nombres)), maximos, color=[m[3] for m in metodos])
    e2.set_xscale("log")
    e2.set_yticks(range(len(nombres)))
    e2.set_yticklabels(nombres, fontsize=8.5)
    e2.invert_yaxis()
    e2.set_xlabel("cadena más larga (escala log)")
    e2.set_title("Peor cubeta (colisiones)")
    for b, v in zip(barras, maximos):
        e2.text(v * 1.1, b.get_y() + b.get_height() / 2, str(v), va="center", fontsize=9)
    fig.suptitle("Calidad de las funciones de dispersión ante claves con patrón: por qué conviene m primo (o el método de multiplicación)",
                 fontsize=12, fontweight="bold")
    fig.tight_layout()
    fig.savefig(os.path.join(destino, "calidad_dispersion.svg"), format="svg")
    plt.close(fig)


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(1)
    os.makedirs(sys.argv[1], exist_ok=True)
    curvas(sys.argv[1])
    calidad(sys.argv[1])
    print("SVG generados en", sys.argv[1])
