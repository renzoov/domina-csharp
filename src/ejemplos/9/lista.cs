int[][] casos = [[], [5], [1, 2], [1, 2, 3], [9, 8, 7, 6, 5]];
foreach (var c in casos)
    Console.WriteLine($"[{string.Join(", ", c)}] → {Describir(c)}");

string Describir(int[] xs) => xs switch
{
    [] => "vacío",
    [var unico] => $"un solo elemento: {unico}",
    [1, 2] => "exactamente 1 y 2",
    [1, ..] => "empieza con 1",
    [var primero, .., var ultimo] => $"de {primero} a {ultimo}",
};
