using (var r = new Registro("app.log"))
    r.Escribir("hola");

class Registro : IDisposable
{
    private StreamWriter? escritor;     // recurso administrado que también es IDisposable
    private bool liberado;

    public Registro(string archivo)
    {
        escritor = new StreamWriter(new MemoryStream());
        Console.WriteLine($"abierto {archivo}");
    }

    public void Escribir(string linea)
    {
        ObjectDisposedException.ThrowIf(liberado, this);
        escritor!.WriteLine(linea);
        Console.WriteLine($"escrito: {linea}");
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (liberado) return;
        if (disposing)
        {
            escritor?.Dispose();          // liberar lo administrado solo si viene de Dispose()
            escritor = null;
            Console.WriteLine("escritor liberado");
        }
        liberado = true;
    }
}
