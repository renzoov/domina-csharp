Task todas = Task.WhenAll(Fallar("A", 50), Fallar("B", 100), Task.Delay(10));
try
{
    await todas;
}
catch (Exception e)
{
    Console.WriteLine($"await lanza solo la primera: {e.Message}");
    Console.WriteLine($"Todas están en la tarea: {string.Join(", ", todas.Exception!.InnerExceptions.Select(x => x.Message))}");
}

static async Task Fallar(string nombre, int ms)
{
    await Task.Delay(ms);
    throw new InvalidOperationException($"falló {nombre}");
}
