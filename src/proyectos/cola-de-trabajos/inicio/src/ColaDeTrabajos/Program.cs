using System.Diagnostics;
using ColaDeTrabajos;

var cola = new ColaDeTrabajos.ColaDeTrabajos(capacidad: 50);
var reloj = Stopwatch.StartNew();

// Cuatro productores, cada uno con sus 500 trabajos.
var productores = Enumerable.Range(0, 4).Select(p => Task.Run(async () =>
{
    for (int i = 1; i <= 500; i++) await cola.Encolar(new Trabajo(p * 500 + i));
})).ToArray();
_ = Task.WhenAll(productores).ContinueWith(_ => cola.Cerrar());

// Cuatro consumidores. Uno de cada cien trabajos falla.
var resumen = await cola.Procesar(4, async (t, ct) =>
{
    await Task.Delay(2, ct);
    if (t.Id % 100 == 0) throw new InvalidOperationException($"el trabajo {t.Id} falló");
});

Console.WriteLine("4 productores encolaron 2000 trabajos");
Console.WriteLine($"4 consumidores procesaron {resumen.Procesados} en {reloj.Elapsed.TotalSeconds:0.0} s");
Console.WriteLine($"Fallaron {resumen.Fallidos.Count}: {string.Join(", ", resumen.Fallidos.Take(3))}, …");
Console.WriteLine($"En espera, como máximo: {cola.MaximoEnEspera} (capacidad 50)");
