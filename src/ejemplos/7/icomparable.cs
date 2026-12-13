List<Version> versiones = [new(8, 0), new(6, 2), new(11, 0), new(8, 1)];
versiones.Sort();
Console.WriteLine(string.Join(", ", versiones));

class Version(int mayor, int menor) : IComparable<Version>
{
    public int Mayor { get; } = mayor;
    public int Menor { get; } = menor;

    public int CompareTo(Version? otra)
    {
        if (otra is null) return 1;
        int c = Mayor.CompareTo(otra.Mayor);
        return c != 0 ? c : Menor.CompareTo(otra.Menor);
    }

    public override string ToString() => $"{Mayor}.{Menor}";
}
