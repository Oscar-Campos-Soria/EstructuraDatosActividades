using System.Text;
using Tarea2_2_CatalogoRecursivo.UI;

// Bloques Unicode (█, ▀, ┃) y símbolos (µ, →, ✔) requieren UTF-8.
Console.OutputEncoding = Encoding.UTF8;

var aplicacion = new AplicacionTui();

if (args.Contains("--benchmark"))
    aplicacion.EjecutarSuite();      // Suite de benchmarking sin menú.
else if (args.Contains("--demo"))
    aplicacion.EjecutarDemo();       // Demostración no interactiva.
else
    aplicacion.Ejecutar();           // TUI interactiva.
