WeakReference debil = Crear();
GC.Collect();
GC.WaitForPendingFinalizers();
Console.WriteLine($"¿Sigue vivo después de recolectar? {debil.IsAlive}");

var fuerte = new byte[1000];
WeakReference debil2 = new(fuerte);
GC.Collect();
Console.WriteLine($"¿Y si alguien lo referencia? {debil2.IsAlive}");
GC.KeepAlive(fuerte);

static WeakReference Crear() => new(new byte[1000]);
