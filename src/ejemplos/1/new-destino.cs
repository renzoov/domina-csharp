List<int> numeros = new();          // new() sin repetir el tipo
DateOnly fecha = new(2026, 11, 10);
numeros.Add(fecha.Day);
numeros.Add(fecha.Month);
Console.WriteLine(string.Join(" / ", numeros));
