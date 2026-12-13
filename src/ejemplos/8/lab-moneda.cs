var precio = new Dinero(19.99m, "USD");
var envio = new Dinero(5.01m, "USD");
Console.WriteLine(precio.Sumar(envio));
Console.WriteLine(precio == new Dinero(19.99m, "USD"));
Console.WriteLine(precio with { Moneda = "EUR" });

// Declara Dinero como un record struct de solo lectura con Monto y Moneda,
// y un método Sumar que devuelve un Dinero nuevo con la suma de los montos.
readonly record struct Dinero(decimal Monto, string Moneda)
{
    public Dinero Sumar(Dinero otro) => this with { Monto = Monto + otro.Monto };
}
