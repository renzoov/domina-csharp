try
{
    using var c = new Conexion();
    Console.WriteLine("trabajando…");
    throw new InvalidOperationException("algo falló");
}
catch (Exception e)
{
    Console.WriteLine($"capturado: {e.Message}");
}

class Conexion : IDisposable
{
    public void Dispose() => Console.WriteLine("Dispose se llamó igual");
}
