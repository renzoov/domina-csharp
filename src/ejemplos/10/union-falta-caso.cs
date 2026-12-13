Mascota m = new Ave("Piolín");
string s = m switch
{
    Perro p => p.Nombre,
    Gato g => g.Nombre,
};
Console.WriteLine(s);

record Perro(string Nombre);
record Gato(string Nombre);
record Ave(string Nombre);
union Mascota(Perro, Gato, Ave);
