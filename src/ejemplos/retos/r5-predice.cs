A();

void A()
{
    try
    {
        Console.WriteLine("A empieza");
        B();
        Console.WriteLine("A después de B");
    }
    catch (Exception e)
    {
        Console.WriteLine($"A atrapa: {e.Message}");
    }
    Console.WriteLine("A termina");
}

void B()
{
    try
    {
        C();
        Console.WriteLine("B después de C");
    }
    finally
    {
        Console.WriteLine("finally de B");
    }
}

void C() => throw new InvalidOperationException("falla en C");
