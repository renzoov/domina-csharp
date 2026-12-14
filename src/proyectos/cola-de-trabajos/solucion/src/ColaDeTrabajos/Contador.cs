namespace ColaDeTrabajos;

public class Contador
{
    private int _valor;

    public int Valor => Volatile.Read(ref _valor);

    public void Incrementar() => Interlocked.Increment(ref _valor);

    public void Sumar(int cantidad) => Interlocked.Add(ref _valor, cantidad);
}
