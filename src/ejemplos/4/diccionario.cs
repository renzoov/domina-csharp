Dictionary<string, int> stock = new()
{
    ["teclado"] = 12,
    ["monitor"] = 4,
};
stock["ratón"] = 30;          // agrega
stock["monitor"] -= 1;        // modifica

Console.WriteLine(stock["teclado"]);
Console.WriteLine(stock.ContainsKey("parlante"));

if (stock.TryGetValue("monitor", out int cuantos))
    Console.WriteLine($"Quedan {cuantos} monitores");

foreach (var (producto, cantidad) in stock)
    Console.WriteLine($"{producto}: {cantidad}");
