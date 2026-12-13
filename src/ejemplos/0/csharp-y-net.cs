// El lenguaje es C#; las piezas que usa vienen de .NET.
string texto = "C# + .NET";            // string: un tipo de .NET (System.String)
int letras = texto.Length;             // Length: una propiedad de ese tipo
DateOnly lanzamiento = new(2002, 2, 13);

Console.WriteLine($"{texto} tiene {letras} caracteres.");
Console.WriteLine($"C# 1.0 salió con .NET Framework 1.0 el {lanzamiento:dd/MM/yyyy}.");
Console.WriteLine($"Han pasado {2026 - lanzamiento.Year} años.");
