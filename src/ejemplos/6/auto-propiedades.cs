var p = new Producto { Nombre = "Teclado", Precio = 45m };
p.Precio = 40m;
Console.WriteLine($"{p.Nombre}: {p.Precio} (id {p.Id})");

class Producto
{
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public Guid Id { get; } = Guid.Empty;     // solo lectura
}
