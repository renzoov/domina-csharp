Queue<int> cola = new([1, 2, 3]);
Stack<int> pila = new([1, 2, 3]);
Console.WriteLine($"{cola.Dequeue()} {pila.Pop()}");

int[] numeros = [10, 20, 30, 40, 50];
Console.WriteLine(string.Join(" ", numeros[1..^1]));

HashSet<char> letras = [.. "banana"];
Console.WriteLine(letras.Count);
