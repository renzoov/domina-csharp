using System.Text.Json;

var pedido = new Pedido(42, "Ada", [new("Café", 2, 12.5m), new("Pan", 6, 0.4m)], Estado.Pagado);
var opciones = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
};

string json = JsonSerializer.Serialize(pedido, opciones);
Console.WriteLine(json);

var deVuelta = JsonSerializer.Deserialize<Pedido>(json, opciones)!;
Console.WriteLine($"{deVuelta.Cliente}: {deVuelta.Lineas.Sum(l => l.Cantidad * l.Precio)}");

record Linea(string Producto, int Cantidad, decimal Precio);
record Pedido(int Numero, string Cliente, List<Linea> Lineas, Estado Estado);
enum Estado { Pendiente, Pagado }
