int a = 1, b = 2;
(a, b) = (b, a);              // intercambiar sin variable temporal
Console.WriteLine($"a = {a}, b = {b}");

var (nombre, _, ciudad) = ("Linus", 1969, "Helsinki");  // _ descarta el año
Console.WriteLine($"{nombre} nació en {ciudad}");

foreach (var (clave, valor) in new Dictionary<string, int> { ["uno"] = 1, ["dos"] = 2 })
    Console.WriteLine($"{clave} → {valor}");
