var a = new Mascota("Luna");
Renombrar(a);
Console.WriteLine(a.Nombre);
Console.WriteLine($"Creadas: {Mascota.Creadas}");

void Renombrar(Mascota m)
{
    m.Nombre = "Sol";
    m = new Mascota("Estrella");
    m.Nombre = "Cometa";
}

var b = new Mascota("Nube");
Console.WriteLine($"Creadas: {Mascota.Creadas}");

class Mascota
{
    public static int Creadas { get; private set; }
    public string Nombre { get; set; }
    public Mascota(string nombre) { Nombre = nombre; Creadas++; }
}
