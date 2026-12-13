// Una figura de prueba: así se puede probar Describir() antes de tener figuras propias.
sealed class CuadradoDePrueba(double lado) : Figura
{
    public override string Nombre => "Cuadrado";
    public override double Area() => lado * lado;
    public override double Perimetro() => 4 * lado;
}

static class Paso1
{
    [Prueba("Describe nombre, área y perímetro")]
    static void Describe() => Afirmar.Igual("Cuadrado: área 4.00, perímetro 8.00", new CuadradoDePrueba(2).Describir());

    [Prueba("Usa dos decimales")]
    static void Decimales() => Afirmar.Igual("Cuadrado: área 2.25, perímetro 6.00", new CuadradoDePrueba(1.5).Describir(), "un cuadrado de lado 1.5");

    [Prueba("Redondea lo que sobra")]
    static void Redondea() => Afirmar.Igual("Cuadrado: área 0.11, perímetro 1.33", new CuadradoDePrueba(1.0 / 3).Describir(), "un cuadrado de lado 1/3");
}
