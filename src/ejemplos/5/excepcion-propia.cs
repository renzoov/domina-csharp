var cuenta = new Cuenta(50m);
try
{
    cuenta.Retirar(80m);
}
catch (SaldoInsuficienteException e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine($"Faltan {e.Faltante}");
}

class Cuenta(decimal saldo)
{
    public decimal Saldo { get; private set; } = saldo;

    public void Retirar(decimal monto)
    {
        if (monto > Saldo)
            throw new SaldoInsuficienteException(Saldo, monto);
        Saldo -= monto;
    }
}

class SaldoInsuficienteException(decimal saldo, decimal pedido)
    : Exception($"Saldo insuficiente: hay {saldo} y se pidieron {pedido}")
{
    public decimal Faltante { get; } = pedido - saldo;
}
