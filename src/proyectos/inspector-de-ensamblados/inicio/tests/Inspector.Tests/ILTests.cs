public class ILTests
{
    [Fact(DisplayName = "Sumar: carga los dos argumentos, suma y vuelve")]
    public void Sumar()
    {
        using var i = Muestras.Abrir();
        var codigos = Muestras.Codigos(i.IL("Muestra.Calculadora", "Sumar")).Where(c => c != "nop").ToList();
        Assert.Equal(["ldarg.0", "ldarg.1", "add"], codigos.Take(3));
        Assert.Equal("ret", codigos[^1]);
    }

    [Fact(DisplayName = "Los offsets avanzan según el tamaño de cada instrucción")]
    public void Offsets()
    {
        using var i = Muestras.Abrir();
        var il = i.IL("Muestra.Calculadora", "Saludo").ToList();
        Assert.Equal(0, il[0].Offset);
        var ldstr = il.First(x => x.Codigo == "ldstr");
        var siguiente = il[il.IndexOf(ldstr) + 1];
        Assert.Equal(ldstr.Offset + 5, siguiente.Offset);
    }

    [Fact(DisplayName = "Lee el texto de un ldstr")]
    public void Texto()
    {
        using var i = Muestras.Abrir();
        Assert.Equal("\"Hola, \"", i.IL("Muestra.Calculadora", "Saludo").First(x => x.Codigo == "ldstr").Operando);
    }

    [Fact(DisplayName = "Los saltos apuntan a una instrucción que existe")]
    public void Saltos()
    {
        using var i = Muestras.Abrir();
        var il = i.IL("Muestra.Calculadora", "Factorial");
        Assert.Contains("mul", Muestras.Codigos(il));
        var saltos = il.Where(x => x.Codigo.StartsWith('b') && x.Operando is not null).ToList();
        Assert.NotEmpty(saltos);
        var etiquetas = il.Select(x => Inspeccion.Inspector.Etiqueta(x.Offset)).ToHashSet();
        Assert.All(saltos, s => Assert.Contains(s.Operando!, etiquetas));
    }

    [Fact(DisplayName = "Un método que no existe lanza ArgumentException")]
    public void NoExiste()
    {
        using var i = Muestras.Abrir();
        Assert.Throws<ArgumentException>(() => i.IL("Muestra.Calculadora", "Restar"));
    }
}
