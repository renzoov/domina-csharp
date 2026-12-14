using Fuga;

public class TimerTests
{
    [Fact(DisplayName = "La sesión revisa mientras vive")]
    public async Task Revisa()
    {
        using var s = new Sesion(TimeSpan.FromMilliseconds(20));
        await Task.Delay(300);
        Assert.True(s.Revisiones >= 2, $"revisó {s.Revisiones} veces en 300 ms");
    }

    [Fact(DisplayName = "Después de Dispose deja de revisar")]
    public async Task Para()
    {
        var s = new Sesion(TimeSpan.FromMilliseconds(20));
        await Task.Delay(100);
        s.Dispose();
        await Task.Delay(60);
        int antes = s.Revisiones;
        await Task.Delay(200);
        Assert.Equal(antes, s.Revisiones);
    }

    [Fact(DisplayName = "Después de Dispose, el recolector puede liberar la sesión")]
    public void SeLibera()
    {
        var sesion = Recolector.Crear(() => { var s = new Sesion(TimeSpan.FromMinutes(5)); s.Dispose(); return s; });
        Assert.False(Recolector.SigueVivo(sesion), "la sesión sigue viva: el Timer la apunta desde su lambda");
    }
}
