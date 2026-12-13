// No hace falta tocar este archivo.
// Elegir() devuelve un número al azar del 1 al 100. Las pruebas ponen números en Fijos para saber
// cuál va a salir (si Fijos tiene algo, sale de ahí).
public static class NumeroSecreto
{
    public static readonly Queue<int> Fijos = new();

    public static int Elegir() => Fijos.Count > 0 ? Fijos.Dequeue() : Random.Shared.Next(1, 101);
}
