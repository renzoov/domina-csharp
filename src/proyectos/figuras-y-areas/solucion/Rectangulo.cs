public class Rectangulo : Figura
{
    private readonly double _ancho, _alto;

    public Rectangulo(double ancho, double alto)
    {
        if (ancho <= 0 || alto <= 0) throw new ArgumentException("Los lados tienen que ser mayores que 0");
        (_ancho, _alto) = (ancho, alto);
    }

    public override string Nombre => "Rectángulo";
    public override double Area() => _ancho * _alto;
    public override double Perimetro() => 2 * (_ancho + _alto);
}
