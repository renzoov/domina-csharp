var p = new Punto(3, 4);
Console.WriteLine($"({p.X}, {p.Y}) está a {p.Distancia():F1} del origen");

class Punto(double x, double y)
{
    public double X { get; } = x;
    public double Y { get; } = y;
    public double Distancia() => Math.Sqrt(x * x + y * y);
}
