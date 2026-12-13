Animal[] animales = [new Perro("Toby"), new Gato("Mishi"), new Vaca("Lola")];
foreach (var a in animales)
    Console.WriteLine(a.Presentarse());

abstract class Animal(string nombre)
{
    public string Nombre { get; } = nombre;
    public abstract string Sonido();
    public string Presentarse() => $"{Nombre} hace {Sonido()}";
}

// Escribe Perro, Gato y Vaca: cada uno hereda de Animal y devuelve su sonido.
class Perro(string nombre) : Animal(nombre) { public override string Sonido() => "guau"; }
class Gato(string nombre) : Animal(nombre) { public override string Sonido() => "miau"; }
class Vaca(string nombre) : Animal(nombre) { public override string Sonido() => "muu"; }
