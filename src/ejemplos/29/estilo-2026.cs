List<Producto> productos = [new("Teclado", 45m), new("Monitor", 320m), new("Ratón", 18m)];

foreach (var p in productos.Where(p => p.Precio > 40m))
    Console.WriteLine($"{p.Nombre}: {p.Precio:F2}");

record Producto(string Nombre, decimal Precio);
