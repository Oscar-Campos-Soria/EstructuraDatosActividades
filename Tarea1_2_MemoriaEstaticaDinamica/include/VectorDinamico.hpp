#pragma once
#include <iostream>
#include <chrono>
#include <iomanip>

/**
 * @brief Clase que demuestra el comportamiento de la memoria dinámica 
 * mediante un vector redimensionable implementado manualmente.
 */
class VectorDinamico {
private:
    int* datos;
    size_t capacidad;
    size_t tamaño;
    bool modoSilencioso;

public:
    // Constructor: Acepta capacidad inicial y bandera para ocultar o mostrar logs
    explicit VectorDinamico(size_t capacidadInicial = 4, bool silencioso = false) 
        : capacidad(capacidadInicial), tamaño(0), modoSilencioso(silencioso) {
        datos = new int[capacidad];
        if (!modoSilencioso) {
            std::cout << "  [HEAP INIT] Vector creado en dirección Heap: " << static_cast<void*>(datos) 
                      << " | Capacidad inicial: " << capacidad << "\n";
        }
    }

    // Destructor: Libera memoria reservada en el Heap
    ~VectorDinamico() {
        if (!modoSilencioso) {
            std::cout << "  [HEAP FREE] Memoria liberada en dirección: " << static_cast<void*>(datos) << "\n";
        }
        delete[] datos;
    }

    // Deshabilitar copia para evitar liberación doble en el Heap
    VectorDinamico(const VectorDinamico&) = delete;
    VectorDinamico& operator=(const VectorDinamico&) = delete;

    void agregar(int valor) {
        if (tamaño == capacidad) {
            redimensionar(capacidad * 2);
        }
        datos[tamaño++] = valor;
    }

    void redimensionar(size_t nuevaCapacidad) {
        int* nuevoBloque = new int[nuevaCapacidad];
        
        for (size_t i = 0; i < tamaño; ++i) {
            nuevoBloque[i] = datos[i];
        }

        if (!modoSilencioso) {
            std::cout << "  [HEAP REALLOC] Reasignación por límite de capacidad:\n"
                      << "                 Dir. Anterior: " << static_cast<void*>(datos) << " (Cap: " << capacidad << ")\n"
                      << "              -> Nueva Dir:     " << static_cast<void*>(nuevoBloque) << " (Cap: " << nuevaCapacidad << ")\n";
        }

        delete[] datos;
        datos = nuevoBloque;
        capacidad = nuevaCapacidad;
    }

    size_t getTamaño() const { return tamaño; }
    size_t getCapacidad() const { return capacidad; }
};