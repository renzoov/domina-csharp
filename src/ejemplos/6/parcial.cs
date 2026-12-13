var f = new Factura { Numero = 7, Total = 118m };
f.Imprimir();
Console.WriteLine(f.Impuesto());

// Esta parte la podría generar una herramienta…
partial class Factura
{
    public int Numero { get; set; }
    public decimal Total { get; set; }
    public partial decimal Impuesto();
}

// …y esta la escribes tú.
partial class Factura
{
    public void Imprimir() => Console.WriteLine($"Factura {Numero}: {Total:F2}");
    public partial decimal Impuesto() => Math.Round(Total - Total / 1.18m, 2);
}
