using System.Runtime.CompilerServices;

var p = new Punto { X = 0x11111111, Y = 0x22222222 };

unsafe
{
    // La referencia es un puntero al objeto. En sus primeros 8 bytes está el puntero a la MethodTable.
    nint direccion = *(nint*)Unsafe.AsPointer(ref p);
    nint methodTable = *(nint*)direccion;
    Console.WriteLine($"MethodTable del objeto == TypeHandle de Punto: {methodTable == typeof(Punto).TypeHandle.Value}");

    // Los campos vienen después del puntero a la MethodTable
    byte* bytes = (byte*)direccion;
    Console.WriteLine($"Bytes desde la MethodTable: {Convert.ToHexString(new ReadOnlySpan<byte>(bytes + 8, 8))}");

    // Y antes, en direccion - 8, está el encabezado del objeto (sync block)
    Console.WriteLine($"Encabezado (antes de lock): {*(int*)(bytes - 4):X8}");
    lock (p) Console.WriteLine($"Encabezado (con lock):     {*(int*)(bytes - 4) != 0}");
}

class Punto { public int X; public int Y; }
