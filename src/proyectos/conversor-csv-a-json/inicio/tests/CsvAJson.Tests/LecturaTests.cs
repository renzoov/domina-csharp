using CsvAJson;

public class LecturaTests
{
    [Fact(DisplayName = "Separa los campos por comas")]
    public void Separa() => Assert.Equal(["CAF-01", "Café", "25.50"], LectorCsv.Campos("CAF-01,Café,25.50"));

    [Fact(DisplayName = "Un campo entre comillas puede tener comas")]
    public void Comillas() => Assert.Equal(["TAZ-02", "Taza grande, blanca", "18.00"], LectorCsv.Campos("TAZ-02,\"Taza grande, blanca\",18.00"));

    [Fact(DisplayName = "Un campo vacío sigue siendo un campo")]
    public void Vacio() => Assert.Equal(["A", "", "C"], LectorCsv.Campos("A,,C"));

    [Fact(DisplayName = "Salta la cabecera y las líneas vacías, y numera desde la línea 2")]
    public void Filas()
    {
        var filas = LectorCsv.Filas(new StringReader("codigo,nombre\nA,1\n\nB,2\n")).ToList();
        Assert.Equal([2, 4], filas.Select(f => f.Linea));
        Assert.Equal(["B", "2"], filas[1].Campos);
    }

    [Fact(DisplayName = "Lee de a una línea, sin cargar todo el archivo")]
    public void Perezoso()
    {
        var lector = new LectorQueCuenta("cabecera\n" + string.Join("\n", Enumerable.Range(1, 1000).Select(i => $"{i},x")));
        var primera = LectorCsv.Filas(lector).First();
        Assert.Equal(2, primera.Linea);
        Assert.True(lector.Lineas <= 3, $"se leyeron {lector.Lineas} líneas para devolver la primera fila");
    }

    // Un lector que cuenta cuántas líneas le pidieron.
    private sealed class LectorQueCuenta(string texto) : StringReader(texto)
    {
        public int Lineas { get; private set; }
        public override string? ReadLine() { Lineas++; return base.ReadLine(); }
    }
}
