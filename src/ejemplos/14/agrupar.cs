Venta[] ventas =
[
    new("Lima", "Café", 120m), new("Cusco", "Café", 80m), new("Lima", "Té", 45m),
    new("Arequipa", "Café", 60m), new("Cusco", "Chocolate", 150m), new("Lima", "Chocolate", 90m),
];

foreach (var g in ventas.GroupBy(v => v.Ciudad))
    Console.WriteLine($"{g.Key}: S/ {g.Sum(v => v.Monto)} (ventas: {g.Count()})");

Console.WriteLine("--");
Console.WriteLine($"Total: {ventas.Sum(v => v.Monto)}");
Console.WriteLine($"Promedio: {ventas.Average(v => v.Monto):F2}");
Console.WriteLine($"Mayor: {ventas.MaxBy(v => v.Monto)!.Producto}");
Console.WriteLine($"¿Alguna de más de 100? {ventas.Any(v => v.Monto > 100)}");
Console.WriteLine($"¿Todas de más de 40? {ventas.All(v => v.Monto > 40)}");

Console.WriteLine("--");
foreach (var (producto, total) in ventas.CountBy(v => v.Producto))
    Console.WriteLine($"{producto}: {total}");

record Venta(string Ciudad, string Producto, decimal Monto);
