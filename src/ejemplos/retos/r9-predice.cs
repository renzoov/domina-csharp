object[] datos = [new[] { 3, 0 }, new[] { 7 }, (2, 2), 15, -4, "fin"];
foreach (var d in datos)
    Console.WriteLine(Mirar(d));

string Mirar(object d) => d switch
{
    int[] and [_, .., 0] => "termina en cero",
    int[] and [var x] => $"solo {x}",
    (int a, int b) when a == b => "par igual",
    int n and > 10 => "grande",
    int n => $"chico ({n})",
    string { Length: <= 3 } s => s.ToUpper(),
    _ => "?",
};
