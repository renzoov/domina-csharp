var tareas = new[] { Consultar("Lima", 300), Consultar("Cusco", 100), Consultar("Piura", 200) };

string primera = await await Task.WhenAny(tareas);
Console.WriteLine($"WhenAny, la primera: {primera}");

string[] todas = await Task.WhenAll(tareas);
Console.WriteLine($"WhenAll, en el orden pedido: {string.Join(", ", todas)}");

Console.WriteLine("WhenEach, a medida que terminan:");
var otra = new[] { Consultar("Lima", 300), Consultar("Cusco", 100), Consultar("Piura", 200) };
await foreach (Task<string> t in Task.WhenEach(otra))
    Console.WriteLine($"  {await t}");

static async Task<string> Consultar(string ciudad, int ms)
{
    await Task.Delay(ms);
    return $"{ciudad} ({ms} ms)";
}
