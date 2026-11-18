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
├── include/
│   ├── VectorDinamico.hpp   # Implementación de arreglo redimensionable en Heap
│   └── GestionMemoria.hpp   # Demostración de Stack vs Heap y Smart Pointers
└── src/
    └── main.cpp             # Punto de entrada y suite de pruebas de rendimiento