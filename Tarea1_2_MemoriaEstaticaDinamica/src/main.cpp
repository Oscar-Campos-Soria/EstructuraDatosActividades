#include <iostream>
#include <chrono>
#include "VectorDinamico.hpp"
#include "GestionMemoria.hpp"

constexpr size_t N_ELEMENTOS = 100000;

void probarRedimensionamientoVisual() {
    std::cout << "\n========================================================\n";
    std::cout << " 2. VISUALIZACIÓN DE REDIMENSIONAMIENTO DINÁMICO EN HEAP\n";
    std::cout << "========================================================\n";
    std::cout << "Insertando elementos paso a paso para observar el cambio de direcciones:\n\n";

    VectorDinamico vecVisual(2, false); // Muestra logs de reasignación en consola
    for (int i = 1; i <= 9; ++i) {
        std::cout << "-> Agregando elemento " << i << "...\n";
        vecVisual.agregar(i * 10);
    }
}

void probarDesempeñoEstatico() {
    auto inicio = std::chrono::high_resolution_clock::now();

    static int arregloEstatico[N_ELEMENTOS]; 
    for (size_t i = 0; i < N_ELEMENTOS; ++i) {
        arregloEstatico[i] = static_cast<int>(i);
    }

    // Lectura ficticia para evitar la advertencia de variable no utilizada
    volatile int suma = arregloEstatico[0] + arregloEstatico[N_ELEMENTOS - 1];
    (void)suma;

    auto fin = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double, std::milli> tiempo = fin - inicio;
    std::cout << "  [STACK]  Tiempo de asignación (100,000 elementos): " << tiempo.count() << " ms\n";
}

void probarDesempeñoDinamico() {
    auto inicio = std::chrono::high_resolution_clock::now();

    // Modo silencioso activado para la prueba masiva
    VectorDinamico vectorDinamico(4, true); 
    for (size_t i = 0; i < N_ELEMENTOS; ++i) {
        vectorDinamico.agregar(static_cast<int>(i));
    }

    auto fin = std::chrono::high_resolution_clock::now();
    std::chrono::duration<double, std::milli> tiempo = fin - inicio;
    std::cout << "  [HEAP]   Tiempo de asignación + redimensiones (100,000 elem.): " << tiempo.count() << " ms\n";
}

int main() {
    std::cout << "\n========================================================\n";
    std::cout << "  PRÁCTICA TAREA 1.2: MEMORIA ESTÁTICA VS DINÁMICA      \n";
    std::cout << "========================================================\n";

    demostrarGestionMemoria();
    probarRedimensionamientoVisual();

    std::cout << "\n========================================================\n";
    std::cout << " 3. COMPARATIVA DE DESEMPEÑO Y TIEMPOS DE EJECUCIÓN     \n";
    std::cout << "========================================================\n";
    probarDesempeñoEstatico();
    probarDesempeñoDinamico();

    std::cout << "\n========================================================\n";
    std::cout << "  PRUEBAS FINALIZADAS CON ÉXITO                         \n";
    std::cout << "========================================================\n\n";

    return 0;
}