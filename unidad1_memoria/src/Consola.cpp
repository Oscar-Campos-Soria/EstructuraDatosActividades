#include "Consola.hpp"

#include <algorithm>
#include <array>
#include <cmath>
#include <cstdlib>
#include <iomanip>
#include <iostream>
#include <sstream>

#include <unistd.h>  // isatty, STDOUT_FILENO (POSIX)

namespace {

/// Suficiente para el título más largo del programa: todos los marcos quedan del mismo ancho.
constexpr std::size_t ANCHO_MINIMO_ENCABEZADO = 60;

bool detectarSoporteColor() {
    if (std::getenv("NO_COLOR") != nullptr) {
        return false;
    }
    const char* terminal = std::getenv("TERM");
    if (terminal != nullptr && std::string_view(terminal) == "dumb") {
        return false;
    }
    return isatty(STDOUT_FILENO) != 0;
}

std::string_view codigoAnsi(Color color) {
    switch (color) {
        case Color::Rojo:     return "31";
        case Color::Verde:    return "32";
        case Color::Amarillo: return "33";
        case Color::Azul:     return "34";
        case Color::Magenta:  return "35";
        case Color::Cian:     return "36";
        case Color::Gris:     return "90";
    }
    return "0";
}

std::string_view recortarEspacios(std::string_view texto) {
    const auto inicio = texto.find_first_not_of(' ');
    if (inicio == std::string_view::npos) {
        return {};
    }
    const auto fin = texto.find_last_not_of(' ');
    return texto.substr(inicio, fin - inicio + 1);
}

/// Línea horizontal de tabla: izquierda + (─ x ancho) + unión + ... + derecha.
std::string lineaTabla(const std::vector<std::size_t>& anchos, std::string_view izquierda,
                       std::string_view union_, std::string_view derecha) {
    std::string linea = "  ";
    linea += izquierda;
    for (std::size_t c = 0; c < anchos.size(); ++c) {
        if (c > 0) {
            linea += union_;
        }
        linea += repetir("─", anchos[c] + 2);
    }
    linea += derecha;
    return linea;
}

}  // namespace

bool coloresActivos() {
    static const bool activos = detectarSoporteColor();
    return activos;
}

std::string colorear(std::string_view texto, Color color, bool negrita) {
    if (!coloresActivos()) {
        return std::string(texto);
    }
    std::string resultado = "\x1b[";
    if (negrita) {
        resultado += "1;";
    }
    resultado += codigoAnsi(color);
    resultado += 'm';
    resultado += texto;
    resultado += "\x1b[0m";
    return resultado;
}

std::size_t anchoVisible(std::string_view texto) {
    std::size_t ancho = 0;
    for (std::size_t i = 0; i < texto.size(); ++i) {
        const auto byte = static_cast<unsigned char>(texto[i]);
        if (byte == 0x1b && i + 1 < texto.size() && texto[i + 1] == '[') {
            i += 2;
            while (i < texto.size() && texto[i] != 'm') {
                ++i;
            }
            continue;
        }
        // Los bytes de continuación UTF-8 tienen la forma 10xxxxxx.
        if ((byte & 0xC0) != 0x80) {
            ++ancho;
        }
    }
    return ancho;
}

std::string rellenar(std::string_view texto, std::size_t ancho, Alineacion alineacion) {
    const std::size_t actual = anchoVisible(texto);
    const std::string espacios(actual < ancho ? ancho - actual : 0, ' ');
    return alineacion == Alineacion::Izquierda ? std::string(texto) + espacios
                                               : espacios + std::string(texto);
}

std::string repetir(std::string_view fragmento, std::size_t veces) {
    std::string resultado;
    resultado.reserve(fragmento.size() * veces);
    for (std::size_t i = 0; i < veces; ++i) {
        resultado += fragmento;
    }
    return resultado;
}

std::string formatearDireccion(const void* direccion) {
    std::ostringstream flujo;
    flujo << direccion;
    return flujo.str();
}

std::string formatearDecimal(double valor, int decimales) {
    std::ostringstream flujo;
    flujo << std::fixed << std::setprecision(std::max(decimales, 0)) << valor;
    return flujo.str();
}

std::string formatearConMiles(std::size_t numero) {
    const std::string digitos = std::to_string(numero);
    std::string resultado;
    resultado.reserve(digitos.size() + digitos.size() / 3);

    // Se inserta una coma cada vez que los dígitos restantes son múltiplo de 3.
    for (std::size_t i = 0; i < digitos.size(); ++i) {
        if (i > 0 && (digitos.size() - i) % 3 == 0) {
            resultado += ',';
        }
        resultado += digitos[i];
    }
    return resultado;
}

