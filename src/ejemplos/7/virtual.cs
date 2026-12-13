Figura[] figuras = [new Circulo(1), new Rectangulo(2, 3), new Figura()];
foreach (Figura f in figuras)
    Console.WriteLine($"{f.Nombre}: {f.Area():F2}");

class Figura
{
    public virtual string Nombre => "Figura genérica";
    public virtual double Area() => 0;
}

class Circulo(double radio) : Figura
{
    public override string Nombre => "Círculo";
    public override double Area() => Math.PI * radio * radio;
}

class Rectangulo(double ancho, double alto) : Figura
{
    public override string Nombre => "Rectángulo";
    public override double Area() => ancho * alto;
}
