using System.Buffers;

long antes = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    byte[] b = new byte[4096];
    b[0] = 1;
}
long conNew = GC.GetAllocatedBytesForCurrentThread() - antes;

antes = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    byte[] b = ArrayPool<byte>.Shared.Rent(4096);   // puede ser más grande que lo pedido
    try { b[0] = 1; }
    finally { ArrayPool<byte>.Shared.Return(b); }
}
long conPool = GC.GetAllocatedBytesForCurrentThread() - antes;

Console.WriteLine($"Con new: ~{conNew / 1024} KB");
Console.WriteLine($"Con ArrayPool: ~{conPool / 1024} KB");
