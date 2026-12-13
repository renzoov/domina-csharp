var miPerro = new Perro();
miPerro.Nombre = "Firulais";
miPerro.Edad = 3;
miPerro.Ladrar();

var otro = new Perro { Nombre = "Toby", Edad = 7 };
otro.Ladrar();
otro.CumplirAnios();
Console.WriteLine($"{otro.Nombre} ahora tiene {otro.Edad}");

class Perro
{
    public string Nombre = "";
    public int Edad;

    public void Ladrar() => Console.WriteLine($"{Nombre} dice: ¡guau!");
    public void CumplirAnios() => Edad++;
}
