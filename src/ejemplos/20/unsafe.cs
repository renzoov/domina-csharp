int[] numeros = [1, 2, 3, 4];

unsafe
{
    fixed (int* p = numeros)          // fija el arreglo para que el GC no lo mueva
    {
        int* actual = p;
        for (int i = 0; i < numeros.Length; i++)
        {
            *actual *= 10;              // escribir a través del puntero
            actual++;                   // avanzar sizeof(int) = 4 bytes
        }
        Console.WriteLine($"Distancia en bytes: {(byte*)actual - (byte*)p}");
    }

    int x = 42;
    int* px = &x;
    Console.WriteLine($"x = {*px}, sizeof(long) = {sizeof(long)}");
}
Console.WriteLine(string.Join(", ", numeros));
