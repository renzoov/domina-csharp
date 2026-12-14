using System.Collections.Concurrent;
using ColaDeTrabajos;

public class CanalTests
{
    [Fact(DisplayName = "Procesa todo lo que se encoló y termina al cerrar la cola")]
    public async Task Todo()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        for (int i = 1; i <= 10; i++) await cola.Encolar(new Trabajo(i));
        cola.Cerrar();
        var hechos = new ConcurrentBag<int>();
        var r = await cola.Procesar(1, (t, _) => { hechos.Add(t.Id); return Task.CompletedTask; });
        Assert.Equal(Enumerable.Range(1, 10), hechos.Order());
        Assert.Equal(10, r.Procesados);
    }

    [Fact(DisplayName = "Los consumidores esperan a que lleguen trabajos")]
    public async Task Esperan()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        var hechos = new ConcurrentBag<int>();
        var procesar = cola.Procesar(2, (t, _) => { hechos.Add(t.Id); return Task.CompletedTask; });
        await Task.Delay(100);
        Assert.False(procesar.IsCompleted, "Procesar terminó con la cola vacía pero sin cerrar");
        await cola.Encolar(new Trabajo(7));
        cola.Cerrar();
        await procesar.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal([7], hechos);
    }

    [Fact(DisplayName = "Encolar después de cerrar lanza InvalidOperationException")]
    public async Task Cerrada()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos();
        cola.Cerrar();
        await Assert.ThrowsAnyAsync<InvalidOperationException>(async () => await cola.Encolar(new Trabajo(1)));
    }
}
