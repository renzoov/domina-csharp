// Aquí pruebas tus métodos a mano con «Ejecutar ▶». Las pruebas de cada paso revisan Reglas.cs y Validador.cs.
string[] claves = ["hola123", "abcdefgh", "Segura2026"];

foreach (var clave in claves)
    Console.WriteLine($"{clave}: {Reglas.LargoMinimo(clave) ?? "largo correcto"}");
