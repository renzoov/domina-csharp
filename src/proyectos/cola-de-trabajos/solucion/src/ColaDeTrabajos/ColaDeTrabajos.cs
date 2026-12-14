using System.Collections.Concurrent;
using System.Threading.Channels;

namespace ColaDeTrabajos;

public sealed class ColaDeTrabajos
{
    private readonly Channel<Trabajo> _canal;
    private int _maximoEnEspera;

    public ColaDeTrabajos(int capacidad = 100)
    {
        _canal = Channel.CreateBounded<Trabajo>(new BoundedChannelOptions(capacidad) { FullMode = BoundedChannelFullMode.Wait });
    }

    public int MaximoEnEspera => Volatile.Read(ref _maximoEnEspera);

    private void AnotarEspera()
    {
        int ahora = _canal.Reader.Count, max;
        while (ahora > (max = Volatile.Read(ref _maximoEnEspera)) && Interlocked.CompareExchange(ref _maximoEnEspera, ahora, max) != max) { }
    }

    public async ValueTask Encolar(Trabajo trabajo, CancellationToken ct = default)
    {
        await _canal.Writer.WriteAsync(trabajo, ct);
        AnotarEspera();
    }

    public void Cerrar() => _canal.Writer.TryComplete();

    public async Task<Resumen> Procesar(int consumidores, Func<Trabajo, CancellationToken, Task> trabajar, CancellationToken ct = default)
    {
        var procesados = new Contador();
        var fallidos = new ConcurrentBag<int>();

        async Task Consumir()
        {
            await foreach (var trabajo in _canal.Reader.ReadAllAsync(ct))
            {
                try
                {
                    await trabajar(trabajo, ct);
                    procesados.Incrementar();
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
                catch (Exception) { fallidos.Add(trabajo.Id); }
            }
        }

        await Task.WhenAll(Enumerable.Range(0, consumidores).Select(_ => Task.Run(Consumir, ct)));
        return new Resumen(procesados.Valor, [.. fallidos.Order()]);
    }
}
