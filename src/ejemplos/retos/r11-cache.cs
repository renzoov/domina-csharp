var cuadrados = new Cache<int, long>();
Console.WriteLine(cuadrados.Obtener(12, n => (long)n * n));
Console.WriteLine(cuadrados.Obtener(12, n => (long)n * n));
Console.WriteLine(cuadrados.Obtener(5, n => (long)n * n));
Console.WriteLine($"Calculados: {cuadrados.Calculados}");

class Cache<TClave, TValor> where TClave : notnull
{
    private readonly Dictionary<TClave, TValor> datos = [];
    public int Calculados { get; private set; }

    public TValor Obtener(TClave clave, Func<TClave, TValor> calcular)
    {
        if (datos.TryGetValue(clave, out var v)) return v;
        Calculados++;
        return datos[clave] = calcular(clave);
    }
}
