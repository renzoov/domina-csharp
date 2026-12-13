var c1 = new Cuenta("Ada");
var c2 = new Cuenta("Grace", 500m);
Console.WriteLine(c1);
Console.WriteLine(c2);

class Cuenta
{
    public string Titular { get; }
    public decimal Saldo { get; private set; }

    public Cuenta(string titular) : this(titular, 0m) { }

    public Cuenta(string titular, decimal saldoInicial)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titular);
        Titular = titular;
        Saldo = saldoInicial;
    }

    public override string ToString() => $"{Titular}: {Saldo:F2}";
}
