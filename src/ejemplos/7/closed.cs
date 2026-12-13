Forma[] formas = [new Circulo(1), new Cuadrado(2)];
foreach (var f in formas)
{
    double area = f switch
    {
        Circulo c => Math.PI * c.Radio * c.Radio,
        Cuadrado q => q.Lado * q.Lado,
    };
    Console.WriteLine($"{f.GetType().Name}: {area:F2}");
}

closed record Forma;
record Circulo(double Radio) : Forma;
record Cuadrado(double Lado) : Forma;
