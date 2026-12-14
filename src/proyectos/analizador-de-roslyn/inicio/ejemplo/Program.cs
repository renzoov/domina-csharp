// Abre este archivo en tu editor con el analizador terminado: los «async void» quedan subrayados,
// y la bombilla (Ctrl+.) ofrece «Cambiar a async Task».

var boton = new Boton();
boton.Clic += AlHacerClic;
boton.Pulsar();
Guardar();
await Task.Delay(500);

async void Guardar()                                   // DCS001: una función local
{
    await Task.Delay(100);
    Console.WriteLine("Guardado");
}

static async void AlHacerClic(object? sender, EventArgs e)   // bien: es un manejador de eventos
{
    await Task.Delay(50);
    Console.WriteLine("Clic");
}

class Boton
{
    public event EventHandler? Clic;
    public void Pulsar() => Clic?.Invoke(this, EventArgs.Empty);

    public async void Cargar()                         // DCS001
    {
        await Task.Delay(10);
    }

    public void Programar()
    {
        Action tarea = async () => await Task.Delay(10);   // DCS001: una lambda que termina en Action
        tarea();
    }
}
