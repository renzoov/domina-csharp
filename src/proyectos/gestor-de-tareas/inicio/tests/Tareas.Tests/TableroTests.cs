using Tareas;
using static Datos;

public class TableroTests
{
    private static Tablero Cambiado(Salida s) => Assert.IsType<Cambio>(s.Value).Tablero;

    [Fact(DisplayName = "Agregar le da el próximo id")]
    public void Agrega()
    {
        var s = Con(T(1, "a"), T(4, "b")).Aplicar(new Agregar("Nueva", Prioridad.Alta, Hoy, ["x"]));
        var c = Assert.IsType<Cambio>(s.Value);
        var t = c.Tablero.Tareas.Last();
        Assert.Equal((5, "Nueva", Prioridad.Alta, false), (t.Id, t.Titulo, t.Prioridad, t.Hecha));
        Assert.Equal("Agregada la tarea 5: Nueva", c.Mensaje);
    }

    [Fact(DisplayName = "Completar marca la tarea como hecha")]
    public void Completa()
    {
        var s = Con(T(1, "a"), T(2, "b")).Aplicar(new Completar(2));
        Assert.Equal("Hecha la tarea 2: b", Assert.IsType<Cambio>(s.Value).Mensaje);
        Assert.Equal([false, true], Cambiado(s).Tareas.Select(t => t.Hecha));
    }

    [Fact(DisplayName = "Borrar la saca del tablero")]
    public void BorraTest()
    {
        var s = Con(T(1, "a"), T(2, "b"), T(3, "c")).Aplicar(new Borrar(2));
        Assert.Equal([1, 3], Ids(Cambiado(s).Tareas));
        Assert.Equal("Borrada la tarea 2: b", Assert.IsType<Cambio>(s.Value).Mensaje);
    }

    [Fact(DisplayName = "El tablero original no cambia")]
    public void Inmutable()
    {
        var antes = Con(T(1, "a"));
        antes.Aplicar(new Completar(1));
        antes.Aplicar(new Agregar("b", Prioridad.Media, null, []));
        Assert.Single(antes.Tareas);
        Assert.False(antes.Tareas[0].Hecha);
    }

    [Theory(DisplayName = "Lo que no se puede, es un Problema")]
    [InlineData(9, false, "No hay ninguna tarea 9")]
    [InlineData(1, false, "La tarea 1 ya estaba hecha")]
    [InlineData(9, true, "No hay ninguna tarea 9")]
    public void Problemas(int id, bool borrar, string mensaje)
    {
        var tablero = Con(T(1, "a", hecha: true));
        var s = borrar ? tablero.Aplicar(new Borrar(id)) : tablero.Aplicar(new Completar(id));
        Assert.Equal(new Problema(mensaje), s.Value);
    }
}
