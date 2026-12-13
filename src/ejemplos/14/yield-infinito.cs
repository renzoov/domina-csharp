foreach (long f in Fibonacci())
{
    if (f > 100) break;
    Console.Write($"{f} ");
}
Console.WriteLine();

Console.WriteLine(string.Join(", ", Fibonacci().Skip(10).Take(3)));

IEnumerable<long> Fibonacci()
{
    long a = 0, b = 1;
    while (true)               // infinita: solo calcula lo que se pide
    {
        yield return a;
        (a, b) = (b, a + b);
    }
}
