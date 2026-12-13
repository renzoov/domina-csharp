List<Figura> figuras = [new Circulo(5), new Rectangulo(4, 3), new Triangulo(3, 4, 5)];
foreach (var f in figuras) Console.WriteLine(f.Describir());
Console.WriteLine($"Área total: {Figuras.AreaTotal(figuras):0.00}");
figuras.Sort();
Console.WriteLine($"De menor a mayor: {string.Join(", ", figuras.Select(f => f.Nombre))}");
