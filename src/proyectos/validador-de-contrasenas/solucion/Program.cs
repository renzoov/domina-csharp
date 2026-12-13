string[] claves = ["hola123", "abcdefgh", "Segura2026"];
foreach (var clave in claves)
    Console.WriteLine($"{clave} → {Validador.Explicar(clave)}");
try { Validador.Exigir("abc"); }
catch (ClaveInvalidaException ex) { Console.WriteLine($"Exigir(\"abc\") → {ex.GetType().Name}: {ex.Motivos.Count} motivos"); }
