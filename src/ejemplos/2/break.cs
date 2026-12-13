int[] numeros = [3, 8, 12, 5, 20, 7];

foreach (int n in numeros)
{
    if (n > 10)
    {
        Console.WriteLine($"Primer número mayor que 10: {n}");
        break;
    }
    Console.WriteLine($"{n} no");
}
