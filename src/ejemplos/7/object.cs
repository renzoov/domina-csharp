var p1 = new Punto(1, 2);
var p2 = new Punto(1, 2);
Console.WriteLine(p1.ToString());
Console.WriteLine(p1.Equals(p2));
Console.WriteLine(p1 == p2);
Console.WriteLine(p1.GetHashCode() == p2.GetHashCode());
Console.WriteLine(p1.GetType().Name);

object cualquiera = 42;
Console.WriteLine(cualquiera.GetType());

class Punto(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public override string ToString() => $"({X}, {Y})";
    public override bool Equals(object? obj) => obj is Punto p && p.X == X && p.Y == Y;
    public override int GetHashCode() => HashCode.Combine(X, Y);
}
