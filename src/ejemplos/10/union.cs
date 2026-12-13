Mascota m = new Perro("Firulais");       // conversión implícita desde el caso
Console.WriteLine(Describir(m));

m = new Gato("Mishi", 7);
Console.WriteLine(Describir(m));

Console.WriteLine(m.Value);

string Describir(Mascota m) => m switch
{
    Perro p => $"Perro {p.Nombre}",
    Gato g => $"Gato {g.Nombre} con {g.Vidas} vidas",
};

record Perro(string Nombre);
record Gato(string Nombre, int Vidas);

union Mascota(Perro, Gato);
