using System.Threading.Channels;

namespace ColaDeTrabajos;

public sealed class ColaDeTrabajos
{
    // Tarea 4: con capacidad, un Channel acotado: cuando está lleno, Encolar espera a que haya lugar.
    private readonly Channel<Trabajo> _canal;
    private int _maximoEnEspera;

    public ColaDeTrabajos(int capacidad = 100)
    {
        // TODO (tarea 4): usa la capacidad.
        _canal = Channel.CreateUnbounded<Trabajo>();
    }

    // Cuántos trabajos hubo esperando en la cola, como máximo (para las pruebas de la tarea 4).
    public int MaximoEnEspera => Volatile.Read(ref _maximoEnEspera);

    private void AnotarEspera()
    {
        int ahora = _canal.Reader.Count, max;
        while (ahora > (max = Volatile.Read(ref _maximoEnEspera)) && Interlocked.CompareExchange(ref _maximoEnEspera, ahora, max) != max) { }
    }

    // Tarea 2: deja un trabajo en la cola (y llama a AnotarEspera después de escribirlo).
    public async ValueTask Encolar(Trabajo trabajo, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 2: avisa que no habrá más trabajos. Los consumidores terminan cuando la cola se vacía.
    public void Cerrar()
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tareas 2, 3 y 5: arranca «consumidores» tareas que toman trabajos de la cola y llaman a «trabajar»,
    // y espera a que todas terminen. Un trabajo que lanza una excepción va a Fallidos; los demás siguen.
    public async Task<Resumen> Procesar(int consumidores, Func<Trabajo, CancellationToken, Task> trabajar, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }
}
