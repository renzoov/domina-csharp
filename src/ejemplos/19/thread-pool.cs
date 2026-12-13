Console.WriteLine($"Hilo principal, ¿del pool? {Thread.CurrentThread.IsThreadPoolThread}");

var tareas = Enumerable.Range(1, 6).Select(i => Task.Run(() =>
{
    Thread.Sleep(50);
    return Thread.CurrentThread.IsThreadPoolThread;
})).ToArray();

bool[] delPool = await Task.WhenAll(tareas);
Console.WriteLine($"Las 6 tareas de Task.Run corrieron en hilos del pool: {delPool.All(x => x)}");
