using System.Collections.Concurrent;
using ColaDeTrabajos;

public class SinPerderTests
{
    [Fact(DisplayName = "Con 4 productores y 4 consumidores, cada trabajo se hace una sola vez")]
    public async Task UnaVez()
    {
        for (int corrida = 0; corrida < 5; corrida++)
        {
            var cola = new ColaDeTrabajos.ColaDeTrabajos();
            var veces = new ConcurrentDictionary<int, int>();
            var producir = Ayuda.Producir(cola, 4, 2500);
            var r = await cola.Procesar(4, (t, _) => { veces.AddOrUpdate(t.Id, 1, (_, n) => n + 1); return Task.CompletedTask; });
            await producir;
            Assert.Equal(10_000, veces.Count);
            Assert.All(veces, kv => Assert.True(kv.Value == 1, $"el trabajo {kv.Key} se hizo {kv.Value} veces"));
            Assert.Equal(10_000, r.Procesados);
        }
    }

    [Fact(DisplayName = "Los consumidores trabajan al mismo tiempo")]
    public async Task Paralelo()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        int ahora = 0, maximo = 0;
        var producir = Ayuda.Producir(cola, 1, 20);
        await cola.Procesar(4, async (t, ct) =>
        {
            int n = Interlocked.Increment(ref ahora);
            InterlockedMax(ref maximo, n);
            await Task.Delay(30, ct);
            Interlocked.Decrement(ref ahora);
        });
        await producir;
        Assert.True(maximo >= 2, $"como máximo trabajaron {maximo} a la vez");
    }

    private static void InterlockedMax(ref int destino, int valor)
    {
        int actual;
        while (valor > (actual = Volatile.Read(ref destino)) && Interlocked.CompareExchange(ref destino, valor, actual) != actual) { }
    }
}
