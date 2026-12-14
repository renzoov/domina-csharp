namespace ColaDeTrabajos;

// Tarea 1: un contador que se puede usar desde muchos hilos a la vez sin perder ninguna suma.
public class Contador
{
    private int _valor;

    public int Valor => Volatile.Read(ref _valor);

    // TODO: «_valor++» lee, suma y escribe en tres pasos: dos hilos pueden leer el mismo valor.
    public void Incrementar() => _valor++;

    // TODO
    public void Sumar(int cantidad) => throw new NotImplementedException();
}
