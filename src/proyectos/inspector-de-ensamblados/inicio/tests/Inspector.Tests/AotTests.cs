using Inspeccion;

public class AotTests
{
    [Fact(DisplayName = "Encuentra cada llamada que Native AOT no puede resolver")]
    public void Encuentra()
    {
        using var i = Muestras.Abrir();
        Assert.Equal(
        [
            new Aviso("Muestra.Fabrica.Crear", "System.Type.GetType"),
            new Aviso("Muestra.Fabrica.Crear", "System.Activator.CreateInstance"),
            new Aviso("Muestra.Fabrica.Lista", "System.Type.MakeGenericType"),
            new Aviso("Muestra.Fabrica.Lista", "System.Activator.CreateInstance"),
        ], i.ProblemasParaAot());
    }

    [Fact(DisplayName = "Tu propio inspector no tiene ninguna")]
    public void ElInspector()
    {
        using var i = new Inspector(typeof(Inspector).Assembly.Location);
        Assert.Empty(i.ProblemasParaAot());
    }
}
