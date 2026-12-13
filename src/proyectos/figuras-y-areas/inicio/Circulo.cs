// Paso 2
public class Circulo : Figura
{
    public Circulo(double radio)
    {
        // Guarda el radio (y revisa que sea mayor que 0).
    }

    public override string Nombre => "Círculo";
    public override double Area() => throw new NotImplementedException();
    public override double Perimetro() => throw new NotImplementedException();
}
