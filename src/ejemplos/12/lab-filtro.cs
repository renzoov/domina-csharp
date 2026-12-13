Producto[] productos = [new("Teclado", 45m, true), new("Monitor", 320m, false), new("Ratón", 18m, true), new("Parlante", 60m, true)];

// Completa los tres filtros con lambdas.
Func<Producto, bool> baratos = p => p.Precio < 50m;          // precio menor a 50
Func<Producto, bool> enStock = p => p.Stock;          // con stock
Func<Producto, bool> ambos = p => baratos(p) && enStock(p);            // baratos y en stock, usando los dos anteriores

Console.WriteLine(string.Join(", ", Filtrar(productos, baratos)));
Console.WriteLine(string.Join(", ", Filtrar(productos, enStock)));
Console.WriteLine(string.Join(", ", Filtrar(productos, ambos)));

IEnumerable<string> Filtrar(Producto[] xs, Func<Producto, bool> condicion)
{
    foreach (var p in xs)
        if (condicion(p)) yield return p.Nombre;
}

record Producto(string Nombre, decimal Precio, bool Stock);
