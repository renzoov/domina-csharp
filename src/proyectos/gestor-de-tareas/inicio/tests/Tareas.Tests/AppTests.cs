using Tareas;
using static Datos;

public sealed class AppTests : IDisposable
{
    private readonly string _carpeta = Directory.CreateTempSubdirectory("tareas-").FullName;
    private string Ruta => Path.Combine(_carpeta, "tareas.json");
    public void Dispose() => Directory.Delete(_carpeta, recursive: true);

    private async Task<(int Codigo, string Salida)> Correr(params string[] args)
    {
        var salida = new StringWriter();
        int codigo = await App.EjecutarAsync(args, salida, new Almacen(Ruta), Hoy);
        return (codigo, salida.ToString().Replace("\r\n", "\n").TrimEnd());
    }

    [Fact(DisplayName = "agregar guarda y avisa")]
    public async Task Agregar()
    {
        Assert.Equal((0, "Agregada la tarea 1: Pagar la luz"), await Correr("agregar", "Pagar la luz"));
        Assert.Equal((0, "Agregada la tarea 2: Pan"), await Correr("agregar", "Pan"));
        Assert.True(File.Exists(Ruta));
    }

    [Fact(DisplayName = "listar muestra las tareas y el resumen")]
    public async Task ListarTest()
    {
        await Correr("agregar", "Pagar la luz", "--prioridad", "alta", "--vence", "2026-12-15", "--etiqueta", "casa");
        await Correr("agregar", "Informe", "--vence", "2026-12-11");
        await Correr("agregar", "Pan", "--prioridad", "baja");
        await Correr("hecha", "3");
        Assert.Equal((0, """
            [ ]   2  Informe · ¡venció hace 2 días!
            [ ]   1  Pagar la luz · alta · vence en 2 días · #casa
            [x]   3  Pan · baja
            2 pendientes · 1 hechas · 1 vencidas
            """.Replace("\r\n", "\n")), await Correr("listar", "--orden", "vence"));
    }

    [Fact(DisplayName = "Con el tablero vacío, lo dice")]
    public async Task Vacio() => Assert.Equal((0, "No hay tareas.\n0 pendientes · 0 hechas · 0 vencidas"), await Correr("listar"));

    [Fact(DisplayName = "listar no crea el archivo")]
    public async Task NoGuarda()
    {
        await Correr("listar");
        Assert.False(File.Exists(Ruta));
    }

    [Fact(DisplayName = "Un error de uso o un Problema devuelven 1")]
    public async Task Uno()
    {
        Assert.Equal((1, "Comando desconocido: volar"), await Correr("volar"));
        Assert.Equal((1, "No hay ninguna tarea 4"), await Correr("hecha", "4"));
    }

    [Fact(DisplayName = "Un archivo dañado devuelve 2 y no lo pisa")]
    public async Task Dos()
    {
        await File.WriteAllTextAsync(Ruta, "esto no es JSON");
        var (codigo, salida) = await Correr("agregar", "x");
        Assert.Equal(2, codigo);
        Assert.StartsWith("tareas.json está dañado", salida);
        Assert.Equal("esto no es JSON", await File.ReadAllTextAsync(Ruta));
    }
}
