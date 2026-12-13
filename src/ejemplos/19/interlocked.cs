int contador = 0;
long maximo = 0;

Parallel.For(0, 400_000, i =>
{
    Interlocked.Increment(ref contador);
    long actual;
    do { actual = Interlocked.Read(ref maximo); }
    while (i > actual && Interlocked.CompareExchange(ref maximo, i, actual) != actual);
});

Console.WriteLine($"Contador: {contador}");
Console.WriteLine($"Máximo: {maximo}");
