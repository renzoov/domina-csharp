Console.WriteLine(Geometria.AreaCirculo(2));
Console.WriteLine(Geometria.Perimetro(3, 4));

static class Geometria
{
    public static double AreaCirculo(double radio)
    {
        return Math.PI * radio * radio;
    }

    public static double Perimetro(double ancho, double alto) => 2 * (ancho + alto);
}
