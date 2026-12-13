// Paso 3
public class Rectangulo : Figura
{
    public Rectangulo(double ancho, double alto)
    {
    }

    public override string Nombre => "Rectángulo";
    public override double Area() => throw new NotImplementedException();
    public override double Perimetro() => throw new NotImplementedException();
}
