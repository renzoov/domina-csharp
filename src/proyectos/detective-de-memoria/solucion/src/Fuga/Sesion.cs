namespace Fuga;

public sealed class Sesion : IDisposable
{
    private readonly Timer _reloj;

    public int Revisiones { get; private set; }

    public Sesion(TimeSpan cadaCuanto)
    {
        _reloj = new Timer(_ => Revisiones++, null, cadaCuanto, cadaCuanto);
    }

    // La cola de timers del runtime apunta al Timer, el Timer a la lambda y la lambda a esta sesión.
    public void Dispose() => _reloj.Dispose();
}