void imprimirEncabezado(std::string_view titulo, Color color) {
    const std::string_view texto = recortarEspacios(titulo);
    const std::size_t ancho = std::max(ANCHO_MINIMO_ENCABEZADO, anchoVisible(texto) + 4);

    std::cout << '\n'
              << colorear("╔" + repetir("═", ancho) + "╗", color) << '\n'
              << colorear("║", color) << rellenar("  " + colorear(texto, color, true), ancho)
              << colorear("║", color) << '\n'
              << colorear("╚" + repetir("═", ancho) + "╝", color) << '\n';
}

std::string barraCeldas(std::size_t ocupadas, std::size_t capacidad) {
    ocupadas = std::min(ocupadas, capacidad);
    // Se colorea cada tramo completo de una vez para emitir menos secuencias ANSI.
    return colorear(repetir("[█]", ocupadas), Color::Verde) +
           colorear(repetir("[░]", capacidad - ocupadas), Color::Gris);
}

std::string barraProporcional(double valor, double maximo, std::size_t ancho) {
    static constexpr std::array<std::string_view, 8> BLOQUES_PARCIALES = {
        "", "▏", "▎", "▍", "▌", "▋", "▊", "▉"};

    if (!(maximo > 0.0) || !(valor > 0.0)) {  // También descarta NaN.
        return std::string(ancho, ' ');
    }
    const double fraccion = std::min(valor / maximo, 1.0);
    auto octavos = static_cast<std::size_t>(std::lround(fraccion * static_cast<double>(ancho) * 8.0));
    octavos = std::max<std::size_t>(octavos, 1);  // Un valor positivo nunca se dibuja vacío.

    std::string barra = repetir("█", octavos / 8);
    barra += BLOQUES_PARCIALES[octavos % 8];
    return rellenar(barra, ancho);
}

void imprimirTabla(const std::vector<std::string>& encabezados,
                   const std::vector<std::vector<std::string>>& filas,
                   const std::vector<Alineacion>& alineaciones) {
    const std::size_t columnas = encabezados.size();
    if (columnas == 0) {
        return;
    }

    auto celda = [](const std::vector<std::string>& fila, std::size_t c) -> std::string_view {
        return c < fila.size() ? std::string_view(fila[c]) : std::string_view();
    };
    auto alineacion = [&](std::size_t c) {
        return c < alineaciones.size() ? alineaciones[c] : Alineacion::Izquierda;
    };

    std::vector<std::size_t> anchos(columnas);
    for (std::size_t c = 0; c < columnas; ++c) {
        anchos[c] = anchoVisible(encabezados[c]);
        for (const auto& fila : filas) {
            anchos[c] = std::max(anchos[c], anchoVisible(celda(fila, c)));
        }
    }

    auto imprimirFila = [&](const std::vector<std::string>& fila, bool esEncabezado) {
        std::cout << "  │";
        for (std::size_t c = 0; c < columnas; ++c) {
            const std::string contenido =
                esEncabezado ? colorear(celda(fila, c), Color::Cian, true) : std::string(celda(fila, c));
            std::cout << ' ' << rellenar(contenido, anchos[c], alineacion(c)) << " │";
        }
        std::cout << '\n';
    };

    std::cout << lineaTabla(anchos, "┌", "┬", "┐") << '\n';
    imprimirFila(encabezados, true);
    std::cout << lineaTabla(anchos, "├", "┼", "┤") << '\n';
    for (const auto& fila : filas) {
        imprimirFila(fila, false);
    }
    std::cout << lineaTabla(anchos, "└", "┴", "┘") << '\n';
}

void imprimirPanel(const std::vector<SeccionPanel>& secciones) {
    if (secciones.empty()) {
        return;
    }

    std::size_t anchoEtiqueta = 0;
    for (const auto& seccion : secciones) {
        for (const auto& [etiqueta, valor] : seccion.filas) {
            anchoEtiqueta = std::max(anchoEtiqueta, anchoVisible(etiqueta));
        }
    }
    auto formatearFila = [&](const std::pair<std::string, std::string>& fila) {
        return "   " + rellenar(fila.first, anchoEtiqueta) + "   " + fila.second;
    };

    std::size_t anchoInterior = 0;
    for (const auto& seccion : secciones) {
        anchoInterior = std::max(anchoInterior, anchoVisible(seccion.titulo));
        for (const auto& fila : seccion.filas) {
            anchoInterior = std::max(anchoInterior, anchoVisible(formatearFila(fila)));
        }
    }

    const std::string relleno = repetir("─", anchoInterior + 2);
    std::cout << "  ┌" << relleno << "┐\n";
    for (std::size_t i = 0; i < secciones.size(); ++i) {
        if (i > 0) {
            std::cout << "  ├" << relleno << "┤\n";
        }
        const auto& seccion = secciones[i];
        std::cout << "  │ " << rellenar(colorear(seccion.titulo, seccion.color, true), anchoInterior) << " │\n";
        for (const auto& fila : seccion.filas) {
            std::cout << "  │ " << rellenar(formatearFila(fila), anchoInterior) << " │\n";
        }
    }
    std::cout << "  └" << relleno << "┘\n";
}
