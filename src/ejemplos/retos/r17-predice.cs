Func<int, Func<int, int>> sumador = a => b => a + b;
var mas10 = sumador(10);
Console.WriteLine(Aplicar(mas10, 2, 1));

var p = new Punto(1, 2);
var q = p with { X = 5 };
Console.WriteLine($"{p} {q}");

int Aplicar(Func<int, int> f, int veces, int x)
{
    for (int i = 0; i < veces; i++) x = f(x);
    return x;
}

record Punto(int X, int Y);
