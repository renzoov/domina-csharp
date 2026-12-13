string[] lenguajes = ["C#", "F#", "Visual Basic"];

foreach (string l in lenguajes)
    Console.WriteLine($"{l} corre en .NET");

int suma = 0;
foreach (char c in "2026")
    suma += c - '0';
Console.WriteLine($"Suma de dígitos: {suma}");
