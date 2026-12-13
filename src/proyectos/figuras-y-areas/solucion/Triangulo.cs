public class Triangulo : Figura
{
    private readonly double _a, _b, _c;

    public Triangulo(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0) throw new ArgumentException("Los lados tienen que ser mayores que 0");
        if (a >= b + c || b >= a + c || c >= a + b) throw new ArgumentException("Esos lados no forman un triángulo");
        (_a, _b, _c) = (a, b, c);
    }

    public override string Nombre => "Triángulo";

    public override double Area()
    {
        double s = (_a + _b + _c) / 2;
        return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));
    }

    public override double Perimetro() => _a + _b + _c;
}
