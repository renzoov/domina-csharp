await using (var c = new ConexionRemota())
{
    await c.EnviarAsync("hola");
}
Console.WriteLine("fin");

class ConexionRemota : IAsyncDisposable
{
    public async Task EnviarAsync(string m)
    {
        await Task.Delay(10);
        Console.WriteLine($"enviado: {m}");
    }

    public async ValueTask DisposeAsync()
    {
        await Task.Delay(10);           // p. ej., vaciar un búfer por la red
        Console.WriteLine("conexión cerrada sin bloquear");
    }
}
