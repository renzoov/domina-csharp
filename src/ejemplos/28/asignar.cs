long antes = GC.GetAllocatedBytesForCurrentThread();
var objetos = new object[1000];
for (int i = 0; i < objetos.Length; i++)
    objetos[i] = new object();
long despues = GC.GetAllocatedBytesForCurrentThread();

Console.WriteLine($"Mil objetos vacíos y el arreglo: {despues - antes} bytes");
Console.WriteLine($"Por objeto, aproximadamente: {(despues - antes - 8 * 1000) / 1000} bytes");
