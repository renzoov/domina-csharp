var libro = new Libro { Titulo = "C# in Depth" };

class Libro
{
    public required string Titulo { get; init; }
    public required string Autor { get; init; }
}
