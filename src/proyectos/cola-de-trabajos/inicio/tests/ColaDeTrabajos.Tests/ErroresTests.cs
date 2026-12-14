using System.Diagnostics;
using ColaDeTrabajos;

public class ErroresTests
{
    [Fact(DisplayName = "Un trabajo que falla va a Fallidos y los demás siguen")]
    public async Task Fallidos()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        var producir = Ayuda.Producir(cola, 2, 50);
        var r = await cola.Procesar(3, (t, _) => t.Id % 10 == 0 ? throw new InvalidOperationException("no") : Task.CompletedTask);
        await producir;
        Assert.Equal(90, r.Procesados);
        Assert.Equal([0, 10, 20, 30, 40, 50, 60, 70, 80, 90], r.Fallidos);
    }

    [Fact(DisplayName = "También atrapa los fallos de trabajos asíncronos")]
    public async Task Asincronos()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        var producir = Ayuda.Producir(cola, 1, 4);
        var r = await cola.Procesar(2, async (t, ct) => { await Task.Delay(5, ct); if (t.Id == 2) throw new InvalidOperationException(); });
        await producir;
        Assert.Equal([2], r.Fallidos);
    }

    [Fact(DisplayName = "Cancelar detiene a los consumidores y lanza OperationCanceledException")]
    public async Task Cancelar()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        _ = Ayuda.Producir(cola, 1, 1000);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(150));
        var reloj = Stopwatch.StartNew();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cola.Procesar(2, async (_, ct) => await Task.Delay(50, ct), cts.Token));
        Assert.True(reloj.ElapsedMilliseconds < 2000, $"tardó {reloj.ElapsedMilliseconds} ms en detenerse");
    }
}
