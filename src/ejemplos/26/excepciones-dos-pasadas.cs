try
{
    Nivel1();
}
catch (Exception e) when (Registrar($"filtro externo ve: {e.Message}"))
{
    Console.WriteLine("catch externo");
}

static void Nivel1()
{
    try
    {
        Nivel2();
    }
    finally
    {
        Console.WriteLine("finally de Nivel1");
    }
}

static void Nivel2()
{
    try
    {
        throw new InvalidOperationException("¡error!");
    }
    finally
    {
        Console.WriteLine("finally de Nivel2");
    }
}

static bool Registrar(string m)
{
    Console.WriteLine(m);
    return true;
}
