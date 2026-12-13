HashSet<string> visitados = [];
string[] paginas = ["inicio", "lecciones", "inicio", "glosario", "lecciones"];

foreach (string p in paginas)
{
    bool nueva = visitados.Add(p);
    Console.WriteLine($"{p}: {(nueva ? "primera vez" : "repetida")}");
}
Console.WriteLine($"Distintas: {visitados.Count}");

HashSet<int> a = [1, 2, 3, 4];
HashSet<int> b = [3, 4, 5];
a.IntersectWith(b);
Console.WriteLine(string.Join(", ", a));
