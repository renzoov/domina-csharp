List<string> nombres = ["Ada", "Grace", "Linus"];
Console.WriteLine(nombres.Aleatorio(new Random(1)));
Console.WriteLine(string.Join(", ", nombres.CadaN(2)));
Console.WriteLine(string.Join(", ", Enumerable.Range(1, 10).CadaN(3)));
Console.WriteLine(5.Entre(1, 10));
Console.WriteLine("m".Entre("a", "f"));

static class Extensiones
{
    public static T Aleatorio<T>(this IReadOnlyList<T> xs, Random r) => xs[r.Next(xs.Count)];

    public static IEnumerable<T> CadaN<T>(this IEnumerable<T> xs, int n)
    {
        int i = 0;
        foreach (var x in xs)
            if (i++ % n == 0) yield return x;
    }

    public static bool Entre<T>(this T x, T min, T max) where T : IComparable<T> =>
        x.CompareTo(min) >= 0 && x.CompareTo(max) <= 0;
}
