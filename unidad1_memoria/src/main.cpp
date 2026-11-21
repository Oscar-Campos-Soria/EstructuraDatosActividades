#include "Consola.hpp"
#include "GestionMemoria.hpp"
#include "VectorDinamico.hpp"

#include <algorithm>
#include <chrono>
#include <cstddef>
#include <exception>
#include <iostream>
#include <new>

namespace {

/// Cantidad de elementos usada en la comparativa de rendimiento.
constexpr std::size_t N_ELEMENTOS = 100000;

/// Elementos insertados en la demostración visual (con capacidad inicial 2
/// se producen reasignaciones en 2 -> 4 -> 8 -> 16).
constexpr int ELEMENTOS_DEMO_VISUAL = 9;

/**
 * @brief Ejecuta una tarea y devuelve su duración en milisegundos.
 *
 * Se usa steady_clock porque es monótono: a diferencia de
 * high_resolution_clock (que puede ser un alias de system_clock), no se ve
 * afectado por ajustes del reloj del sistema durante la medición.
 */
template <typename Tarea>
double medirTiempoMs(Tarea&& tarea) {
    const auto inicio = std::chrono::steady_clock::now();
    tarea();
    const auto fin = std::chrono::steady_clock::now();
    return std::chrono::duration<double, std::milli>(fin - inicio).count();
}

/// @brief Sección 2: muestra en consola cada reasignación del vector en el Heap.
void probarRedimensionamientoVisual() {
    imprimirEncabezado(" 2. VISUALIZACIÓN DE REDIMENSIONAMIENTO DINÁMICO EN HEAP");
    std::cout << "Insertando elementos paso a paso para observar el cambio de direcciones:\n\n";

    VectorDinamico vecVisual(2, false);
    for (int i = 1; i <= ELEMENTOS_DEMO_VISUAL; ++i) {
        std::cout << "-> Agregando elemento " << i << "...\n";
        vecVisual.agregar(i * 10);
    }
}

/**
 * @brief Mide el llenado de un arreglo de tamaño fijo.
 *
 * El arreglo es @c static (segmento .bss, reservado al cargar el programa):
 * declararlo como variable local automática de 100,000 int (~400 KB) podría
 * desbordar el Stack en algunos sistemas.
 */
double probarDesempenoEstatico() {
    static int arregloEstatico[N_ELEMENTOS];

    const double tiempoMs = medirTiempoMs([] {
        for (std::size_t i = 0; i < N_ELEMENTOS; ++i) {
            arregloEstatico[i] = static_cast<int>(i);
        }
        // La lectura volatile impide que el optimizador elimine el bucle.
        volatile int suma = arregloEstatico[0] + arregloEstatico[N_ELEMENTOS - 1];
        (void)suma;
    });

    std::cout << "  " << colorear("[ESTÁTICA]", Color::Verde, true) << " Tiempo de asignación ("
              << formatearConMiles(N_ELEMENTOS) << " elementos): " << tiempoMs << " ms\n";
    return tiempoMs;
}

/// @brief Mide el llenado del VectorDinamico, incluyendo el costo de sus reasignaciones.
double probarDesempenoDinamico() {
    const double tiempoMs = medirTiempoMs([] {
        VectorDinamico vectorDinamico(4, true);  // Silencioso: no medir la E/S de consola.
        for (std::size_t i = 0; i < N_ELEMENTOS; ++i) {
            vectorDinamico.agregar(static_cast<int>(i));
        }
        volatile int suma = vectorDinamico.obtener(0) + vectorDinamico.obtener(N_ELEMENTOS - 1);
        (void)suma;
    });

    std::cout << "  " << colorear("[HEAP]", Color::Magenta, true) << "   Tiempo de asignación + redimensiones ("
              << formatearConMiles(N_ELEMENTOS) << " elem.): " << tiempoMs << " ms\n";
    return tiempoMs;
}

/**
 * @brief Gráfica de barras horizontales proporcionales al tiempo de cada prueba.
 *
 * La barra más larga corresponde al tiempo máximo y las demás se escalan
 * respecto a ella, de modo que la diferencia se aprecia sin leer los números.
 */
void mostrarGraficaComparativa(double tiempoEstaticoMs, double tiempoDinamicoMs) {
    constexpr std::size_t ANCHO_BARRA = 36;
    const double maximo = std::max(tiempoEstaticoMs, tiempoDinamicoMs);

    std::cout << "\n  " << colorear("Gráfica comparativa (barra más corta = más rápido):", Color::Cian, true) << "\n";
    imprimirTabla(
        {"Memoria", "Tiempo (ms)", "Proporción"},
        {
            {colorear("ESTÁTICA", Color::Verde, true), formatearDecimal(tiempoEstaticoMs, 3),
             colorear(barraProporcional(tiempoEstaticoMs, maximo, ANCHO_BARRA), Color::Verde)},
            {colorear("HEAP", Color::Magenta, true), formatearDecimal(tiempoDinamicoMs, 3),
             colorear(barraProporcional(tiempoDinamicoMs, maximo, ANCHO_BARRA), Color::Magenta)},
        },
        {Alineacion::Izquierda, Alineacion::Derecha, Alineacion::Izquierda});

    if (tiempoEstaticoMs > 0.0) {
        std::cout << "  El vector dinámico tardó " << colorear(formatearDecimal(tiempoDinamicoMs / tiempoEstaticoMs, 2) + "x", Color::Amarillo, true)
                  << " el tiempo del arreglo estático.\n";
    }
}

}  // namespace

int main() {
    // Las excepciones de memoria o de validación se reportan con un mensaje
    // claro en vez de terminar abruptamente con std::terminate.
    try {
        imprimirEncabezado("  PRÁCTICA TAREA 1.2: MEMORIA ESTÁTICA VS DINÁMICA      ");

        demostrarGestionMemoria();
        probarRedimensionamientoVisual();

        imprimirEncabezado(" 3. COMPARATIVA DE DESEMPEÑO Y TIEMPOS DE EJECUCIÓN     ");
        const double tiempoEstaticoMs = probarDesempenoEstatico();
        const double tiempoDinamicoMs = probarDesempenoDinamico();
        mostrarGraficaComparativa(tiempoEstaticoMs, tiempoDinamicoMs);

        imprimirEncabezado("  PRUEBAS FINALIZADAS CON ÉXITO                         ", Color::Verde);
        std::cout << '\n';
    } catch (const std::bad_alloc&) {
        std::cerr << "\n[ERROR] Memoria insuficiente para completar la práctica.\n";
        return 1;
    } catch (const std::exception& e) {
        std::cerr << "\n[ERROR] " << e.what() << '\n';
        return 1;
    }
    return 0;
}
