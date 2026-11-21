#pragma once
#include <cstddef>

/**
 * @brief Arreglo redimensionable de enteros administrado manualmente en el Heap.
 *
 * Su propósito es didáctico: hacer visible cómo un contenedor dinámico reserva,
 * copia y libera bloques de memoria cuando se queda sin espacio, algo que
 * std::vector oculta al programador.
 *
 * Decisiones técnicas:
 *  - Crecimiento geométrico (x2): cada reasignación cuesta O(n), pero al
 *    duplicar la capacidad el costo amortizado de agregar() es O(1).
 *  - Copia prohibida: una copia superficial compartiría el mismo puntero y
 *    ambos destructores harían delete[] sobre él (doble liberación).
 *  - Movimiento permitido: transfiere la propiedad del bloque sin copiarlo,
 *    dejando el origen en un estado vacío y seguro de destruir.
 */
class VectorDinamico {
public:
    /// Capacidad máxima para la que se dibuja la barra de celdas [█][░] al reasignar.
    static constexpr std::size_t CAPACIDAD_MAX_BARRA = 16;

    /**
     * @brief Reserva el bloque inicial en el Heap.
     * @param capacidadInicial Elementos a reservar; si es 0 se usa 1, ya que una
     *        capacidad nula impediría crecer por duplicación (0 * 2 = 0).
     * @param silencioso Si es true, suprime los mensajes de diagnóstico
     *        (necesario en pruebas de rendimiento para no medir la E/S).
     * @throws std::bad_alloc si el sistema no puede reservar la memoria.
     */
    explicit VectorDinamico(std::size_t capacidadInicial = 4, bool silencioso = false);

    /// @brief Libera el bloque del Heap; garantiza la ausencia de fugas (RAII).
    ~VectorDinamico();

    VectorDinamico(const VectorDinamico&) = delete;
    VectorDinamico& operator=(const VectorDinamico&) = delete;

    VectorDinamico(VectorDinamico&& otro) noexcept;
    VectorDinamico& operator=(VectorDinamico&& otro) noexcept;

    /**
     * @brief Inserta un valor al final; duplica la capacidad si está lleno.
     * @throws std::length_error si duplicar la capacidad desbordaría size_t.
     */
    void agregar(int valor);

    /**
     * @brief Reserva un nuevo bloque, copia los elementos y libera el anterior.
     *
     * Primero se reserva y copia, y solo después se libera el bloque viejo: si
     * new lanza una excepción, el vector conserva intactos sus datos
     * (garantía fuerte de excepciones).
     *
     * @param nuevaCapacidad Debe ser >= tamaño actual para no perder datos.
     * @throws std::invalid_argument si nuevaCapacidad < tamaño actual.
     */
    void redimensionar(std::size_t nuevaCapacidad);

    /**
     * @brief Acceso de solo lectura con verificación de límites.
     * @throws std::out_of_range si indice >= tamaño.
     */
    int obtener(std::size_t indice) const;

    std::size_t getTamano() const noexcept { return tamano; }
    std::size_t getCapacidad() const noexcept { return capacidad; }

private:
    int* datos;
    std::size_t capacidad;
    std::size_t tamano;
    bool modoSilencioso;
};
