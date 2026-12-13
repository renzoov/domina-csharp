Console.WriteLine(Procesar());

string Procesar()
{
    using var a = new Recurso("A");
    using var b = new Recurso("B");
    Console.WriteLine("procesando");
    return "resultado";
}

class Recurso : IDisposable
{
    private readonly string nombre;
    public Recurso(string nombre) { this.nombre = nombre; Console.WriteLine($"abre {nombre}"); }
    public void Dispose() => Console.WriteLine($"cierra {nombre}");
}
