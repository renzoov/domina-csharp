var boton = new Boton();
Task<string> primerClic = EsperarClicAsync(boton);

_ = Task.Run(async () =>
{
    await Task.Delay(100);
    boton.Presionar("aceptar");
});

Console.WriteLine("Esperando el clic…");
Console.WriteLine($"El usuario presionó: {await primerClic}");

static Task<string> EsperarClicAsync(Boton b)
{
    var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    void Manejador(string quien)
    {
        b.Clic -= Manejador;
        tcs.TrySetResult(quien);
    }
    b.Clic += Manejador;
    return tcs.Task;
}

class Boton
{
    public event Action<string>? Clic;
    public void Presionar(string quien) => Clic?.Invoke(quien);
}
