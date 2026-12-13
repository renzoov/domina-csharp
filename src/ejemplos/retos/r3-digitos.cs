Console.WriteLine(SumaDigitos(2026));
Console.WriteLine(SumaDigitos(7));
Console.WriteLine(SumaDigitos(99999));

// Recursiva: la suma de los dígitos de n es su último dígito (n % 10)
// más la suma de los dígitos del resto (n / 10). Con n < 10, es n.
int SumaDigitos(int n)
{
    if (n < 10) return n;
    return n % 10 + SumaDigitos(n / 10);
}
