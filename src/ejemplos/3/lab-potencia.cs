Console.WriteLine(Potencia(2, 10));
Console.WriteLine(Potencia(3, 4));
Console.WriteLine(Potencia(7, 0));

// Potencia(b, e) = b × b × … × b (e veces). Hazla recursiva:
// Potencia(b, 0) = 1 y Potencia(b, e) = b × Potencia(b, e - 1).
long Potencia(long b, int e)
{
    if (e == 0) return 1;
    return b * Potencia(b, e - 1);
}
