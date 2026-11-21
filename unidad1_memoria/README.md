# Práctica de Programación: Memoria Estática vs. Memoria Dinámica
**Materia:** Estructura de Datos - Unidad 1  
**Entorno:** Fedora Linux (Niri WM) | GCC 14+ (C++20) | Valgrind 3.27+

## Descripción del Proyecto
Este proyecto demuestra las diferencias fundamentales en la gestión de memoria RAM, ciclo de vida de objetos y rendimiento entre la memoria **Stack** (estática/automática) y **Heap** (dinámica):
1. **Vector Dinámico Redimensionable:** Implementación manual en el Heap con reasignación en tiempo de ejecución.
2. **Gestión de Objetos:** Demostración de objetos en Stack, Heap manual (`new`/`delete`) y Smart Pointers (`std::unique_ptr` bajo RAII).
3. **Métricas de Rendimiento:** Comparativa de velocidad en inserción masiva ($100,000$ elementos).

## Estructura del Código
```text
unidad1_memoria/
├── Makefile
├── include/
│   ├── Consola.hpp          # Utilidades de impresión (encabezados, formato de números)
│   ├── VectorDinamico.hpp   # Declaración del arreglo redimensionable en Heap
│   └── GestionMemoria.hpp   # Declaración de Persona y demostración Stack vs Heap
└── src/
    ├── Consola.cpp
    ├── VectorDinamico.cpp   # Reserva, crecimiento x2, movimiento y liberación
    ├── GestionMemoria.cpp   # Objetos en Stack, Heap manual y std::unique_ptr
    └── main.cpp             # Punto de entrada y comparativa de rendimiento
```

## Compilación y ejecución
```bash
make            # compila en build/ y genera ./programa_memoria
make run        # compila y ejecuta
make valgrind   # verifica que no existan fugas de memoria
make clean      # elimina artefactos de compilación
```
