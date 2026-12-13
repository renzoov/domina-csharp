List<int> numeros = [5, 12, 8, 21, 3, 16];

Console.WriteLine(numeros.Find(n => n > 10));
Console.WriteLine(string.Join(", ", numeros.FindAll(n => n % 2 == 0)));
Console.WriteLine(numeros.Exists(n => n > 20));

numeros.RemoveAll(n => n < 6);
numeros.Sort();
Console.WriteLine(string.Join(", ", numeros));
