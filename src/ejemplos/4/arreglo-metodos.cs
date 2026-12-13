int[] numeros = [42, 7, 19, 3, 25];

Array.Sort(numeros);
Console.WriteLine(string.Join(", ", numeros));

Console.WriteLine(Array.IndexOf(numeros, 19));
Console.WriteLine(Array.IndexOf(numeros, 100));

Array.Reverse(numeros);
Console.WriteLine(string.Join(", ", numeros));

int[] copia = (int[])numeros.Clone();
copia[0] = 0;
Console.WriteLine($"{numeros[0]} {copia[0]}");
