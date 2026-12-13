var libro = new Libro { Titulo = "C# in Depth" };
libro.Titulo = "Otro título";

class Libro
{
    public string Titulo { get; init; } = "";
}
