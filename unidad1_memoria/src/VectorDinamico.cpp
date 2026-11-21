#include "VectorDinamico.hpp"
#include "Consola.hpp"

#include <algorithm>
#include <iostream>
#include <limits>
#include <stdexcept>
#include <utility>

VectorDinamico::VectorDinamico(std::size_t capacidadInicial, bool silencioso)
    : datos(nullptr),
      capacidad(std::max<std::size_t>(capacidadInicial, 1)),
      tamano(0),
      modoSilencioso(silencioso) {
    datos = new int[capacidad];
    if (!modoSilencioso) {
        std::cout << "  " << colorear("[HEAP INIT]", Color::Magenta, true) << " Vector creado en dirección Heap: " << static_cast<void*>(datos)
                  << " | Capacidad inicial: " << capacidad << "\n";
    }
}

VectorDinamico::~VectorDinamico() {
    // Un objeto del que se movieron los datos no posee memoria: no hay nada que reportar.
    if (!modoSilencioso && datos != nullptr) {
        std::cout << "  " << colorear("[HEAP FREE]", Color::Magenta, true) << " Memoria liberada en dirección: " << static_cast<void*>(datos) << "\n";
    }
    delete[] datos;  // delete[] sobre nullptr es seguro por definición del estándar.
}

VectorDinamico::VectorDinamico(VectorDinamico&& otro) noexcept
    : datos(std::exchange(otro.datos, nullptr)),
      capacidad(std::exchange(otro.capacidad, 0)),
      tamano(std::exchange(otro.tamano, 0)),
      modoSilencioso(otro.modoSilencioso) {}

VectorDinamico& VectorDinamico::operator=(VectorDinamico&& otro) noexcept {
    if (this != &otro) {
        delete[] datos;
        datos = std::exchange(otro.datos, nullptr);
        capacidad = std::exchange(otro.capacidad, 0);
        tamano = std::exchange(otro.tamano, 0);
        modoSilencioso = otro.modoSilencioso;
    }
    return *this;
}

void VectorDinamico::agregar(int valor) {
    if (tamano == capacidad) {
        if (capacidad > std::numeric_limits<std::size_t>::max() / 2) {
            throw std::length_error("VectorDinamico: la capacidad excede el límite de size_t");
        }
        // max(...,1) cubre el caso de un vector vaciado por movimiento (capacidad 0).
        redimensionar(std::max<std::size_t>(capacidad * 2, 1));
    }
    datos[tamano++] = valor;
}

void VectorDinamico::redimensionar(std::size_t nuevaCapacidad) {
    if (nuevaCapacidad < tamano) {
        throw std::invalid_argument("VectorDinamico: la nueva capacidad es menor que el tamaño actual");
    }
    nuevaCapacidad = std::max<std::size_t>(nuevaCapacidad, 1);

    int* nuevoBloque = new int[nuevaCapacidad];
    std::copy(datos, datos + tamano, nuevoBloque);

    if (!modoSilencioso) {
        std::cout << "  " << colorear("[HEAP REALLOC]", Color::Magenta, true) << " Reasignación por límite de capacidad:\n"
                  << "                 Dir. Anterior: " << static_cast<void*>(datos) << " (Cap: " << capacidad << ")\n"
                  << "              -> Nueva Dir:     " << colorear(formatearDireccion(nuevoBloque), Color::Cian, true)
                  << " (Cap: " << nuevaCapacidad << ")\n";
        // Por encima de CAPACIDAD_MAX_BARRA la barra ya no cabe legiblemente en una línea.
        if (nuevaCapacidad <= CAPACIDAD_MAX_BARRA) {
            std::cout << "                 Ocupación:     " << barraCeldas(tamano, nuevaCapacidad)
                      << "  " << tamano << "/" << nuevaCapacidad << "\n";
        }
    }

    delete[] datos;
    datos = nuevoBloque;
    capacidad = nuevaCapacidad;
}

int VectorDinamico::obtener(std::size_t indice) const {
    if (indice >= tamano) {
        throw std::out_of_range("VectorDinamico: índice fuera de rango");
    }
    return datos[indice];
}
