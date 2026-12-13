foreach (int n in Pares(10))
    Console.Write($"{n} ");
Console.WriteLine();

foreach (string paso in Pasos())
    Console.WriteLine($"recibí: {paso}");

IEnumerable<int> Pares(int hasta)
{
    for (int i = 0; i <= hasta; i += 2)
        yield return i;
}

IEnumerable<string> Pasos()
{
    Console.WriteLine("  (empieza)");
    yield return "uno";
    Console.WriteLine("  (sigue)");
    yield return "dos";
    Console.WriteLine("  (termina)");
}
