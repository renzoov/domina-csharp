namespace Fuga;

// Tarea 1: una vista dura lo que dura un pedido, pero se suscribe al notificador, que dura para siempre.
public sealed class Vista : IDisposable
{
    private readonly Notificador _notificador;

    // Donde la vista arma su html: 4 KB que viven lo que vive la vista.
    private readonly char[] _borrador = new char[2048];

    public int Avisos { get; private set; }

    public Vista(Notificador notificador)
    {
        _notificador = notificador;
        _notificador.Cambio += AlCambiar;
    }

    private void AlCambiar(object? sender, EventArgs e) { Avisos++; _borrador[0] = '*'; }

    public void Dispose()
    {
        // TODO
    }
}
