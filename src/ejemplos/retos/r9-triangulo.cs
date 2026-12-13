(int, int, int)[] triangulos = [(3, 3, 3), (3, 4, 5), (5, 5, 8), (0, 2, 2), (2, 5, 2)];
foreach (var t in triangulos)
    Console.WriteLine($"{t} → {Clasificar(t)}");

string Clasificar((int, int, int) lados) => lados switch
{
    (<= 0, _, _) or (_, <= 0, _) or (_, _, <= 0) => "no es un triángulo",
    var (a, b, c) when a == b && b == c => "equilátero",
    var (a, b, c) when a == b || b == c || a == c => "isósceles",
    _ => "escaleno",
};
