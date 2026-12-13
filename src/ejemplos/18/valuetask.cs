var cache = new CachePrecios();
Console.WriteLine(await cache.ObtenerAsync("café"));   // va a la "red"
Console.WriteLine(await cache.ObtenerAsync("café"));   // sale de la caché, sin asignar una Task
Console.WriteLine($"Consultas a la red: {cache.Consultas}");

class CachePrecios
{
    private readonly Dictionary<string, decimal> datos = [];
    public int Consultas { get; private set; }

    public ValueTask<decimal> ObtenerAsync(string producto)
    {
        if (datos.TryGetValue(producto, out var p))
            return ValueTask.FromResult(p);              // camino rápido, síncrono
        return new ValueTask<decimal>(ConsultarAsync(producto));
    }

    private async Task<decimal> ConsultarAsync(string producto)
    {
        Consultas++;
        await Task.Delay(50);
        return datos[producto] = 12.5m;
    }
}
