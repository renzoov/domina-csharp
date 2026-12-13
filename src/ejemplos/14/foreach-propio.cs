foreach (int n in new Cuenta(3))
    Console.Write($"{n} ");
Console.WriteLine();

// No implementa ninguna interfaz: foreach solo busca GetEnumerator()
class Cuenta(int hasta)
{
    public Enumerador GetEnumerator() => new(hasta);

    public struct Enumerador(int hasta)
    {
        private int actual = 0;
        public int Current => actual;
        public bool MoveNext() => ++actual <= hasta;
    }
}
