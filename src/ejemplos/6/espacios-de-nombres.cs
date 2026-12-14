using Tienda.Pedidos;                    // importa un espacio de nombres
using static System.Math;                // importa los miembros estáticos de una clase
using Inv = Tienda.Inventario;           // un alias para un espacio de nombres
using Coordenada = (double X, double Y); // un alias para cualquier tipo (C# 12)

var pedido = new Pedido(7);
Console.WriteLine(pedido);
Console.WriteLine(new Inv.Producto("Café"));
Console.WriteLine(typeof(Pedido).FullName);

Console.WriteLine(Max(3, 9) + Sqrt(16));
Coordenada punto = (3, 4);
Console.WriteLine(Sqrt(punto.X * punto.X + punto.Y * punto.Y));

Console.WriteLine(Formato.Etiqueta("listo"));

namespace Tienda.Pedidos
{
    public record Pedido(int Numero);
}

namespace Tienda.Inventario
{
    public record Producto(string Nombre);
}

// file: solo existe dentro de este archivo. Otro archivo puede tener su propio Formato sin chocar.
file static class Formato
{
    public static string Etiqueta(string texto) => $"[{texto}]";
}
