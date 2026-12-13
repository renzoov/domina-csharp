Probar(10, 2);
Probar(10, 0);

void Probar(int a, int b)
{
    Console.WriteLine($"Abro el recurso para {a} / {b}");
    try
    {
        Console.WriteLine($"Resultado: {a / b}");
    }
    catch (DivideByZeroException e)
    {
        Console.WriteLine($"Error: {e.Message}");
    }
    finally
    {
        Console.WriteLine("Cierro el recurso");
    }
}
