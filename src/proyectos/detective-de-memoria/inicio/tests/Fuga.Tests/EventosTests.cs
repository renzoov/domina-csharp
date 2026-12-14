using Fuga;

public class EventosTests
{
    [Fact(DisplayName = "Una vista recibe los avisos mientras vive")]
    public void Recibe()
    {
        var n = new Notificador();
        using var v = new Vista(n);
        n.Avisar();
        n.Avisar();
        Assert.Equal(2, v.Avisos);
    }

    [Fact(DisplayName = "Dispose la desuscribe del notificador")]
    public void Desuscribe()
    {
        var n = new Notificador();
        var v = new Vista(n);
        v.Dispose();
        n.Avisar();
        Assert.Equal(0, n.Suscriptos);
        Assert.Equal(0, v.Avisos);
    }

    [Fact(DisplayName = "Después de Dispose, el recolector puede liberar la vista")]
    public void SeLibera()
    {
        var n = new Notificador();
        var vista = Recolector.Crear(() => { var v = new Vista(n); v.Dispose(); return v; });
        Assert.False(Recolector.SigueVivo(vista), "la vista sigue viva: el evento del notificador la apunta");
        GC.KeepAlive(n);
    }
}
