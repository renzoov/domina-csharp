List<string> frutas = ["mango", "lúcuma", "chirimoya"];

// Lo que escribes:
foreach (string f in frutas)
    Console.Write($"{f} ");
Console.WriteLine();

// Lo que el compilador genera (simplificado):
using (var e = frutas.GetEnumerator())
{
    while (e.MoveNext())
    {
        string f = e.Current;
        Console.Write($"{f} ");
    }
}
Console.WriteLine();
