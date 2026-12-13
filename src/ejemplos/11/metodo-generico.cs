int[] numeros = [3, 1, 2];
string[] palabras = ["c", "a"];

Intercambiar(ref numeros[0], ref numeros[2]);
Console.WriteLine(string.Join(", ", numeros));

Console.WriteLine(Primero(palabras));
Console.WriteLine(Primero<int>([]) );       // default de int
Console.WriteLine(Repetir("ab", 3).Count);

void Intercambiar<T>(ref T a, ref T b) => (a, b) = (b, a);

T? Primero<T>(T[] xs) => xs.Length > 0 ? xs[0] : default;

List<T> Repetir<T>(T valor, int veces)
{
    var lista = new List<T>(veces);
    for (int i = 0; i < veces; i++) lista.Add(valor);
    return lista;
}
