using Tienda.Inventario;
using Tienda.Pedidos;

var p = new Producto("Café");
Console.WriteLine(p);

namespace Tienda.Inventario
{
    public record Producto(string Nombre);
}

namespace Tienda.Pedidos
{
    public record Producto(int Codigo, int Cantidad);
}
