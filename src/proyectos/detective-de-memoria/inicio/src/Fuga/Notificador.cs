namespace Fuga;

// Vive todo lo que vive el servidor y avisa a todas las vistas cuando algo cambia.
public sealed class Notificador
{
    public event EventHandler? Cambio;

    public void Avisar() => Cambio?.Invoke(this, EventArgs.Empty);

    public int Suscriptos => Cambio?.GetInvocationList().Length ?? 0;
}
