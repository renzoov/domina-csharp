var viejo = new object();
Console.WriteLine($"Recién creado: generación {GC.GetGeneration(viejo)}");

GC.Collect();
Console.WriteLine($"Sobrevivió a una recolección: generación {GC.GetGeneration(viejo)}");

GC.Collect();
Console.WriteLine($"Sobrevivió a dos: generación {GC.GetGeneration(viejo)}");

var grande = new byte[100_000];
Console.WriteLine($"Arreglo de 100 000 bytes: generación {GC.GetGeneration(grande)}");
Console.WriteLine($"Generación más alta: {GC.MaxGeneration}");
