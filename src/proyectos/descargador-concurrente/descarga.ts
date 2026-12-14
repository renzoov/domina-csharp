import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'Bajar cien páginas una detrás de otra es lento; bajarlas todas a la vez satura al servidor. Vas a escribir un descargador <b>asíncrono</b> que las baja en paralelo pero con un <b>límite</b>, <b>reintenta</b> cuando el servidor falla, corta las que tardan demasiado y se puede <b>cancelar</b> en cualquier momento.',
  ejemplo: `$ dotnet run --project src/Descargador -- https://example.com https://learn.microsoft.com https://no-existe.invalid
✓ https://example.com · 200 · 1256 bytes
✓ https://learn.microsoft.com · 200 · 241873 bytes
✗ https://no-existe.invalid · Error de red: No such host is known.
3 páginas en 0.8 s`,
  aprender: ['async y await', 'Task.WhenAll', 'SemaphoreSlim', 'reintentos con espera', 'CancellationToken', 'HttpClient'],
  comandos: [{ comando: 'dotnet run --project src/Descargador -- https://example.com https://learn.microsoft.com', para: 'Bajar páginas de verdad (Ctrl+C cancela)' }],
  tareas: [
    {
      titulo: 'Una página',
      archivo: 'src/Descargador/Descargador.cs',
      pruebas: 'UnaPaginaTests',
      consigna: '<code>BajarUna</code> pide la página con <code>await http.GetAsync(url, ct)</code> y lee su contenido. Si el código es 2xx devuelve una <code>Pagina</code> con el código y la cantidad de bytes; si no, un <code>Fallo</code> con <code>HTTP 404</code>. Nada de <code>.Result</code> ni <code>.Wait()</code>: el hilo queda libre mientras espera.',
      pistas: [
        '<code>using var respuesta = await http.GetAsync(url, ct);</code> y después <code>var bytes = await respuesta.Content.ReadAsByteArrayAsync(ct);</code>. <code>respuesta.IsSuccessStatusCode</code> te dice si fue 2xx.',
        'El código como número: <code>(int)respuesta.StatusCode</code>. La unión <code>Descarga</code> acepta directamente un <code>new Pagina(...)</code> o un <code>new Fallo(...)</code>.',
      ],
    },
    {
      titulo: 'Todas a la vez',
      archivo: 'src/Descargador/Descargador.cs',
      pruebas: 'TodasTests',
      consigna: '<code>BajarTodas</code> empieza <b>todas</b> las descargas sin esperar a ninguna, y después espera a que terminen. Devuelve los resultados en el mismo orden que las urls, aunque terminen en otro orden.',
      pistas: [
        '<code>var tareas = urls.Select(u =&gt; BajarUna(u, ct));</code> crea una <code>Task</code> por url: cada una empieza al crearse.',
        '<code>await Task.WhenAll(tareas)</code> devuelve un arreglo con los resultados <b>en el orden de las tareas</b>, no en el que terminaron.',
      ],
    },
    {
      titulo: 'Con límite',
      archivo: 'src/Descargador/Descargador.cs',
      pruebas: 'LimiteTests',
      consigna: 'Que nunca haya más de <code>maxSimultaneas</code> descargas al mismo tiempo: las demás esperan su turno. Así no saturas al servidor ni a tu conexión.',
      pistas: [
        'Un <code>SemaphoreSlim</code> es un contador de turnos: <code>private readonly SemaphoreSlim _turnos = new(maxSimultaneas);</code>.',
        'En cada tarea: <code>await _turnos.WaitAsync(ct); try { return await BajarUna(url, ct); } finally { _turnos.Release(); }</code>. El <code>finally</code> devuelve el turno aunque algo falle.',
      ],
    },
    {
      titulo: 'Reintentos',
      archivo: 'src/Descargador/Descargador.cs',
      pruebas: 'ReintentosTests',
      consigna: 'Los errores de red (<code>HttpRequestException</code>) y los 5xx suelen ser pasajeros: reintenta hasta <code>reintentos</code> veces, esperando <code>EsperaInicial</code> la primera vez y el doble cada vez siguiente. Un 4xx no se reintenta: la página no existe. Si se acaban los intentos, devuelve el último fallo.',
      pistas: [
        'Un <code>for (int intento = 0; intento &lt;= reintentos; intento++)</code> alrededor de lo que ya tenías, con <code>if (intento &gt; 0) await Task.Delay(EsperaInicial * Math.Pow(2, intento - 1), ct);</code>.',
        '<code>catch (HttpRequestException e) { ultimo = new Fallo(url, $"Error de red: {e.Message}"); }</code> guarda el fallo y deja que el bucle siga.',
      ],
    },
    {
      titulo: 'Tiempo máximo y cancelación',
      archivo: 'src/Descargador/Descargador.cs',
      pruebas: 'TiempoTests',
      consigna: 'Si una página tarda más que <code>tiempoMaximo</code>, devuelve <code>Tiempo agotado</code> sin esperarla ni frenar a las demás. Pero si quien llamó cancela su <code>CancellationToken</code>, todo se detiene y se lanza <code>OperationCanceledException</code>.',
      pistas: [
        'Un token propio, unido al de quien llamó: <code>using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct); limite.CancelAfter(tiempoMaximo);</code>. Pasa <code>limite.Token</code> a <code>GetAsync</code>.',
        'Las dos cancelaciones lanzan lo mismo. Distíguelas con un filtro: <code>catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return new Fallo(url, "Tiempo agotado"); }</code>. Si fue <code>ct</code>, la excepción sigue de largo.',
      ],
    },
  ],
} satisfies GuiaDescarga;
