namespace Fuga;

// Tarea 2: cada sesión revisa algo cada tanto con un Timer.
public sealed class Sesion : IDisposable
{
    private readonly Timer _reloj;

    public int Revisiones { get; private set; }

    public Sesion(TimeSpan cadaCuanto)
    {
        _reloj = new Timer(_ => Revisiones++, null, cadaCuanto, cadaCuanto);
    }

    public void Dispose()
    {
        // TODO
    }
}
