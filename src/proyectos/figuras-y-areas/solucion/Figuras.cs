public static class Figuras
{
    public static double AreaTotal(IEnumerable<Figura> figuras) => figuras.Sum(f => f.Area());
    public static Figura? LaMasGrande(IEnumerable<Figura> figuras) => figuras.MaxBy(f => f.Area());
}
