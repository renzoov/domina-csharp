public class TiposTests
{
    private static Inspeccion.Tipo[] DeMuestra()
    {
        using var i = Muestras.Abrir();
        return [.. i.Tipos().Where(t => t.Nombre.StartsWith("Muestra."))];
    }

    [Fact(DisplayName = "Encuentra los seis tipos, ordenados")]
    public void Seis() => Assert.Equal(
        ["Muestra.Calculadora", "Muestra.Circulo", "Muestra.Color", "Muestra.Fabrica", "Muestra.IFigura", "Muestra.Punto"],
        DeMuestra().Select(t => t.Nombre));

    [Fact(DisplayName = "Sabe si es clase, struct, interfaz o enum")]
    public void Clases() => Assert.Equal(
        ["clase", "clase", "enum", "clase", "interfaz", "struct"],
        DeMuestra().Select(t => t.Clase));

    [Fact(DisplayName = "Lista los métodos, sin los que inventa el compilador")]
    public void Metodos()
    {
        var tipos = DeMuestra();
        Assert.Equal(["Factorial", "Saludo", "Sumar"], tipos[0].Metodos.Select(m => m.Nombre).Order());
        var circulo = tipos[1].Metodos.Select(m => m.Nombre).ToList();
        Assert.Contains("Area", circulo);
        Assert.Contains("get_Radio", circulo);
        Assert.DoesNotContain(circulo, n => n.Contains('<'));
    }

    [Fact(DisplayName = "Mide el IL de cada método (0 si no tiene cuerpo)")]
    public void Tamanos()
    {
        var tipos = DeMuestra();
        Assert.All(tipos[0].Metodos, m => Assert.True(m.TamanoIL > 0, $"{m.Nombre} tiene {m.TamanoIL} bytes"));
        Assert.Equal(0, Assert.Single(tipos[4].Metodos).TamanoIL);
    }
}
