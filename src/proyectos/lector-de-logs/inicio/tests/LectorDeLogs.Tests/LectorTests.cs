using LectorDeLogs;

public class LectorTests
{
    private static List<string> Lineas(string texto, int tamano, PoolQueCuenta? pool = null)
    {
        var salida = new List<string>();
        LectorDeLineas.Leer(new StringReader(texto), l => salida.Add(l.ToString()), tamano, pool);
        return salida;
    }

    [Fact(DisplayName = "Entrega cada línea, aunque quede cortada entre dos pedazos")]
    public void Cortadas()
    {
        var texto = string.Join('\n', Enumerable.Range(1, 50).Select(i => $"línea número {i}"));
        Assert.Equal(Enumerable.Range(1, 50).Select(i => $"línea número {i}"), Lineas(texto, 16));
    }

    [Fact(DisplayName = "Una línea más larga que el arreglo también llega entera")]
    public void Larga()
    {
        var larga = new string('x', 500);
        Assert.Equal(["a", larga, "b"], Lineas($"a\n{larga}\nb\n", 16));
    }

    [Fact(DisplayName = "Quita el \\r, salta las líneas vacías y lee la última sin \\n")]
    public void Bordes() => Assert.Equal(["uno", "dos", "tres"], Lineas("uno\r\n\r\ndos\n\ntres", 16));

    [Fact(DisplayName = "Devuelve al pool todo lo que pidió")]
    public void Devuelve()
    {
        var pool = new PoolQueCuenta();
        Lineas($"a\n{new string('y', 300)}\nb", 16, pool);
        Assert.True(pool.Pedidos >= 2, "con una línea de 300 y un arreglo de 16 tuvo que pedir uno más grande");
        Assert.Equal(0, pool.SinDevolver);
    }

    [Fact(DisplayName = "Leer 20 000 líneas no pide memoria por línea")]
    public void SinMemoria()
    {
        var texto = string.Join('\n', Generador.Lineas(20_000));
        int cuenta = 0;
        Action<ReadOnlySpan<char>> contar = _ => cuenta++;
        long bytes = Medir.Bytes(() => LectorDeLineas.Leer(new StringReader(texto), contar));
        Assert.True(bytes < 2_000, $"pidieron {bytes} bytes: ¿un ReadLine, o un arreglo nuevo en vez de uno del pool?");
        Assert.Equal(60_000, cuenta);
    }
}
