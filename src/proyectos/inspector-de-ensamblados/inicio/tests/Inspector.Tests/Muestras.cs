using Inspeccion;

static class Muestras
{
    // muestra/ ya compilada, junto a las pruebas.
    public static string Ruta => typeof(Muestra.Calculadora).Assembly.Location;

    public static Inspector Abrir() => new(Ruta);

    public static string[] Codigos(IEnumerable<Instruccion> il) => [.. il.Select(i => i.Codigo)];
}
