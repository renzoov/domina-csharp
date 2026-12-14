var a = new Vector(1, 2);
var b = new Vector(3, 4);
Console.WriteLine(a + b);
Console.WriteLine(a * 3);
Console.WriteLine(-b);

readonly record struct Vector(int X, int Y)
{
    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector operator *(Vector v, int k) => new(v.X * k, v.Y * k);
    public static Vector operator -(Vector v) => new(-v.X, -v.Y);
}
