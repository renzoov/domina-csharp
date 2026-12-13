var libro = new Libro { Titulo = "CLR via C#", Autor = "Jeffrey Richter", Anio = 2012 };
Console.WriteLine($"{libro.Titulo}, de {libro.Autor} ({libro.Anio})");

class Libro
{
    public required string Titulo { get; init; }
    public required string Autor { get; init; }
    public int Anio { get; init; }
}
