public class NombresTests
{
    private static string? Operando(string tipo, string metodo, string codigo, int cual = 0)
    {
        using var i = Muestras.Abrir();
        return i.IL(tipo, metodo).Where(x => x.Codigo == codigo).ElementAt(cual).Operando;
    }

    [Fact(DisplayName = "Una llamada a otro ensamblado dice Tipo.Método")]
    public void Referencia() => Assert.Equal("System.String.Concat", Operando("Muestra.Calculadora", "Saludo", "call"));

    [Fact(DisplayName = "Una llamada a un método de acá también")]
    public void Definicion() => Assert.Equal("Muestra.Circulo.get_Radio", Operando("Muestra.Circulo", "Area", "call"));

    [Fact(DisplayName = "Un ldtoken de un genérico dice el genérico")]
    public void Generico() => Assert.Equal("System.Collections.Generic.List`1", Operando("Muestra.Fabrica", "Lista", "ldtoken"));

    [Fact(DisplayName = "Los números decimales se leen con punto")]
    public void Decimal()
    {
        using var i = Muestras.Abrir();
        Assert.Equal("3.141592653589793", i.IL("Muestra.Circulo", "Area").First(x => x.Codigo == "ldc.r8").Operando);
    }
}
