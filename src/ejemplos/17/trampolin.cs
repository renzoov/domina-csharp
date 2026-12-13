// Un recorrido de árbol profundo con una pila explícita en vez de recursión
var raiz = new Nodo(0);
var actual = raiz;
for (int i = 1; i < 100_000; i++) { actual.Hijos.Add(new Nodo(i)); actual = actual.Hijos[0]; }

Console.WriteLine($"Suma con pila explícita: {SumarSinRecursion(raiz)}");
Console.WriteLine($"Profundidad: {Profundidad(raiz)}");

long SumarSinRecursion(Nodo inicio)
{
    long suma = 0;
    var pendientes = new Stack<Nodo>();
    pendientes.Push(inicio);
    while (pendientes.TryPop(out var n))
    {
        suma += n.Valor;
        foreach (var h in n.Hijos) pendientes.Push(h);
    }
    return suma;
}

int Profundidad(Nodo inicio)
{
    int max = 0;
    var pendientes = new Stack<(Nodo, int)>();
    pendientes.Push((inicio, 1));
    while (pendientes.TryPop(out var x))
    {
        var (n, d) = x;
        max = Math.Max(max, d);
        foreach (var h in n.Hijos) pendientes.Push((h, d + 1));
    }
    return max;
}

class Nodo(int valor)
{
    public int Valor => valor;
    public List<Nodo> Hijos { get; } = [];
}
