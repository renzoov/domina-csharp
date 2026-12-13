string? nada = null;
Console.WriteLine(nada.EsVacio());
Console.WriteLine("".EsVacio());
Console.WriteLine("x".EsVacio());

static class Extensiones
{
    // Un método de extensión se puede llamar sobre null: es un método estático
    public static bool EsVacio(this string? s) => string.IsNullOrWhiteSpace(s);
}
