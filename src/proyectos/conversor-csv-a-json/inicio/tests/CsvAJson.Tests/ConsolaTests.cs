using CsvAJson;

public class ConsolaTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("csvajson-").FullName;
    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private (int Codigo, string Texto) Correr(params string[] args)
    {
        var salida = new StringWriter();
        int codigo = Cli.Ejecutar(args, salida);
        return (codigo, salida.ToString().ReplaceLineEndings("\n"));
    }

    [Fact(DisplayName = "Sin argumentos explica el uso y devuelve 1")]
    public void Uso()
    {
        var (codigo, texto) = Correr();
        Assert.Equal(1, codigo);
        Assert.Equal("Uso: CsvAJson <entrada.csv> <salida.json>\n", texto);
    }

    [Fact(DisplayName = "Si la entrada no existe, lo dice y devuelve 2")]
    public void NoExiste()
    {
        var ruta = Path.Combine(_dir, "x.csv");
        var (codigo, texto) = Correr(ruta, Path.Combine(_dir, "s.json"));
        Assert.Equal(2, codigo);
        Assert.Equal($"No existe el archivo {ruta}\n", texto);
    }

    [Fact(DisplayName = "Informa los convertidos y los errores, y devuelve 0")]
    public void Informa()
    {
        var csv = Path.Combine(_dir, "e.csv");
        File.WriteAllText(csv, "codigo,nombre,precio,stock,alta\nA,Uno,1,1,2026-01-01\nB,Dos,1,-1,2026-01-01\n");
        var (codigo, texto) = Correr(csv, Path.Combine(_dir, "s.json"));
        Assert.Equal(0, codigo);
        Assert.Equal("1 productos convertidos, 1 filas con errores:\n  Línea 3: el stock «-1» no es válido\n", texto);
    }

    [Fact(DisplayName = "Sin errores, una sola línea")]
    public void SinErrores()
    {
        var csv = Path.Combine(_dir, "e.csv");
        File.WriteAllText(csv, "codigo,nombre,precio,stock,alta\nA,Uno,1,1,2026-01-01\n");
        Assert.Equal("1 productos convertidos.\n", Correr(csv, Path.Combine(_dir, "s.json")).Texto);
    }
}
