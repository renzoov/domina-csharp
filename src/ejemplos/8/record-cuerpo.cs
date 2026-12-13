var item = new LineaPedido("Monitor", 2, 320m);
Console.WriteLine(item.Subtotal);
Console.WriteLine(item);

try { new LineaPedido("Cable", 0, 5m); }
catch (ArgumentOutOfRangeException e) { Console.WriteLine(e.ParamName); }

record LineaPedido(string Producto, int Cantidad, decimal Precio)
{
    public int Cantidad { get; } = Cantidad > 0 ? Cantidad : throw new ArgumentOutOfRangeException(nameof(Cantidad));
    public decimal Subtotal => Cantidad * Precio;
}
