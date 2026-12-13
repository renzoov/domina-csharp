using var cts = new CancellationTokenSource();

try
{
    await ProcesarAsync(cts);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Proceso cancelado");
}

static async Task ProcesarAsync(CancellationTokenSource cts)
{
    for (int i = 1; i <= 10; i++)
    {
        if (i == 4) cts.Cancel();          // p. ej., el usuario aprieta «Cancelar»
        await Task.Delay(20, cts.Token);   // lanza si el token está cancelado
        Console.WriteLine($"paso {i}");
    }
}
