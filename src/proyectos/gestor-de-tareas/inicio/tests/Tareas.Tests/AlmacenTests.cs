using Tareas;
using static Datos;

public sealed class AlmacenTests : IDisposable
{
    private readonly string _carpeta = Directory.CreateTempSubdirectory("tareas-").FullName;
    private string Ruta => Path.Combine(_carpeta, "tareas.json");
    public void Dispose() => Directory.Delete(_carpeta, recursive: true);

    [Fact(DisplayName = "Lo que se guarda, se carga igual")]
    public async Task IdaYVuelta()
    {
        var almacen = new Almacen(Ruta);
        await almacen.GuardarAsync(Con(T(1, "luz", Prioridad.Alta, Hoy, false, "casa"), T(7, "pan", Prioridad.Baja, null, true)));
        var t = (await almacen.CargarAsync()).Tareas;
        Assert.Equal([1, 7], Ids(t));
        Assert.Equal(("luz", Prioridad.Alta, (DateOnly?)Hoy, false), (t[0].Titulo, t[0].Prioridad, t[0].Vence, t[0].Hecha));
        Assert.Equal(["casa"], t[0].Etiquetas);
        Assert.Equal((Prioridad.Baja, (DateOnly?)null, true), (t[1].Prioridad, t[1].Vence, t[1].Hecha));
    }

    [Fact(DisplayName = "Si el archivo no existe, el tablero está vacío")]
    public async Task NoExiste() => Assert.Empty((await new Almacen(Ruta).CargarAsync()).Tareas);

    [Fact(DisplayName = "El JSON se lee: camelCase, prioridad en palabras, fecha AAAA-MM-DD")]
    public async Task Legible()
    {
        await new Almacen(Ruta).GuardarAsync(Con(T(1, "luz", Prioridad.Alta, new DateOnly(2026, 12, 15))));
        var json = await File.ReadAllTextAsync(Ruta);
        Assert.Contains("\"titulo\": \"luz\"", json);
        Assert.Contains("\"prioridad\": \"alta\"", json);
        Assert.Contains("\"vence\": \"2026-12-15\"", json);
    }

    [Fact(DisplayName = "Guarda en un temporal y lo mueve: no quedan restos")]
    public async Task Atomico()
    {
        var almacen = new Almacen(Ruta);
        await almacen.GuardarAsync(Con(T(1, "a")));
        await almacen.GuardarAsync(Con(T(1, "a"), T(2, "b")));
        Assert.Equal(["tareas.json"], Directory.GetFiles(_carpeta).Select(Path.GetFileName));
    }

    [Fact(DisplayName = "Un archivo dañado lanza InvalidDataException")]
    public async Task Danado()
    {
        await File.WriteAllTextAsync(Ruta, "[{ \"id\": 1, \"titulo\": ");
        var e = await Assert.ThrowsAsync<InvalidDataException>(() => new Almacen(Ruta).CargarAsync());
        Assert.StartsWith("tareas.json está dañado", e.Message);
    }
}
