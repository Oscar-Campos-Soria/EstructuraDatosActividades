#!/usr/bin/env python3
"""
Convierte resultados_busqueda.json (Tarea 6.2) en tablas Markdown para el reporte.

Uso:
    python3 scripts/graficas/tablas_busqueda.py Tarea6_2_EvaluacionEmpiricaBusqueda/resultados/resultados_busqueda.json > tablas.md

Secciones (separadas por <!--TABLA:nombre--> … <!--FIN-->): entorno, exitosas, fallidas, tiempos, construccion,
alfa y teoria (contraste con las predicciones de la Tarea 6.1).
"""
import json
import math
import sys


def m(n):
    return f"{n:,.0f}".replace(",", " ")


def d(v, dec=2):
    return f"{v:,.{dec}f}".replace(",", " ")


def ns(v):
    return f"{v / 1000:.2f} µs" if v >= 1000 else f"{v:.1f} ns"


def main():
    with open(sys.argv[1], encoding="utf-8") as f:
        datos = json.load(f)
    e, rs = datos["entorno"], datos["resultados"]
    tam = [r for r in rs if r["experimento"] == "Tamano"]
    ns_ = sorted({r["n"] for r in tam})
    ids = list(dict.fromkeys(r["id"] for r in tam))
    nombre = {r["id"]: r["algoritmo"] for r in rs}

    def fila(aid, n, esc):
        return next((r for r in tam if r["id"] == aid and r["n"] == n and r["escenario"] == esc), None)

    print("<!--TABLA:entorno-->")
    print("| Parámetro | Valor |\n|---|---|")
    print(f"| Fecha de ejecución | {e['fecha']} |")
    print(f"| Sistema operativo | {e['sistemaOperativo']} |")
    print(f"| Procesador | {e['procesador']} ({e['nucleosLogicos']} hilos lógicos) |")
    print(f"| Runtime | {e['runtime']} · {e['compilacion']} · `TieredCompilation=false` |")
    print(f"| Semilla / K | {e['semilla']} / {m(e['k'])} consultas por lote |")
    print(f"| Mediciones | {len(rs)} filas ({sum(r['verificado'] for r in rs)} verificadas) |")
    print("<!--FIN-->\n")

    for esc, clave in [("Exitosa", "exitosas"), ("Fallida", "fallidas")]:
        print(f"<!--TABLA:{clave}-->")
        print("| Algoritmo | " + " | ".join(f"N = {m(n)}: prom. / máx." for n in ns_) + " | Iter./sondas prom. (N máx.) |")
        print("|---|" + "---:|" * (len(ns_) + 1))
        for aid in ids:
            celdas = []
            for n in ns_:
                r = fila(aid, n, esc)
                celdas.append(f"{d(r['comparacionesProm'])} / {m(r['comparacionesMax'])}" if r else "—")
            r = fila(aid, ns_[-1], esc)
            print(f"| {nombre[aid]} | " + " | ".join(celdas) + f" | {d(r['iteracionesProm'])} |")
        print("<!--FIN-->\n")

    print("<!--TABLA:tiempos-->")
    print("| Algoritmo | Escenario | " + " | ".join(f"N = {m(n)}: reloj / CPU" for n in ns_) + " |")
    print("|---|---|" + "---:|" * len(ns_))
    for aid in ids:
        for esc in ("Exitosa", "Fallida"):
            celdas = []
            for n in ns_:
                r = fila(aid, n, esc)
                celdas.append(f"{ns(r['nsReloj'])} / {ns(r['nsCpu'])}" if r else "—")
            print(f"| {nombre[aid]} | {esc} | " + " | ".join(celdas) + " |")
    print("<!--FIN-->\n")

    print("<!--TABLA:construccion-->")
    print("| Algoritmo | " + " | ".join(f"N = {m(n)}" for n in ns_) + " | Detalle (N máx.) |")
    print("|---|" + "---:|" * len(ns_) + "---|")
    for aid in ids:
        celdas, ultimo = [], None
        for n in ns_:
            r = fila(aid, n, "Construccion")
            ultimo = r
            celdas.append(f"{r['relojMs']:.3f} ms" if r else "—")
        det = (f"m = {m(ultimo['capacidad'])}, α = {ultimo['alfaReal']:.3f}, {m(ultimo['colisiones'])} colisiones, "
               f"{ultimo['redimensionamientos']} rehashing(s)" + (f", cadena máx. {ultimo['longitudMaxCadena']}" if ultimo['longitudMaxCadena'] else "")
               if ultimo and ultimo["capacidad"] else (ultimo["observacion"] if ultimo else ""))
        print(f"| {nombre[aid]} | " + " | ".join(celdas) + f" | {det} |")
    print("<!--FIN-->\n")

    print("<!--TABLA:alfa-->")
    alfa = [r for r in rs if r["experimento"] == "FactorCarga"]
    print("| α objetivo | α real (m) | Tabla | Colisiones al insertar | Exitosa: medido / teoría | Fallida: medido / teoría | Fallida máx. | Tiempo exitosa / fallida |")
    print("|:--:|:--:|---|---:|---:|---:|---:|---:|")
    for a in sorted({r["alfaObjetivo"] for r in alfa}):
        for aid in ["hash-encadenamiento", "hash-doble", "hash-lineal"]:
            c = next((r for r in alfa if r["id"] == aid and r["alfaObjetivo"] == a and r["escenario"] == "Construccion"), None)
            ex = next((r for r in alfa if r["id"] == aid and r["alfaObjetivo"] == a and r["escenario"] == "Exitosa"), None)
            fa = next((r for r in alfa if r["id"] == aid and r["alfaObjetivo"] == a and r["escenario"] == "Fallida"), None)
            if not (c and ex and fa):
                continue
            met = "sondas" if ex["metricaTeoria"] == "sondas" else "comp."
            v = (lambda r: r["iteracionesProm"] if r["metricaTeoria"] == "sondas" else r["comparacionesProm"])
            print(f"| {a:.2f} | {c['alfaReal']:.4f} ({m(c['capacidad'])}) | {nombre[aid]} | {m(c['colisiones'])} | "
                  f"{d(v(ex), 3)} / {d(ex['teoria'], 3)} {met} | {d(v(fa), 3)} / {d(fa['teoria'], 3)} {met} | {m(fa['iteracionesMax'])} | {ns(ex['nsReloj'])} / {ns(fa['nsReloj'])} |")
    print("<!--FIN-->\n")

    print("<!--TABLA:teoria-->")
    n = ns_[-1]
    print(f"| Algoritmo | Escenario | Predicción (Tarea 6.1) | Teoría con N = {m(n)} | Medido | Diferencia |")
    print("|---|---|---|---:|---:|---:|")
    pred = {("secuencial", "Exitosa"): "(n + 1)/2", ("secuencial", "Fallida"): "n",
            ("secuencial-centinela", "Exitosa"): "(n + 1)/2", ("secuencial-centinela", "Fallida"): "n + 1 (incluye al centinela)",
            ("binaria", "Exitosa"): "≈ log₂(n + 1) − 1", ("binaria", "Fallida"): "≈ log₂(n + 1)",
            ("hash-encadenamiento", "Exitosa"): "1 + α/2 comparaciones", ("hash-encadenamiento", "Fallida"): "α comparaciones",
            ("hash-doble", "Exitosa"): "(1/α)·ln(1/(1−α)) sondas", ("hash-doble", "Fallida"): "1/(1−α) sondas",
            ("hash-lineal", "Exitosa"): "½(1 + 1/(1−α)) sondas", ("hash-lineal", "Fallida"): "½(1 + 1/(1−α)²) sondas"}
    for aid in ids:
        for esc in ("Exitosa", "Fallida"):
            r = fila(aid, n, esc)
            if not r:
                continue
            medido = r["iteracionesProm"] if r["metricaTeoria"] == "sondas" else r["comparacionesProm"]
            dif = (medido - r["teoria"]) / r["teoria"] * 100 if r["teoria"] else float("nan")
            extra = f" (α = {r['alfaReal']:.3f})" if r["capacidad"] else ""
            print(f"| {nombre[aid]} | {esc} | {pred.get((aid, esc), '')}{extra} | {d(r['teoria'], 3)} | {d(medido, 3)} | {dif:+.1f} % |")
    print("<!--FIN-->")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print(__doc__)
        sys.exit(1)
    main()
