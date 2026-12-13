using System.Diagnostics;

var reloj = Stopwatch.StartNew();
// Consulta los tres precios A LA VEZ y muestra la suma.
decimal[] precios = await Task.WhenAll(PrecioAsync("café"), PrecioAsync("pan"), PrecioAsync("queso"));
decimal total = precios.Sum();

Console.WriteLine($"Total: {total}");
Console.WriteLine(reloj.ElapsedMilliseconds < 500 ? "Rápido: fueron a la vez" : "Lento: fueron uno tras otro");

static async Task<decimal> PrecioAsync(string producto)
{
    await Task.Delay(300);
    return producto switch { "café" => 12.5m, "pan" => 0.5m, _ => 20m };
}
