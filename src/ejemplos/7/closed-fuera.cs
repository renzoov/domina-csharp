Forma f = new Circulo(1);
string tipo = f switch
{
    Circulo => "círculo",
};
Console.WriteLine(tipo);

closed record Forma;
record Circulo(double Radio) : Forma;
record Cuadrado(double Lado) : Forma;
