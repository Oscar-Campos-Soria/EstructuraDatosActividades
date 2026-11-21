#pragma once
#include <string>

/**
 * @brief Entidad de prueba cuyo constructor y destructor anuncian su ciclo de vida.
 *
 * Imprimir la dirección de @c this en el constructor permite comparar en
 * consola el rango de direcciones del Stack frente al del Heap, y el mensaje
 * del destructor muestra el momento exacto en que se libera cada objeto.
 */
class Persona {
public:
    /**
     * @param nombre Identificador mostrado en los mensajes.
     * @param edad   Debe ser no negativa.
     * @throws std::invalid_argument si edad < 0.
     */
    Persona(std::string nombre, int edad);
    ~Persona();

    void mostrarDatos() const;

private:
    std::string nombre;
    int edad;
};

/**
 * @brief Sección 1: crea objetos en Stack, Heap manual y Heap con unique_ptr.
 *
 * Contrasta tres modelos de propiedad de memoria:
 *  - Stack: destrucción automática al salir del ámbito.
 *  - Heap con puntero crudo: requiere delete explícito (riesgo de fuga).
 *  - Heap con std::unique_ptr: liberación automática gracias a RAII.
 */
void demostrarGestionMemoria();
