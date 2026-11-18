#pragma once
#include <iostream>
#include <memory>
#include <string>
#include <iomanip>

class Persona {
private:
    std::string nombre;
    int edad;

public:
    Persona(const std::string& n, int e) : nombre(n), edad(e) {
        std::cout << "    [CONSTRUCTOR] " << std::left << std::setw(20) << nombre 
                  << " -> Instanciado en dir: " << static_cast<void*>(this) << "\n";
    }

    ~Persona() {
        std::cout << "    [DESTRUCTOR]  " << std::left << std::setw(20) << nombre 
                  << " -> Objeto destruido/liberado.\n";
    }
    
    void mostrarDatos() const {
        std::cout << "    [DATOS]       Persona: " << nombre << " | Edad: " << edad << "\n";
    }
};

void demostrarGestionMemoria() {
    std::cout << "\n========================================================\n";
    std::cout << " 1. DEMOSTRACIÓN VISUAL DE DIRECCIONES (STACK VS HEAP) \n";
    std::cout << "========================================================\n";

    int variableLocalStack = 100;
    std::cout << "\n[STACK] Dirección base de variable en Stack: " << static_cast<void*>(&variableLocalStack) << "\n";

    std::cout << "\n--- A. Objeto en STACK (Memoria Automática) ---\n";
    {
        Persona pEstatica("Carlos (Stack)", 21);
        pEstatica.mostrarDatos();
    } // Se destruye automáticamente aquí

    std::cout << "\n--- B. Objeto en HEAP (Puntero Tradicional / Manual) ---\n";
    Persona* pHeap = new Persona("Ana (Heap Crudo)", 25);
    std::cout << "    [PUNTERO STACK] Apunta a la dir en Heap: " << static_cast<void*>(pHeap) << "\n";
    pHeap->mostrarDatos();
    delete pHeap; // Liberación manual obligatoria

    std::cout << "\n--- C. Objeto en HEAP (Puntero Inteligente / Smart Pointer) ---\n";
    {
        std::unique_ptr<Persona> pSmart = std::make_unique<Persona>("Luis (Heap Smart)", 30);
        std::cout << "    [PUNTERO STACK] Apunta a la dir en Heap: " << static_cast<void*>(pSmart.get()) << "\n";
        pSmart->mostrarDatos();
    } // Destrucción automática administrada por el Smart Pointer
}