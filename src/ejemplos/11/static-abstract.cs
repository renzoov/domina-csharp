Console.WriteLine(Combinar([new Color(255, 0), new Color(0, 255)]));
Console.WriteLine(Combinar<Vector>([new(1, 2), new(3, 4), new(5, 6)]));

T Combinar<T>(T[] xs) where T : ISumable<T>
{
    T total = T.Cero;
    foreach (T x in xs) total += x;
    return total;
}

interface ISumable<T> where T : ISumable<T>
{
    static abstract T Cero { get; }
    static abstract T operator +(T a, T b);
}

record struct Color(int R, int B) : ISumable<Color>
{
    public static Color Cero => new(0, 0);
    public static Color operator +(Color a, Color b) => new(Math.Min(255, a.R + b.R), Math.Min(255, a.B + b.B));
}

record struct Vector(int X, int Y) : ISumable<Vector>
{
    public static Vector Cero => new(0, 0);
    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
}
