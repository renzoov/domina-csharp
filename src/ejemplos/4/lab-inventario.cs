// Procesa los movimientos: "+producto" suma una unidad y "-producto" resta una.
// Al final escribe cada producto con su cantidad, en orden alfabético.
string[] movimientos = ["+lápiz", "+goma", "+lápiz", "-goma", "+regla", "+lápiz", "-lápiz"];
var stock = new Dictionary<string, int>();

foreach (string m in movimientos)
{
    string producto = m[1..];
    int cambio = m[0] == '+' ? 1 : -1;
    stock[producto] = stock.GetValueOrDefault(producto) + cambio;
}

List<string> nombres = [.. stock.Keys];
nombres.Sort();
foreach (string n in nombres)
    Console.WriteLine($"{n}: {stock[n]}");
