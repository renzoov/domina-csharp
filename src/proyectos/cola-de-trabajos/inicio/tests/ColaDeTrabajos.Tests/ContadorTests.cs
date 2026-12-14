using ColaDeTrabajos;

public class ContadorTests
{
    [Fact(DisplayName = "8 hilos que incrementan 1 000 000 de veces llegan a 8 000 000")]
    public void Incrementar()
    {
        var c = new Contador();
        // Todos esperan la largada y salen juntos: si no, cada hilo termina antes de que arranque el siguiente.
        using var largada = new ManualResetEventSlim();
        var hilos = Enumerable.Range(0, 8).Select(_ => new Thread(() => { largada.Wait(); for (int i = 0; i < 1_000_000; i++) c.Incrementar(); })).ToList();
        hilos.ForEach(h => h.Start());
        largada.Set();
        hilos.ForEach(h => h.Join());
        Assert.Equal(8_000_000, c.Valor);
    }

    [Fact(DisplayName = "Sumar desde muchos hilos tampoco pierde nada")]
    public void Sumar()
    {
        var c = new Contador();
        Parallel.For(0, 10_000, i => c.Sumar(3));
        Assert.Equal(30_000, c.Valor);
    }
}
