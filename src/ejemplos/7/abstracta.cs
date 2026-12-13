Pago[] pagos = [new PagoTarjeta(120m, "4242"), new PagoTransferencia(80m, "Banco Andino")];
foreach (var p in pagos)
    p.Procesar();

abstract class Pago(decimal monto)
{
    public decimal Monto { get; } = monto;

    public void Procesar()
    {
        Console.WriteLine($"Validando {Monto:F2}…");
        Cobrar();
        Console.WriteLine("Listo");
    }

    protected abstract void Cobrar();
}

sealed class PagoTarjeta(decimal monto, string ultimos) : Pago(monto)
{
    protected override void Cobrar() => Console.WriteLine($"  Cobro a la tarjeta terminada en {ultimos}");
}

sealed class PagoTransferencia(decimal monto, string banco) : Pago(monto)
{
    protected override void Cobrar() => Console.WriteLine($"  Transferencia desde {banco}");
}
