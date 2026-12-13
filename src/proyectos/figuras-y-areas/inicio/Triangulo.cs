// Paso 3: el área con la fórmula de Herón.
public class Triangulo : Figura
{
    public Triangulo(double a, double b, double c)
    {
    }

    public override string Nombre => "Triángulo";
    public override double Area() => throw new NotImplementedException();
    public override double Perimetro() => throw new NotImplementedException();
}
