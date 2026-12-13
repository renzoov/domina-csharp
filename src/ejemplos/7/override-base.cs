new Notificacion().Enviar("Hola");
new NotificacionUrgente().Enviar("Servidor caído");

class Notificacion
{
    public virtual void Enviar(string texto) => Console.WriteLine($"Mensaje: {texto}");
}

class NotificacionUrgente : Notificacion
{
    public override void Enviar(string texto)
    {
        Console.WriteLine("¡URGENTE!");
        base.Enviar(texto.ToUpper());
    }
}
