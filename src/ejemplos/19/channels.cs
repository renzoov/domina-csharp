using System.Threading.Channels;

var canal = Channel.CreateBounded<int>(capacity: 3);

var productor = Task.Run(async () =>
{
    for (int i = 1; i <= 6; i++)
    {
        await canal.Writer.WriteAsync(i);      // espera si el canal está lleno
        Console.WriteLine($"produje {i}");
    }
    canal.Writer.Complete();
});

int total = 0;
await foreach (int pedido in canal.Reader.ReadAllAsync())
{
    await Task.Delay(20);                      // el consumidor es más lento
    total += pedido;
}
await productor;
Console.WriteLine($"Consumí todo: suma {total}");
