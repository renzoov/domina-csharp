try
{
    string r = await ConsultaLentaAsync().WaitAsync(TimeSpan.FromMilliseconds(100));
    Console.WriteLine(r);
}
catch (TimeoutException)
{
    Console.WriteLine("La consulta tardó demasiado");
}

using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
try
{
    await Task.Delay(2000, cts.Token);
}
catch (TaskCanceledException)
{
    Console.WriteLine($"Cancelado por tiempo: {cts.IsCancellationRequested}");
}

static async Task<string> ConsultaLentaAsync()
{
    await Task.Delay(2000);
    return "datos";
}
