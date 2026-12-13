var h = new Horno();
h.Listo = null;
h.Listo?.Invoke();

class Horno
{
    public event Action? Listo;
}
