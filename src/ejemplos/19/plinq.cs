var numeros = Enumerable.Range(1, 2_000_000);

long suma = numeros.AsParallel()
    .Where(n => n % 3 == 0)
    .Select(n => (long)n * n)
    .Sum();
Console.WriteLine($"Suma de cuadrados de múltiplos de 3: {suma}");

var primeros = numeros.AsParallel()
    .AsOrdered()                  // sin esto, el orden no está garantizado
    .Where(n => n % 7 == 0)
    .Take(5);
Console.WriteLine(string.Join(", ", primeros));
