var cuenta = new Cuenta(1000);
Parallel.For(0, 100, _ => cuenta.Retirar(15));
Console.WriteLine($"Saldo final: {cuenta.Saldo}");
Console.WriteLine(cuenta.Saldo >= 0 ? "Correcto: nunca quedó en negativo" : "Error: saldo negativo");

class Cuenta(decimal saldoInicial)
{
    private readonly Lock candado = new();
    public decimal Saldo { get; private set; } = saldoInicial;

    public bool Retirar(decimal monto)
    {
        lock (candado)
        {
            if (Saldo < monto) return false;
            Thread.SpinWait(1000);       // simula una verificación lenta
            Saldo -= monto;
            return true;
        }
    }
}
