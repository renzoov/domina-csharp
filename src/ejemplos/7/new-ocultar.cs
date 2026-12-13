Animal a = new Gato();
Gato g = new Gato();
a.Sonido();
g.Sonido();
a.Describir();
g.Describir();

class Animal
{
    public virtual void Sonido() => Console.WriteLine("…");
    public void Describir() => Console.WriteLine("Soy un animal");
}

class Gato : Animal
{
    public override void Sonido() => Console.WriteLine("Miau");
    public new void Describir() => Console.WriteLine("Soy un gato");
}
