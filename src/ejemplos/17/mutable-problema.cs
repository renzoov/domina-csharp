var carrito = new Carrito();
carrito.Items.Add("café");
var copia = carrito;            // ¿una copia? No: el mismo objeto
copia.Items.Add("pan");
Calcular(carrito);
Console.WriteLine(string.Join(", ", carrito.Items));

void Calcular(Carrito c)
{
    c.Items.Clear();            // un método que «solo calculaba» borró el carrito
    Console.WriteLine("calculado");
}

class Carrito
{
    public List<string> Items { get; } = [];
}
