namespace Fuga;

public record Pedido(int Numero, string Ruta);

// Usa todas las piezas, como un servidor de verdad. No hace falta cambiarlo.
public sealed class Servidor
{
    private readonly Notificador _notificador = new();
    private readonly Cache<string, string> _paginas = new(capacidad: 100);

    public int Atendidos { get; private set; }
    public int Suscriptos => _notificador.Suscriptos;
    public int EnCache => _paginas.Count;

    public void Atender(Stream salida)
    {
        int numero = ++Atendidos;
        var pedido = new Pedido(numero, $"/productos/{numero % 5000}");
        Etiquetas.Poner(pedido, $"pedido #{numero}");

        using var vista = new Vista(_notificador);
        using var sesion = new Sesion(TimeSpan.FromMinutes(5));
        var html = _paginas.Obtener(pedido.Ruta, () => $"<h1>Producto {pedido.Ruta}</h1>");
        Respuesta.Escribir(salida, 120_000, html);
        _notificador.Avisar();
    }
}
