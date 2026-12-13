await foreach (var lectura in LeerSensorAsync(5))
    Console.WriteLine($"temperatura: {lectura} °C");

Console.WriteLine("--");
using var cts = new CancellationTokenSource();
await foreach (var lectura in LeerSensorAsync(100).WithCancellation(cts.Token))
{
    Console.WriteLine($"lectura {lectura}");
    if (lectura >= 21) cts.Cancel();
}
Console.WriteLine("dejé de leer");

static async IAsyncEnumerable<int> LeerSensorAsync(int cantidad,
    [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default)
{
    for (int i = 0; i < cantidad && !token.IsCancellationRequested; i++)
    {
        await Task.Delay(20, CancellationToken.None);   // llega un dato cada cierto tiempo
        yield return 18 + i;
    }
}
