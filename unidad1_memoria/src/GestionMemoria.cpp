#include "GestionMemoria.hpp"
#include "Consola.hpp"

#include <iomanip>
#include <iostream>
#include <memory>
#include <stdexcept>
#include <string>
#include <utility>
#include <vector>

Persona::Persona(std::string nombre, int edad) : nombre(std::move(nombre)), edad(edad) {
    if (this->edad < 0) {
        throw std::invalid_argument("Persona: la edad no puede ser negativa");
    }
    std::cout << "    " << colorear("[CONSTRUCTOR]", Color::Verde, true) << ' '
              << std::left << std::setw(20) << this->nombre
              << " -> Instanciado en dir: " << static_cast<void*>(this) << "\n";
}

Persona::~Persona() {
    std::cout << "    " << colorear("[DESTRUCTOR]", Color::Rojo, true) << "  "
              << std::left << std::setw(20) << nombre
              << " -> Objeto destruido/liberado.\n";
}

void Persona::mostrarDatos() const {
    std::cout << "    " << colorear("[DATOS]", Color::Azul, true)
              << "       Persona: " << nombre << " | Edad: " << edad << "\n";
}

namespace {

/// Variable con duración de almacenamiento estática: el enlazador la ubica en
/// el segmento .data y existe durante toda la ejecución, sin new ni ámbito.
int contadorEstatico = 2026;

/**
 * @brief Direcciones capturadas durante la demostración, agrupadas por segmento.
 *
 * Se guardan como texto (no como punteros) porque varios objetos ya fueron
 * destruidos cuando se dibuja el mapa: conservar el número es seguro, mientras
 * que conservar un puntero a un objeto destruido sería un puntero colgante.
 */
struct RegistroDirecciones {
    std::vector<std::pair<std::string, std::string>> stack;
    std::vector<std::pair<std::string, std::string>> heap;
    std::vector<std::pair<std::string, std::string>> estatica;
};

void imprimirSubtitulo(std::string_view texto) {
    std::cout << "\n" << colorear(texto, Color::Amarillo, true) << "\n";
}

void imprimirNota(std::string_view texto) {
    std::cout << "  " << colorear("Nota:", Color::Cian, true) << ' ' << texto << "\n";
}

std::string etiquetaPunteroStack() {
    return "    " + colorear("[PUNTERO STACK]", Color::Amarillo, true) + " Apunta a la dir en Heap: ";
}

void demostrarObjetoEnStack(RegistroDirecciones& registro) {
    imprimirSubtitulo("--- A. Objeto en STACK (Memoria Automática) ---");
    Persona pEstatica("Carlos (Stack)", 21);
    pEstatica.mostrarDatos();
    registro.stack.emplace_back("Objeto Carlos (Stack)", formatearDireccion(&pEstatica));
}  // Fin del ámbito: el destructor se invoca automáticamente.

void demostrarHeapManual(RegistroDirecciones& registro) {
    imprimirSubtitulo("--- B. Objeto en HEAP (Puntero Tradicional / Manual) ---");
    Persona* pHeap = new Persona("Ana (Heap Crudo)", 25);
    std::cout << etiquetaPunteroStack() << static_cast<void*>(pHeap) << "\n";
    pHeap->mostrarDatos();

    registro.stack.emplace_back("Puntero crudo pHeap", formatearDireccion(&pHeap));
    registro.heap.emplace_back("Objeto Ana (Heap Crudo)", formatearDireccion(pHeap));

    delete pHeap;  // Se mantiene intencionalmente manual: es el caso que se quiere ilustrar.
}

void demostrarHeapInteligente(RegistroDirecciones& registro) {
    imprimirSubtitulo("--- C. Objeto en HEAP (Puntero Inteligente / Smart Pointer) ---");
    auto pSmart = std::make_unique<Persona>("Luis (Heap Smart)", 30);
    std::cout << etiquetaPunteroStack() << static_cast<void*>(pSmart.get()) << "\n";
    pSmart->mostrarDatos();

    registro.stack.emplace_back("std::unique_ptr pSmart", formatearDireccion(&pSmart));
    registro.heap.emplace_back("Objeto Luis (Heap Smart)", formatearDireccion(pSmart.get()));
}  // unique_ptr libera el objeto al salir del ámbito (RAII).

/**
 * @brief Dibuja los tres segmentos en el orden típico de Linux x86-64:
 *        direcciones altas (Stack) arriba y bajas (zona estática) abajo.
 */
void imprimirMapaMemoria(const RegistroDirecciones& registro) {
    imprimirSubtitulo("--- D. Mapa de segmentos de memoria (direcciones reales) ---");
    imprimirPanel({
        {"STACK    · automática · crece hacia abajo ↓", Color::Amarillo, registro.stack},
        {"HEAP     · dinámica (new / make_unique) · crece ↑", Color::Magenta, registro.heap},
        {"ESTÁTICA · .data / .bss · vive todo el programa", Color::Verde, registro.estatica},
    });

    // Las direcciones repetidas no son un error: muestran que la memoria liberada se reutiliza.
    // Índices según el orden de registro: stack = {variable, Carlos, pHeap, pSmart}, heap = {Ana, Luis}.
    if (registro.heap.size() >= 2 && registro.heap[0].second == registro.heap[1].second) {
        imprimirNota("Luis ocupa el bloque de Ana: el asignador reutilizó la memoria liberada por delete.");
    }
    if (registro.stack.size() >= 4 && registro.stack[2].second == registro.stack[3].second) {
        imprimirNota("pHeap y pSmart comparten dirección: B y C usan el mismo marco de Stack, uno tras otro.");
    }
}

}  // namespace

void demostrarGestionMemoria() {
    imprimirEncabezado(" 1. DEMOSTRACIÓN VISUAL DE DIRECCIONES (STACK VS HEAP) ");

    RegistroDirecciones registro;

    int variableLocalStack = 100;
    std::cout << "\n" << colorear("[STACK]", Color::Amarillo, true)
              << " Dirección base de variable en Stack: " << static_cast<void*>(&variableLocalStack) << "\n";
    std::cout << colorear("[ESTÁTICA]", Color::Verde, true)
              << " Dirección de variable estática (valor " << contadorEstatico << "): "
              << static_cast<void*>(&contadorEstatico) << "\n";
    registro.stack.emplace_back("variableLocalStack", formatearDireccion(&variableLocalStack));
    registro.estatica.emplace_back("contadorEstatico", formatearDireccion(&contadorEstatico));

    demostrarObjetoEnStack(registro);
    demostrarHeapManual(registro);
    demostrarHeapInteligente(registro);
    imprimirMapaMemoria(registro);
}
