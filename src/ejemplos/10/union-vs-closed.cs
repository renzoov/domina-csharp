// Mismo problema, tres herramientas
Console.WriteLine(Color(Semaforo.Rojo));
Console.WriteLine(Area(new Cuadrado(3)));
Console.WriteLine(Mostrar(42));

string Color(Semaforo s) => s switch
{
    Semaforo.Rojo => "deténgase",
    Semaforo.Amarillo => "precaución",
    Semaforo.Verde => "avance",
    _ => throw new ArgumentOutOfRangeException(nameof(s)),   // un enum es un número: hace falta
};

double Area(Figura f) => f switch
{
    Circulo c => Math.PI * c.Radio * c.Radio,
    Cuadrado q => q.Lado * q.Lado,
};

string Mostrar(TextoONumero x) => x switch
{
    string s => $"«{s}»",
    int n => $"#{n}",
    null => "-",
};

enum Semaforo { Rojo, Amarillo, Verde }

closed record Figura;
record Circulo(double Radio) : Figura;
record Cuadrado(double Lado) : Figura;

union TextoONumero(string, int);
