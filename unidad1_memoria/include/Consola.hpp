#pragma once
#include <cstddef>
#include <string>
#include <string_view>
#include <utility>
#include <vector>

/**
 * @file Consola.hpp
 * @brief Utilidades de presentación compartidas por todos los módulos:
 *        colores ANSI, medición de ancho visible, tablas y barras Unicode.
 *
 * Todo se construye con la biblioteca estándar y cadenas UTF-8; no se usa
 * ninguna dependencia externa (ncurses, fmt, etc.). Las funciones devuelven
 * std::string en lugar de imprimir directamente para poder componer el
 * resultado dentro de tablas o líneas más grandes.
 */

/// Colores de primer plano ANSI usados por el programa.
enum class Color { Rojo, Verde, Amarillo, Azul, Magenta, Cian, Gris };

/// Alineación del contenido de una columna de tabla.
enum class Alineacion { Izquierda, Derecha };

/**
 * @brief Indica si deben emitirse códigos de color ANSI.
 *
 * Se decide una sola vez (variable estática local): solo hay color si stdout
 * es una terminal interactiva (isatty), si la variable NO_COLOR no está
 * definida y si TERM no es "dumb". Así, redirigir la salida a un archivo o
 * a una tubería produce texto limpio sin secuencias de escape.
 */
bool coloresActivos();

/// @brief Envuelve el texto con el código ANSI del color (o lo devuelve tal cual si no hay color).
std::string colorear(std::string_view texto, Color color, bool negrita = false);

/**
 * @brief Calcula cuántas columnas ocupa un texto en la terminal.
 *
 * Es necesario porque std::setw cuenta bytes: en UTF-8 la "Ó" ocupa 2 bytes y
 * el "█" 3, y los códigos ANSI no ocupan columnas. Se cuentan solo los bytes
 * iniciales de cada punto de código y se omiten las secuencias ESC[...m.
 */
std::size_t anchoVisible(std::string_view texto);

/// @brief Completa con espacios hasta el ancho visible indicado.
std::string rellenar(std::string_view texto, std::size_t ancho,
                     Alineacion alineacion = Alineacion::Izquierda);

/// @brief Repite un fragmento (posiblemente multibyte) n veces.
std::string repetir(std::string_view fragmento, std::size_t veces);

/// @brief Representación hexadecimal de una dirección de memoria.
std::string formatearDireccion(const void* direccion);

/// @brief Número decimal con una cantidad fija de decimales.
std::string formatearDecimal(double valor, int decimales);

/**
 * @brief Convierte un número a texto con separador de miles (ej. 100000 -> "100,000").
 *
 * Permite que los mensajes reflejen siempre el valor real de las constantes
 * en lugar de un literal escrito a mano que podría quedar desactualizado.
 */
std::string formatearConMiles(std::size_t numero);

/**
 * @brief Imprime un encabezado de sección dentro de un marco doble (╔═╗).
 * @param titulo Texto de la sección; se ignoran espacios al inicio y al final.
 */
void imprimirEncabezado(std::string_view titulo, Color color = Color::Cian);

/**
 * @brief Barra de celdas de un arreglo: [█] ocupada, [░] libre.
 * @param ocupadas Celdas en uso (se acota a la capacidad).
 * @param capacidad Total de celdas reservadas.
 */
std::string barraCeldas(std::size_t ocupadas, std::size_t capacidad);

/**
 * @brief Barra horizontal proporcional a valor / maximo.
 *
 * Usa los bloques parciales Unicode (▏▎▍▌▋▊▉█) para tener una resolución de
 * 1/8 de columna; así dos tiempos parecidos no se ven idénticos.
 * El resultado siempre mide exactamente @p ancho columnas.
 */
std::string barraProporcional(double valor, double maximo, std::size_t ancho);

/**
 * @brief Dibuja una tabla con bordes Unicode (┌─┬─┐) y columnas autoajustadas.
 * @param encabezados Títulos; definen el número de columnas.
 * @param filas Celdas por fila; las faltantes se tratan como vacías.
 * @param alineaciones Alineación por columna (por defecto, a la izquierda).
 */
void imprimirTabla(const std::vector<std::string>& encabezados,
                   const std::vector<std::vector<std::string>>& filas,
                   const std::vector<Alineacion>& alineaciones = {});

/// Bloque de un panel: un título y pares (etiqueta, valor).
struct SeccionPanel {
    std::string titulo;
    Color color;
    std::vector<std::pair<std::string, std::string>> filas;
};

/// @brief Dibuja un panel vertical con secciones separadas por ├───┤.
void imprimirPanel(const std::vector<SeccionPanel>& secciones);
