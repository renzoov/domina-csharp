using System.Collections.Immutable;

var carrito = new Carrito([]);
var c1 = carrito.Agregar("café");
var c2 = c1.Agregar("pan");

Console.WriteLine(carrito.Items.Count);
Console.WriteLine(string.Join(", ", c1.Items));
Console.WriteLine(string.Join(", ", c2.Items));

var conDescuento = c2 with { Descuento = 0.1m };
Console.WriteLine($"{c2.Descuento} → {conDescuento.Descuento}");

record Carrito(ImmutableList<string> Items, decimal Descuento = 0)
{
    public Carrito Agregar(string item) => this with { Items = Items.Add(item) };
}
