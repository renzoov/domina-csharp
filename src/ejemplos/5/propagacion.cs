try
{
    Nivel1();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Atrapada en el nivel superior: {e.Message}");
}

void Nivel1()
{
    Console.WriteLine("Entro a Nivel1");
    Nivel2();
    Console.WriteLine("Esto no se ejecuta");
}

void Nivel2()
{
    Console.WriteLine("Entro a Nivel2");
    throw new InvalidOperationException("algo salió mal en Nivel2");
}
