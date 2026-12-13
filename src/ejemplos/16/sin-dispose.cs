var c = new Conexion();
c.Consultar();
c.Dispose();
c.Consultar();

class Conexion : IDisposable
{
    private bool liberada;

    public void Consultar()
    {
        ObjectDisposedException.ThrowIf(liberada, this);
        Console.WriteLine("consultando");
    }

    public void Dispose()
    {
        if (liberada) return;          // Dispose debe poder llamarse varias veces
        liberada = true;
        Console.WriteLine("cerrada");
    }
}
