var acciones = new List<Action>();
for (int i = 0; i < 3; i++)
    acciones.Add(() => Console.Write($"{i} "));
foreach (var a in acciones) a();
Console.WriteLine("← con for: todas comparten la misma i");

acciones.Clear();
foreach (int j in new[] { 0, 1, 2 })
    acciones.Add(() => Console.Write($"{j} "));
foreach (var a in acciones) a();
Console.WriteLine("← con foreach: una j nueva en cada vuelta");

acciones.Clear();
for (int i = 0; i < 3; i++)
{
    int copia = i;
    acciones.Add(() => Console.Write($"{copia} "));
}
foreach (var a in acciones) a();
Console.WriteLine("← con una copia dentro del for");
