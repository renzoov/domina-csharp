decimal precio = 19.99m;
int cantidad = 3;
decimal total = precio * cantidad;
decimal conIva = total * 1.16m;

Console.WriteLine($"Total: {total}");
Console.WriteLine($"Con IVA: {conIva}");
Console.WriteLine($"Redondeado: {Math.Round(conIva, 2)}");
Console.WriteLine($"Como moneda: {conIva:C}");
