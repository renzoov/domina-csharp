int n = 42;
object caja = n;          // boxing: se copia a un objeto en el heap
n = 7;
Console.WriteLine($"{n} {caja}");

int sacado = (int)caja;   // unboxing: se copia de vuelta
Console.WriteLine(sacado);

try
{
    long largo = (long)caja;  // la caja tiene un int, no un long
}
catch (InvalidCastException)
{
    Console.WriteLine("Solo se puede sacar el tipo exacto que se guardó");
}

object[] cajas = new object[1000];
long antes = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < cajas.Length; i++) cajas[i] = i;
Console.WriteLine($"Cada boxing asignó {(GC.GetAllocatedBytesForCurrentThread() - antes) / 1000} bytes");
