var horno = new Horno();
horno.TemperaturaAlcanzada += (_, e) => Console.WriteLine($"Alarma: {e.Grados} °C");
horno.TemperaturaAlcanzada += AvisarApp;

horno.Calentar(180);

void AvisarApp(object? emisor, TemperaturaEventArgs e) =>
    Console.WriteLine($"App: el horno llegó a {e.Grados} °C");

class TemperaturaEventArgs(int grados) : EventArgs
{
    public int Grados { get; } = grados;
}

class Horno
{
    public event EventHandler<TemperaturaEventArgs>? TemperaturaAlcanzada;

    public void Calentar(int objetivo)
    {
        for (int t = 20; t < objetivo; t += 40)
            Console.WriteLine($"Calentando… {t} °C");
        TemperaturaAlcanzada?.Invoke(this, new TemperaturaEventArgs(objetivo));
    }
}
