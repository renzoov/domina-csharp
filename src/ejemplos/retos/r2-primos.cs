// Escribe los números primos entre 2 y 50, separados por espacios, en una línea.
// Un primo solo se divide (sin resto) por 1 y por sí mismo.
for (int n = 2; n <= 50; n++)
{
    bool primo = true;
    for (int d = 2; d * d <= n; d++)
    {
        if (n % d == 0)
        {
            primo = false;
            break;
        }
    }
    if (primo) Console.Write($"{n} ");
}
Console.WriteLine();
