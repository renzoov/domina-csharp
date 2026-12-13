Console.WriteLine(Retirar(100m, 30m));
try
{
    Console.WriteLine(Retirar(100m, -5m));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine(e.Message);
}
try
{
    Console.WriteLine(Retirar(100m, 500m));
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

decimal Retirar(decimal saldo, decimal monto)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(monto);
    if (monto > saldo)
        throw new InvalidOperationException($"Saldo insuficiente: hay {saldo} y se pidió {monto}");
    return saldo - monto;
}
