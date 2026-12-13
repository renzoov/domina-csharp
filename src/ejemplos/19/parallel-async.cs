var opciones = new ParallelOptions { MaxDegreeOfParallelism = 3 };
int simultaneas = 0, maximo = 0;

await Parallel.ForEachAsync(Enumerable.Range(1, 9), opciones, async (i, token) =>
{
    int ahora = Interlocked.Increment(ref simultaneas);
    lock (opciones) maximo = Math.Max(maximo, ahora);
    await Task.Delay(40, token);          // p. ej., llamar a una API
    Interlocked.Decrement(ref simultaneas);
});

Console.WriteLine($"9 llamadas, como máximo {maximo} a la vez");
