var p = new Perro();
p.Hablar();          // el método de instancia gana siempre

static class Extensiones
{
    public static void Hablar(this Perro p) => Console.WriteLine("extensión");
}

class Perro
{
    public void Hablar() => Console.WriteLine("instancia");
}
