int contador = 0;
Lock candado = new();

var hilos = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
{
    for (int i = 0; i < 100_000; i++)
    {
        lock (candado)       // solo un hilo a la vez dentro del bloque
        {
            contador++;
        }
    }
})).ToList();

hilos.ForEach(h => h.Start());
hilos.ForEach(h => h.Join());
Console.WriteLine($"Obtenido: {contador}");
