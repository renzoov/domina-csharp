Span<char> buffer = stackalloc char[32];
var escritor = new Escritor(buffer);
escritor.Agregar("Hola");
escritor.Agregar(", ");
escritor.Agregar("mundo");
Console.WriteLine(escritor.Resultado.ToString());
Console.WriteLine($"Usados {escritor.Usados} de {buffer.Length}");

ref struct Escritor(Span<char> destino)      // puede contener un Span porque también vive solo en la pila
{
    private Span<char> destino = destino;
    public int Usados { get; private set; }

    public void Agregar(ReadOnlySpan<char> texto)
    {
        texto.CopyTo(destino[Usados..]);
        Usados += texto.Length;
    }

    public readonly ReadOnlySpan<char> Resultado => destino[..Usados];
}
