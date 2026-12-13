Mascota vacia = default;
Console.WriteLine(vacia.Value is null);
Console.WriteLine(vacia switch
{
    Perro p => p.Nombre,
    Gato g => g.Nombre,
    null => "sin mascota",
});

record Perro(string Nombre);
record Gato(string Nombre);
union Mascota(Perro, Gato);
