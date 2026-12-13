int vidas = 3;               // declarar y dar un valor inicial
string jugador = "Ada";
Console.WriteLine($"{jugador} tiene {vidas} vidas.");

vidas = vidas - 1;           // asignar un valor nuevo: el anterior se pierde
Console.WriteLine($"Perdió una. Le quedan {vidas}.");

vidas = 10;
Console.WriteLine($"Bonus: ahora tiene {vidas}.");
