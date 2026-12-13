Mascota m = new Perro("Firulais");

Console.WriteLine(m switch
{
    Perro p => $"Perro: {p.Nombre}",
    Gato g => $"Gato: {g.Nombre}",
});

record Perro(string Nombre);
record Gato(string Nombre);
union Mascota(Perro, Gato);
