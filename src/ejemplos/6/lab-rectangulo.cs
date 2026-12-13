var r = new Rectangulo(4, 2.5);
Console.WriteLine($"Área: {r.Area}");
Console.WriteLine($"Perímetro: {r.Perimetro}");
Console.WriteLine($"¿Es cuadrado? {r.EsCuadrado}");
Console.WriteLine(new Rectangulo(3, 3).EsCuadrado);

// Escribe la clase Rectangulo: un constructor con ancho y alto,
// y las propiedades de solo lectura Area, Perimetro y EsCuadrado.
class Rectangulo(double ancho, double alto)
{
    public double Area => ancho * alto;
    public double Perimetro => 2 * (ancho + alto);
    public bool EsCuadrado => ancho == alto;
}
