string producto = "Teclado";
decimal precio = 349.5m;
int stock = 7;
double avance = 0.4567;

Console.WriteLine($"{producto} cuesta {precio:F2} y quedan {stock}.");
Console.WriteLine($"Avance: {avance:P1}");
Console.WriteLine($"[{producto,10}]");
Console.WriteLine($"[{producto,-10}]");
Console.WriteLine($"En una semana: {stock * 7} unidades");
