var p = new Pila<string>();
p.Apilar("a");
p.Apilar("b");
p.Apilar("c");
Console.WriteLine(p.Cantidad);
Console.WriteLine(p.Desapilar());
Console.WriteLine(p.Mirar());
Console.WriteLine(p.Cantidad);

// Escribe la clase genérica Pila<T> usando una List<T> por dentro:
// Apilar(T), Desapilar() (quita y devuelve el último), Mirar() (lo devuelve sin quitar) y Cantidad.
class Pila<T>
{
    private readonly List<T> elementos = [];
    public int Cantidad => elementos.Count;
    public void Apilar(T x) => elementos.Add(x);
    public T Mirar() => elementos[^1];
    public T Desapilar()
    {
        T x = elementos[^1];
        elementos.RemoveAt(elementos.Count - 1);
        return x;
    }
}
