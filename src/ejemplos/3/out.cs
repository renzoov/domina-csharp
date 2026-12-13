if (Dividir(17, 5, out int cociente, out int resto))
    Console.WriteLine($"17 = 5 × {cociente} + {resto}");

if (!Dividir(3, 0, out _, out _))
    Console.WriteLine("No se puede dividir por cero");

bool Dividir(int a, int b, out int c, out int r)
{
    if (b == 0)
    {
        c = 0;
        r = 0;
        return false;
    }
    c = a / b;
    r = a % b;
    return true;
}
