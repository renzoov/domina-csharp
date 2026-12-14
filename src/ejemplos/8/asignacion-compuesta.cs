var carrito = new Carrito();
carrito += "pan";
carrito += "leche";
carrito += "café";
Console.WriteLine(carrito);

var visitas = new Contador();
visitas++;
visitas++;
Console.WriteLine(visitas.Valor);

class Carrito
{
    private readonly List<string> _productos = [];

    // C# 14: += propio. Modifica este mismo objeto, en vez de crear uno nuevo con + y reemplazarlo.
    public void operator +=(string producto) => _productos.Add(producto);

    public override string ToString() => $"{_productos.Count} productos: {string.Join(", ", _productos)}";
}

class Contador
{
    public int Valor { get; private set; }

    public void operator ++() => Valor++;
}
