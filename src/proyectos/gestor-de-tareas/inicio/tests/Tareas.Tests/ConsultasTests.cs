using Tareas;
using static Datos;

public class ConsultasTests
{
    private static readonly Tarea[] Todas =
    [
        T(1, "luz", Prioridad.Alta, Hoy.AddDays(2), false, "casa", "plata"),
        T(2, "pan", Prioridad.Baja, null, true, "casa"),
        T(3, "leer", Prioridad.Media, Hoy.AddDays(1), false, "estudio"),
        T(4, "dentista", Prioridad.Alta, Hoy.AddDays(-3), false),
        T(5, "regalo", Prioridad.Media, null, false, "casa"),
        T(6, "informe", Prioridad.Alta, Hoy.AddDays(-1), false, "trabajo"),
    ];

    [Fact(DisplayName = "Filtra las pendientes y por etiqueta")]
    public void Filtra()
    {
        Assert.Equal([1, 3, 4, 5, 6], Ids(Consultas.Filtrar(Todas, new Listar(true, null, Orden.Id))));
        Assert.Equal([1, 2, 5], Ids(Consultas.Filtrar(Todas, new Listar(false, "CASA", Orden.Id))));
    }

    [Fact(DisplayName = "Ordena por vencimiento, sin fecha al final")]
    public void PorVence() => Assert.Equal([4, 6, 3, 1, 2, 5], Ids(Consultas.Filtrar(Todas, new Listar(false, null, Orden.Vence))));

    [Fact(DisplayName = "Ordena por prioridad y después por vencimiento")]
    public void PorPrioridad() => Assert.Equal([4, 6, 1, 3, 5, 2], Ids(Consultas.Filtrar(Todas, new Listar(false, null, Orden.Prioridad))));

    [Fact(DisplayName = "El resumen cuenta pendientes, hechas y vencidas")]
    public void ResumenTest()
    {
        var r = Consultas.Resumir(Todas, Hoy);
        Assert.Equal((5, 1), (r.Pendientes, r.Hechas));
        Assert.Equal([4, 6], Ids(r.Vencidas));
    }

    [Fact(DisplayName = "Cuenta las etiquetas de las pendientes")]
    public void Etiquetas()
    {
        var r = Consultas.Resumir(Todas, Hoy);
        Assert.Equal(new Dictionary<string, int> { ["casa"] = 2, ["plata"] = 1, ["estudio"] = 1, ["trabajo"] = 1 }, r.PorEtiqueta);
    }

    [Theory(DisplayName = "Cuando dice la fecha en palabras")]
    [InlineData(0, "hoy")]
    [InlineData(1, "mañana")]
    [InlineData(-1, "ayer")]
    [InlineData(5, "en 5 días")]
    [InlineData(-12, "hace 12 días")]
    public void CuandoTest(int dias, string esperado) => Assert.Equal(esperado, Consultas.Cuando(Hoy.AddDays(dias), Hoy));
}
