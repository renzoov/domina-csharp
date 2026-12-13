var c = new Cuenta();
c.Depositar(100m);
Console.WriteLine(c.Retirar(30m));
Console.WriteLine(c.Retirar(500m));
Console.WriteLine(c.Saldo);
try { c.Depositar(-10m); }
catch (ArgumentOutOfRangeException) { Console.WriteLine("Monto inválido"); }

class Cuenta
{
    // Completa: Saldo (solo lectura desde afuera), Depositar y Retirar.
    public decimal Saldo { get; private set; }

    public void Depositar(decimal monto)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(monto);
        Saldo += monto;
    }

    public bool Retirar(decimal monto)
    {
        if (monto > Saldo) return false;
        Saldo -= monto;
        return true;
    }
}
