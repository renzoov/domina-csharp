IEnumerable<int> cuadrados = Enumerable.Range(1, 10).Select(n => n * n);
Console.WriteLine(cuadrados[3]);           // IEnumerable<T> no tiene indexador propio
Console.WriteLine(cuadrados[^1]);

var t = new Tablero();
t.Poner("b3", 'X');
Console.WriteLine(t["b3"]);
Console.WriteLine(t[2, 1]);

class Tablero
{
    public char[,] Casillas { get; } = new char[8, 8];
    public void Poner(string c, char ficha) => Casillas[c[1] - '1', c[0] - 'a'] = ficha;
}

static class Extensiones
{
    extension<T>(IEnumerable<T> fuente)
    {
        public T this[int i] => fuente.ElementAt(i);
        public T this[Index i] => fuente.ElementAt(i);
    }

    extension(Tablero t)
    {
        public char this[int fila, int columna] => t.Casillas[fila, columna];
        public char this[string casilla] => t.Casillas[casilla[1] - '1', casilla[0] - 'a'];
    }
}
