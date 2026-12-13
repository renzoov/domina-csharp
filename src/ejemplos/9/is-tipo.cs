object[] cosas = [42, "hola", 3.14, null!, new List<int> { 1, 2 }, 'x'];

foreach (object o in cosas)
    Console.WriteLine(Describir(o));

string Describir(object o)
{
    if (o is int n) return $"entero, el doble es {n * 2}";
    if (o is string s) return $"texto de {s.Length} letras";
    if (o is null) return "nada";
    if (o is IEnumerable<int> lista) return $"secuencia que suma {lista.Sum()}";
    return $"otra cosa: {o.GetType().Name}";
}
