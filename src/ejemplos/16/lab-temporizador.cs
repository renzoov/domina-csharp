using (new Cronometro("cálculo"))
{
    long suma = 0;
    for (int i = 0; i < 1_000; i++) suma += i;
    Console.WriteLine($"suma = {suma}");
}

// Escribe Cronometro: al crearse escribe «inicio: <nombre>»
// y en Dispose escribe «fin: <nombre>». Que Dispose se pueda llamar dos veces sin repetir el mensaje.
class Cronometro : IDisposable
{
    private readonly string nombre;
    private bool terminado;

    public Cronometro(string nombre)
    {
        this.nombre = nombre;
        Console.WriteLine($"inicio: {nombre}");
    }

    public void Dispose()
    {
        if (terminado) return;
        terminado = true;
        Console.WriteLine($"fin: {nombre}");
    }
}
