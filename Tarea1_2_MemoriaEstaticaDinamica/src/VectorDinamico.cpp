#pragma once
#include <iostream>
#include <chrono>
#include <stdexcept>

/**
 * @brief Clase que demuestra el comportamiento de memoria dinámica 
 * mediante un vector redimensionable implementado manualmente.
 */
class VectorDinamico {
private:
    int* datos;
    size_t capacidad;
    size_t tamaño;

public:
    // Constructor: Reserva memoria inicial en el Heap
    explicit VectorDinamico(size_t capacidadInicial = 4) 
        : capacidad(capacidadInicial), tamaño(0) {
        datos = new int[capacidad];
    }

    // Destructor: Libera la memoria en el Heap para evitar Memory Leaks
    ~VectorDinamico() {
        delete[] datos;
    }

    // Deshabilitar copia para mantener control estricto del Heap
    VectorDinamico(const VectorDinamico&) = delete;
    VectorDinamico& operator=(const VectorDinamico&) = delete;

    /**
     * @brief Agrega un elemento. Redimensiona en tiempo de ejecución si se llena.
     */
    void agregar(int valor) {
        if (tamaño == capacidad) {
            redimensionar(capacidad * 2);
        }
        datos[tamaño++] = valor;
    }

    /**
     * @brief Redimensiona el arreglo en el Heap creando un nuevo bloque de memoria
     * y transfiriendo los elementos existentes.
     */
    void redimensionar(size_t nuevaCapacidad) {
        int* nuevoBloque = new int[nuevaCapacidad];
        
        for (size_t i = 0; i < tamaño; ++i) {
            nuevoBloque[i] = datos[i];
        }

        delete[] datos; // Liberar el bloque de memoria anterior
        datos = nuevoBloque;
        capacidad = nuevaCapacidad;
    }

    size_t getTamaño() const { return tamaño; }
    size_t getCapacidad() const { return capacidad; }
};