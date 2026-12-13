using System.Diagnostics;

var reloj = Stopwatch.StartNew();
await PrepararAsync("café", 300);
await PrepararAsync("tostada", 300);
await PrepararAsync("jugo", 300);
Console.WriteLine($"Uno tras otro: ~{Redondear(reloj.ElapsedMilliseconds)} ms");

reloj.Restart();
await Task.WhenAll(PrepararAsync("café", 300), PrepararAsync("tostada", 300), PrepararAsync("jugo", 300));
Console.WriteLine($"A la vez: ~{Redondear(reloj.ElapsedMilliseconds)} ms");

static async Task PrepararAsync(string que, int ms)
{
    await Task.Delay(ms);     // esperar sin ocupar el hilo
}

static long Redondear(long ms) => (ms + 50) / 100 * 100;
