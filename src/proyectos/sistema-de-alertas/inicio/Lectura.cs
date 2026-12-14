// Lo que publica un sensor cada vez que mide.
public record Lectura(string Sensor, double Valor);

// Un IDisposable que hace algo al desecharse (una sola vez).
public sealed class Baja(Action alDesechar) : IDisposable
{
    private Action? _accion = alDesechar;

    public void Dispose()
    {
        _accion?.Invoke();
        _accion = null;
    }
}
