using var semaforo = new SemaphoreSlim(2);     // como máximo 2 a la vez
int dentro = 0, maxDentro = 0;

var tareas = Enumerable.Range(1, 6).Select(async i =>
{
    await semaforo.WaitAsync();
    try
    {
        int ahora = Interlocked.Increment(ref dentro);
        InterlockedMax(ref maxDentro, ahora);
        await Task.Delay(50);                  // p. ej., una descarga
        Interlocked.Decrement(ref dentro);
    }
    finally
    {
        semaforo.Release();
    }
});
await Task.WhenAll(tareas);
Console.WriteLine($"Máximo de descargas simultáneas: {maxDentro}");

static void InterlockedMax(ref int destino, int valor)
{
    int actual;
    while (valor > (actual = destino) && Interlocked.CompareExchange(ref destino, valor, actual) != actual) { }
}
