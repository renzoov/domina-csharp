List<IExportable> cosas = [new Factura(1, 118m), new Cliente("Ada")];
foreach (IExportable x in cosas)
    Console.WriteLine(x.ExportarCsv());

Console.WriteLine(new Cliente("Grace") is IComparable<Cliente>);

interface IExportable
{
    string ExportarCsv();
}

class Factura(int numero, decimal total) : IExportable
{
    public string ExportarCsv() => $"factura,{numero},{total}";
}

class Cliente(string nombre) : IExportable, IComparable<Cliente>
{
    public string Nombre { get; } = nombre;
    public string ExportarCsv() => $"cliente,{Nombre}";
    public int CompareTo(Cliente? otro) => string.Compare(Nombre, otro?.Nombre);
}
