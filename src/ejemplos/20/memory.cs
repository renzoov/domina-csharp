byte[] buffer = new byte[16];
for (int i = 0; i < buffer.Length; i++) buffer[i] = (byte)i;

Memory<byte> segundaMitad = buffer.AsMemory(8);
var procesador = new Procesador(segundaMitad);   // Memory<T> sí se puede guardar en un campo
await procesador.ProcesarAsync();
Console.WriteLine(string.Join(" ", buffer));

class Procesador(Memory<byte> datos)
{
    public async Task ProcesarAsync()
    {
        await Task.Delay(10);                     // Memory<T> sobrevive a un await
        Span<byte> s = datos.Span;                // para trabajar, se pide el Span
        for (int i = 0; i < s.Length; i++) s[i] *= 10;
    }
}
