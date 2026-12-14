namespace Descargador;

public class Descargador(HttpClient http, int maxSimultaneas = 4, int reintentos = 2, TimeSpan? tiempoMaximo = null)
{
    private readonly SemaphoreSlim _turnos = new(maxSimultaneas);

    public TimeSpan EsperaInicial { get; init; } = TimeSpan.FromMilliseconds(200);

    public async Task<Descarga> BajarUna(string url, CancellationToken ct = default)
    {
        Fallo ultimo = new(url, "sin intentos");
        for (int intento = 0; intento <= reintentos; intento++)
        {
            if (intento > 0) await Task.Delay(EsperaInicial * Math.Pow(2, intento - 1), ct);

            using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct);
            if (tiempoMaximo is { } t) limite.CancelAfter(t);
            try
            {
                using var respuesta = await http.GetAsync(url, limite.Token);
                var bytes = await respuesta.Content.ReadAsByteArrayAsync(limite.Token);
                if (respuesta.IsSuccessStatusCode) return new Pagina(url, (int)respuesta.StatusCode, bytes.Length);
                ultimo = new Fallo(url, $"HTTP {(int)respuesta.StatusCode}");
                if ((int)respuesta.StatusCode < 500) return ultimo;
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                return new Fallo(url, "Tiempo agotado");
            }
            catch (HttpRequestException e)
            {
                ultimo = new Fallo(url, $"Error de red: {e.Message}");
            }
        }
        return ultimo;
    }

    public async Task<List<Descarga>> BajarTodas(IEnumerable<string> urls, CancellationToken ct = default)
    {
        var tareas = urls.Select(async url =>
        {
            await _turnos.WaitAsync(ct);
            try { return await BajarUna(url, ct); }
            finally { _turnos.Release(); }
        });
        return [.. await Task.WhenAll(tareas)];
    }
}
