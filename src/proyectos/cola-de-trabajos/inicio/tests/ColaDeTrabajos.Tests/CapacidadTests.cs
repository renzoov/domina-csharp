using ColaDeTrabajos;

public class CapacidadTests
{
    [Fact(DisplayName = "La cola nunca tiene más trabajos esperando que su capacidad")]
    public async Task Limite()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos(capacidad: 5);
        var producir = Ayuda.Producir(cola, 2, 40);
        var r = await cola.Procesar(1, async (_, ct) => await Task.Delay(1, ct));
        await producir;
        Assert.True(cola.MaximoEnEspera <= 5, $"llegó a haber {cola.MaximoEnEspera} esperando con capacidad 5");
        Assert.Equal(80, r.Procesados);
    }

    [Fact(DisplayName = "Con la cola llena, Encolar espera")]
    public async Task Espera()
    {
        var cola = new ColaDeTrabajos.ColaDeTrabajos(capacidad: 2);
        await cola.Encolar(new Trabajo(1));
        await cola.Encolar(new Trabajo(2));
        var tercero = cola.Encolar(new Trabajo(3)).AsTask();
        await Task.Delay(100);
        Assert.False(tercero.IsCompleted, "Encolar terminó aunque la cola estaba llena");
        var procesar = cola.Procesar(1, (_, _) => Task.CompletedTask);
        await tercero.WaitAsync(TimeSpan.FromSeconds(5));
        cola.Cerrar();
        Assert.Equal(3, (await procesar.WaitAsync(TimeSpan.FromSeconds(5))).Procesados);
    }
}
