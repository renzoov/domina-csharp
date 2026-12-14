namespace Fuga;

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

    // El evento guarda un delegado que apunta a esta vista: mientras esté suscrita, el notificador la mantiene viva.
    public void Dispose() => _notificador.Cambio -= AlCambiar;
}
