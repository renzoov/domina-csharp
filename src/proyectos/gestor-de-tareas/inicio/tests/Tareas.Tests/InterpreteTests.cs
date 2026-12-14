using Tareas;

public class InterpreteTests
{
    [Fact(DisplayName = "agregar con título y nada más")]
    public void AgregarSimple()
    {
        var a = Assert.IsType<Agregar>(Interprete.Leer(["agregar", "Comprar pan"]).Value);
        Assert.Equal(("Comprar pan", Prioridad.Media, (DateOnly?)null), (a.Titulo, a.Prioridad, a.Vence));
        Assert.Empty(a.Etiquetas);
    }

    [Fact(DisplayName = "agregar con prioridad, vencimiento y etiquetas")]
    public void AgregarCompleto()
    {
        var a = Assert.IsType<Agregar>(Interprete.Leer(["agregar", "Pagar la luz", "--prioridad", "ALTA", "--vence", "2026-12-15", "--etiqueta", "casa", "--etiqueta", "#Plata"]).Value);
        Assert.Equal(Prioridad.Alta, a.Prioridad);
        Assert.Equal(new DateOnly(2026, 12, 15), a.Vence);
        Assert.Equal(["casa", "plata"], a.Etiquetas);
    }

    [Theory(DisplayName = "hecha y borrar llevan un id")]
    [InlineData("hecha", "3")]
    [InlineData("borrar", "12")]
    public void ConId(string comando, string id)
    {
        Comando c = Interprete.Leer([comando, id]);
        Assert.True(c is Completar { Id: 3 } || c is Borrar { Id: 12 }, $"leyó {c.Value}");
    }

    [Fact(DisplayName = "listar con sus opciones")]
    public void ListarTest()
    {
        Assert.Equal(new Listar(false, null, Orden.Id), Interprete.Leer(["listar"]).Value);
        Assert.Equal(new Listar(true, "casa", Orden.Prioridad), Interprete.Leer(["listar", "--orden", "prioridad", "--pendientes", "--etiqueta", "casa"]).Value);
    }

    [Theory(DisplayName = "Explica cada error de uso")]
    [InlineData("Falta el título", "agregar")]
    [InlineData("Prioridad desconocida: urgente", "agregar", "x", "--prioridad", "urgente")]
    [InlineData("Fecha inválida: 15/12/2026", "agregar", "x", "--vence", "15/12/2026")]
    [InlineData("Falta el valor de --vence", "agregar", "x", "--vence")]
    [InlineData("Opción desconocida: --color", "agregar", "x", "--color", "rojo")]
    [InlineData("El id tiene que ser un número", "hecha", "tres")]
    [InlineData("Falta el id", "borrar")]
    [InlineData("Orden desconocido: fecha", "listar", "--orden", "fecha")]
    [InlineData("Comando desconocido: editar", "editar", "1")]
    public void Errores(string mensaje, params string[] args) =>
        Assert.Equal(new ErrorDeUso(mensaje), Interprete.Leer(args).Value);

    [Fact(DisplayName = "Sin argumentos, muestra el uso")]
    public void SinArgs() => Assert.Equal(new ErrorDeUso(Interprete.Uso), Interprete.Leer([]).Value);
}
