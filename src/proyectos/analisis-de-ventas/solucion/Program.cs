Console.WriteLine($"Unidades vendidas en marzo: {Analisis.Unidades(Datos.Ventas, 3)}");
Console.WriteLine("Ventas por mes:");
foreach (var (mes, total) in Analisis.PorMes(Datos.Ventas, Datos.Productos))
    Console.WriteLine($"  {mes}: {total:0.00}");
var mejores = Analisis.MejoresClientes(Datos.Ventas, Datos.Productos, Datos.Clientes, 2);
Console.WriteLine($"Mejores clientes: {string.Join(", ", mejores.Select(m => $"{m.Nombre} ({m.Total:0.00})"))}");
Console.WriteLine($"Nadie compra: {string.Join(", ", Analisis.SinVentas(Datos.Ventas, Datos.Productos))}");
