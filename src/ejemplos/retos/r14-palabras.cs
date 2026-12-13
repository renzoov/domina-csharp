string texto = "el perro y el gato y el loro Perro gato El";

// Las 3 palabras más frecuentes, con su cantidad
var top = texto.ToLower()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .CountBy(p => p)
    .OrderByDescending(x => x.Value)
    .ThenBy(x => x.Key)
    .Take(3);

foreach (var (palabra, veces) in top)
    Console.WriteLine($"{palabra}: {veces}");
