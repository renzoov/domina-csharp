string[] productos = ["Café", "Pan", "Mermelada"];
decimal[] precios = [45.5m, 12m, 68.25m];

Console.WriteLine($"{"Producto",-12}{"Precio",10}");
Console.WriteLine(new string('-', 22));
for (int i = 0; i < productos.Length; i++)
    Console.WriteLine($"{productos[i],-12}{precios[i],10:F2}");
Console.WriteLine(new string('-', 22));
Console.WriteLine($"{"Total",-12}{precios.Sum(),10:F2}");
