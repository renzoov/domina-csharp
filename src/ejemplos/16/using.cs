using (var c = new Conexion("A"))
{
    c.Consultar();
}   // aquí se llama a Dispose

using var d = new Conexion("B");   // declaración using: se libera al final del bloque que la contiene
d.Consultar();
Console.WriteLine("fin del programa");

class Conexion(string nombre) : IDisposable
{
    public void Consultar() => Console.WriteLine($"{nombre}: consultando");
    public void Dispose() => Console.WriteLine($"{nombre}: cerrada");
}
