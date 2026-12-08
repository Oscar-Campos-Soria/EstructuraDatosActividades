#!/usr/bin/env python3
"""
Convierte resultados_benchmark.json en tablas Markdown para el reporte de la Tarea 5.2.

Uso:
    python3 scripts/graficas/tablas_markdown.py Tarea5_2_BancoPruebasOrdenamiento/resultados/resultados_benchmark.json > tablas.md

Secciones generadas (separadas por marcadores <!--TABLA:nombre--> … <!--FIN-->):
  tiempos   : por N, tiempo de reloj / CPU para las 3 condiciones (más rápido y más lento en negritas)
  operaciones: comparaciones, escrituras, lecturas de disco y pasadas con N máximo
  exponentes: pendiente log-log b (T ∝ N^b) entre el N menor y el mayor
  entorno   : datos del equipo
"""
import json
import math
import sys

CONDICIONES = ["Aleatorio", "Ordenado", "Inverso"]


def ms(v):
    if v >= 1000:
        return f"{v / 1000:.2f} s"
    if v >= 10:
        return f"{v:.1f} ms"
    return f"{v:.3f} ms"


def miles(n):
    return f"{n:,}".replace(",", " ")


def main():
    with open(sys.argv[1], encoding="utf-8") as f:
        datos = json.load(f)
    e, rs = datos["entorno"], datos["resultados"]
    ids = list(dict.fromkeys(r["id"] for r in rs))
    nombre = {r["id"]: r["algoritmo"] for r in rs}
    tipo = {r["id"]: r["tipo"] for r in rs}
    ns = sorted({r["n"] for r in rs})

    def buscar(aid, n, c):
        return next((r for r in rs if r["id"] == aid and r["n"] == n and r["condicion"] == c), None)

    print("<!--TABLA:entorno-->")
    print("| Parámetro | Valor |\n|---|---|")
    print(f"| Fecha de ejecución | {e['fecha']} |")
    print(f"| Sistema operativo | {e['sistemaOperativo']} |")
    print(f"| Procesador | {e['procesador']} ({e['nucleosLogicos']} hilos lógicos) |")
    print(f"| Runtime / compilación | {e['runtime']} · {e['compilacion']} · `TieredCompilation=false` |")
    print(f"| Semilla aleatoria | {e['semilla']} |")
    print(f"| Búfer de E/S por archivo (externos) | {e['buferBytes']} bytes = {e['buferBytes'] // 4} enteros |")
    print(f"| Ejecuciones | {len(rs)} ({sum(r['verificado'] for r in rs)} verificadas como ordenadas) |")
    print("<!--FIN-->\n")

    print("<!--TABLA:tiempos-->")
    for n in ns:
        print(f"\n**N = {miles(n)}** · tiempo de reloj / tiempo de CPU (más rápido de cada columna en **negritas**, más lento en *cursivas*)\n")
        print("| Algoritmo | Tipo | " + " | ".join(f"{c}: reloj | {c}: CPU" for c in CONDICIONES) + " |")
        print("|---|---|" + "---:|---:|" * len(CONDICIONES))
        extremos = {}
        for c in CONDICIONES:
            vals = [r["tiempoRelojMs"] for r in rs if r["n"] == n and r["condicion"] == c]
            extremos[c] = (min(vals), max(vals)) if vals else (None, None)
        for aid in ids:
            celdas = []
            for c in CONDICIONES:
                r = buscar(aid, n, c)
                if not r:
                    celdas += ["—", "—"]
                    continue
                t = ms(r["tiempoRelojMs"])
                if r["tiempoRelojMs"] == extremos[c][0]:
                    t = f"**{t}**"
                elif r["tiempoRelojMs"] == extremos[c][1]:
                    t = f"*{t}*"
                celdas += [t, ms(r["tiempoCpuMs"])]
            print(f"| {nombre[aid]} | {tipo[aid]} | " + " | ".join(celdas) + " |")
    print("<!--FIN-->\n")

    nmax = ns[-1]
    print("<!--TABLA:operaciones-->")
    print(f"| Algoritmo | Condición | Comparaciones | Escrituras | Lecturas de disco | Pasadas | Observación |")
    print("|---|---|---:|---:|---:|---:|---|")
    for aid in ids:
        for c in CONDICIONES:
            r = buscar(aid, nmax, c)
            if r:
                print(f"| {nombre[aid]} | {c} | {miles(r['comparaciones'])} | {miles(r['escrituras'])} | "
                      f"{miles(r['lecturasDisco']) if r['lecturasDisco'] else '—'} | {r['pasadas']} | {r['observacion'] or '—'} |")
    print("<!--FIN-->\n")

    n0 = ns[0]
    print("<!--TABLA:exponentes-->")
    print(f"| Algoritmo | Teoría (promedio) | b aleatorio | b ordenado | b inverso | T({miles(nmax)}) / T({miles(n0)}) aleatorio |")
    print("|---|---|:--:|:--:|:--:|:--:|")
    teoria = {"burbuja": "n² → b = 2", "quicksort": "n log n → b ≈ 1.1", "shellsort": "≈ n^1.2", "radix": "d·n → b = 1",
              "intercalacion": "n → b = 1", "mezcla-directa": "n log n → b ≈ 1.1", "mezcla-natural": "n log r → b ≈ 1.1"}
    for aid in ids:
        fila, razon = [], "—"
        for c in CONDICIONES:
            a, b = buscar(aid, n0, c), buscar(aid, nmax, c)
            if a and b and a["tiempoRelojMs"] > 0:
                fila.append(f"{math.log(b['tiempoRelojMs'] / a['tiempoRelojMs']) / math.log(nmax / n0):.2f}")
                if c == "Aleatorio":
                    razon = f"{b['tiempoRelojMs'] / a['tiempoRelojMs']:.1f}×"
            else:
                fila.append("—")
        print(f"| {nombre[aid]} | {teoria.get(aid, '')} | " + " | ".join(fila) + f" | {razon} |")
    print(f"\nReferencia: al pasar de N = {miles(n0)} a {miles(nmax)} (×{nmax // n0}), un algoritmo Θ(n) crece ×{nmax // n0}, "
          f"uno Θ(n log n) crece ×{nmax * math.log2(nmax) / (n0 * math.log2(n0)):.1f} y uno Θ(n²) crece ×{(nmax // n0) ** 2}.")
    print("<!--FIN-->")


if __name__ == "__main__":
    main()
