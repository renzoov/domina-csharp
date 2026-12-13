var pares = Numeros().Where(n => n % 2 == 0).Take(2);
Console.WriteLine("listo");
foreach (int p in pares)
    Console.WriteLine($"par: {p}");

IEnumerable<int> Numeros()
{
    for (int i = 1; i <= 6; i++)
    {
        Console.WriteLine($"genero {i}");
        yield return i;
    }
}
