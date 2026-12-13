string[] letras = ["a", "b", "c", "d", "e"];

Console.WriteLine(letras[^1]);      // el último
Console.WriteLine(letras[^2]);      // el penúltimo

Console.WriteLine(string.Join("", letras[1..4]));   // del 1 al 3
Console.WriteLine(string.Join("", letras[..2]));    // los dos primeros
Console.WriteLine(string.Join("", letras[^2..]));   // los dos últimos

string palabra = "transistor";
Console.WriteLine(palabra[..5]);
Console.WriteLine(palabra[^4..]);

Index ultimo = ^1;
Range medio = 2..^2;
Console.WriteLine($"{letras[ultimo]} {string.Join("", letras[medio])}");
