Punto[] puntos = [new(0, 0), new(3, 0), new(0, -2), new(4, 4), new(1, 5)];
foreach (var p in puntos)
    Console.WriteLine($"{p} → {Ubicar(p)}");

string Ubicar(Punto p) => p switch
{
    (0, 0) => "origen",
    (_, 0) => "sobre el eje X",
    (0, _) => "sobre el eje Y",
    var (x, y) when x == y => "en la diagonal",
    _ => "en otra parte",
};

record Punto(int X, int Y);
