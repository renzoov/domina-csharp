using System.Collections.Concurrent;

string texto = string.Concat(Enumerable.Repeat("el gato y el perro y el loro ", 2000));
string[] palabras = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);

var conteo = new ConcurrentDictionary<string, int>();
Parallel.ForEach(palabras, p => conteo.AddOrUpdate(p, 1, (_, n) => n + 1));

foreach (var (palabra, n) in conteo.OrderByDescending(x => x.Value).ThenBy(x => x.Key))
    Console.WriteLine($"{palabra}: {n}");

var cola = new ConcurrentQueue<int>();
Parallel.For(0, 1000, cola.Enqueue);
Console.WriteLine($"Elementos en la cola: {cola.Count}");
