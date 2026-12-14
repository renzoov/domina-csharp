var precio = new Dinero(19.99m, "USD");
var envio = new Dinero(5.01m, "USD");

var total = precio + envio;
Console.WriteLine(total);
Console.WriteLine(total * 3);
Console.WriteLine(-envio);
Console.WriteLine(precio > envio);
Console.WriteLine(precio == new Dinero(19.99m, "USD"));

try
{
    Console.WriteLine(precio + new Dinero(1m, "EUR"));
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

readonly record struct Dinero(decimal Monto, string Moneda)
{
    public static Dinero operator +(Dinero a, Dinero b) =>
        a.Moneda == b.Moneda
            ? new Dinero(a.Monto + b.Monto, a.Moneda)
            : throw new InvalidOperationException($"No se suman {a.Moneda} y {b.Moneda}");

    public static Dinero operator *(Dinero a, decimal factor) => a with { Monto = a.Monto * factor };

    public static Dinero operator -(Dinero a) => a with { Monto = -a.Monto };

    // Los relacionales van de a pares: si defines >, tienes que definir <.
    public static bool operator >(Dinero a, Dinero b) => (a - b).Monto > 0;
    public static bool operator <(Dinero a, Dinero b) => (a - b).Monto < 0;

    public static Dinero operator -(Dinero a, Dinero b) => a + -b;

    public override string ToString() => $"{Monto:0.00} {Moneda}";
}
