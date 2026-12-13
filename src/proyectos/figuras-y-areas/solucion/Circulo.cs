public class Circulo : Figura
{
    private readonly double _radio;

    public Circulo(double radio)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(radio, 0);
        _radio = radio;
    }

    public override string Nombre => "Círculo";
    public override double Area() => Math.PI * _radio * _radio;
    public override double Perimetro() => 2 * Math.PI * _radio;
}
