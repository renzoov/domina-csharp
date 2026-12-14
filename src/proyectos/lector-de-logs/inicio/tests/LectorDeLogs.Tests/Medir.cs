using System.Buffers;

static class Medir
{
    // Cuántos bytes pide «accion» en este hilo. La corre una vez antes, para que no cuente lo que
    // se crea una sola vez (el JIT, los arreglos del pool, los campos estáticos).
    public static long Bytes(Action accion)
    {
        accion();
        accion();
        long antes = GC.GetAllocatedBytesForCurrentThread();
        accion();
        return GC.GetAllocatedBytesForCurrentThread() - antes;
    }
}

// Un pool que anota lo que presta y lo que le devuelven.
sealed class PoolQueCuenta : ArrayPool<char>
{
    private readonly HashSet<char[]> _prestados = new(ReferenceEqualityComparer.Instance);
    public int Pedidos { get; private set; }
    public int SinDevolver => _prestados.Count;

    public override char[] Rent(int minimumLength)
    {
        Pedidos++;
        var a = new char[minimumLength];
        _prestados.Add(a);
        return a;
    }

    public override void Return(char[] array, bool clearArray = false)
    {
        if (!_prestados.Remove(array)) throw new InvalidOperationException("devolvió un arreglo que no le prestaron, o lo devolvió dos veces");
    }
}
