var b = new Boton();
b.Clic += n => Console.WriteLine($"Clic número {n}");
b.Clic += n => { if (n == 3) Console.WriteLine("¡Tres clics!"); };
b.Presionar();
b.Presionar();
b.Presionar();

class Boton
{
    // Declara el evento Clic (Action<int>) y el método Presionar.
    private int clics;
    public event Action<int>? Clic;
    public void Presionar() => Clic?.Invoke(++clics);
}
