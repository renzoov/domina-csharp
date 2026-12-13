var a = new Punto(1, 2);
var b = new Punto(3, 4);
Console.WriteLine(a + b);
Console.WriteLine(Punto.Origen);

record Punto(int X, int Y);

static class ExtensionesPunto
{
    extension(Punto)
    {
        public static Punto Origen => new(0, 0);
        public static Punto operator +(Punto p, Punto q) => new(p.X + q.X, p.Y + q.Y);
    }
}
