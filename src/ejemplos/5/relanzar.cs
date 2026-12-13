try
{
    Procesar();
}
catch (Exception e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine($"Causa: {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
}

void Procesar()
{
    try
    {
        int.Parse("doce");
    }
    catch (FormatException e)
    {
        Console.WriteLine("Registro el error y lo dejo seguir");
        throw new InvalidOperationException("No se pudo procesar el pedido", e);
    }
}
