var c = new Caja(8);
Console.WriteLine(c.ToString());
Console.WriteLine(c.Describir());
Console.WriteLine(c.Valor.EsPar);

class Caja(int valor)
{
    public int Valor => valor;
    public override string ToString() => $"Caja con {valor}";
}

static class Extensiones
{
    extension(Caja c)
    {
        public string ToString() => "extensión";
        public string Describir() => $"Una caja que guarda {c.Valor}";
    }

    extension(int n)
    {
        public bool EsPar => n % 2 == 0;
    }
}
