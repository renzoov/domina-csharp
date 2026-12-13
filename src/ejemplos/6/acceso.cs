var c = new Caja();
c.Depositar(100);
Console.WriteLine(c.Saldo);
c.saldo = 1_000_000;

class Caja
{
    private decimal saldo;
    public decimal Saldo => saldo;
    public void Depositar(decimal monto) => saldo += monto;
}
