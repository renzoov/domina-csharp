using (var r = new Recurso("archivo"))
{
    r.Usar();
}
Console.WriteLine("Después del bloque using");

using var conexion = new Recurso("conexión");
conexion.Usar();
Console.WriteLine("Fin del programa");

class Recurso(string nombre) : IDisposable
{
    public void Usar() => Console.WriteLine($"Usando {nombre}");
    public void Dispose() => Console.WriteLine($"Liberando {nombre}");
}
