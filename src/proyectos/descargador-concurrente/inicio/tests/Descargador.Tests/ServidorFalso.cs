using System.Net;
using System.Collections.Concurrent;

// Un servidor de mentira para HttpClient: cada url tiene una demora y una lista de respuestas
// (la última se repite). Cuenta los pedidos y cuántos hubo a la vez como máximo.
public sealed class ServidorFalso : HttpMessageHandler
{
    private readonly ConcurrentDictionary<string, (TimeSpan Demora, Queue<Func<HttpResponseMessage>> Respuestas)> _rutas = new();
    private readonly ConcurrentDictionary<string, int> _pedidos = new();
    private int _ahora, _maximo;

    public int MaximoALaVez => _maximo;
    public int Pedidos(string url) => _pedidos.GetValueOrDefault(url);

    public ServidorFalso Responde(string url, int milisegundos, params Func<HttpResponseMessage>[] respuestas)
    {
        _rutas[url] = (TimeSpan.FromMilliseconds(milisegundos), new Queue<Func<HttpResponseMessage>>(respuestas));
        return this;
    }

    public static Func<HttpResponseMessage> Ok(int bytes = 10) => () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[bytes]) };
    public static Func<HttpResponseMessage> Codigo(int codigo) => () => new HttpResponseMessage((HttpStatusCode)codigo) { Content = new StringContent("") };
    public static Func<HttpResponseMessage> SinRed => () => throw new HttpRequestException("se cortó la conexión");

    public HttpClient Cliente() => new(this);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage pedido, CancellationToken ct)
    {
        var url = pedido.RequestUri!.ToString();
        _pedidos.AddOrUpdate(url, 1, (_, n) => n + 1);
        int ahora = Interlocked.Increment(ref _ahora);
        int max;
        while (ahora > (max = Volatile.Read(ref _maximo)) && Interlocked.CompareExchange(ref _maximo, ahora, max) != max) { }
        try
        {
            if (!_rutas.TryGetValue(url, out var ruta)) return Codigo(404)();
            await Task.Delay(ruta.Demora, ct);
            Func<HttpResponseMessage> respuesta;
            lock (ruta.Respuestas) respuesta = ruta.Respuestas.Count > 1 ? ruta.Respuestas.Dequeue() : ruta.Respuestas.Peek();
            return respuesta();
        }
        finally { Interlocked.Decrement(ref _ahora); }
    }
}
