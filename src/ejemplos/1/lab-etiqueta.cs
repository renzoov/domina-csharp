string nombre = "café de olla";
decimal precio = 85.5m;
// Escribe: CAFÉ DE OLLA · $85.50
Console.WriteLine($"{nombre.ToUpper()} · ${precio:F2}");
