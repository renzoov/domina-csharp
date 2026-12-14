namespace Descargador;

public class Descargador(HttpClient http, int maxSimultaneas = 4, int reintentos = 2, TimeSpan? tiempoMaximo = null)
{
    // Cuánto esperar antes del primer reintento (después, el doble cada vez). Las pruebas lo achican.
    public TimeSpan EsperaInicial { get; init; } = TimeSpan.FromMilliseconds(200);

    // Tarea 1: baja una página. Si responde bien (2xx), una Pagina con el código y cuántos bytes trajo;
    // si no, un Fallo con el motivo: «HTTP 404».
    // Tarea 4: reintenta los errores de red (HttpRequestException → «Error de red: mensaje») y los 5xx.
    // Tarea 5: si tarda más que tiempoMaximo, un Fallo «Tiempo agotado». Si cancelan el token, lanza.
    public async Task<Descarga> BajarUna(string url, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 2: baja todas a la vez y devuelve los resultados en el mismo orden que las urls.
    // Tarea 3: nunca más de maxSimultaneas al mismo tiempo.
    public async Task<List<Descarga>> BajarTodas(IEnumerable<string> urls, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }
}
