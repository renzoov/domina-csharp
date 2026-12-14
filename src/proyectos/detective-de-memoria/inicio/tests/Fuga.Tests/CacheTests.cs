using Fuga;

public class CacheTests
{
    [Fact(DisplayName = "Crea cada valor una sola vez")]
    public void UnaVez()
    {
        var c = new Cache<string, string>(10);
        int creados = 0;
        for (int i = 0; i < 5; i++) c.Obtener("a", () => { creados++; return "A"; });
        Assert.Equal(1, creados);
    }

    [Fact(DisplayName = "Nunca guarda más que su capacidad")]
    public void Capacidad()
    {
        var c = new Cache<int, string>(50);
        for (int i = 0; i < 1000; i++) c.Obtener(i, () => i.ToString());
        Assert.Equal(50, c.Count);
    }

    [Fact(DisplayName = "Saca el que hace más tiempo que nadie pide")]
    public void Lru()
    {
        var c = new Cache<string, string>(2);
        var creados = new List<string>();
        string Pedir(string k) => c.Obtener(k, () => { creados.Add(k); return k.ToUpper(); });
        Pedir("a");
        Pedir("b");
        Pedir("a");    // ahora «b» es el más viejo
        Pedir("c");    // se va «b»
        Pedir("a");    // sigue estando
        Pedir("b");    // hay que crearlo de nuevo
        Assert.Equal(["a", "b", "c", "b"], creados);
    }
}
