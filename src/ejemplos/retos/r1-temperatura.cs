// Convierte cada temperatura de Celsius a Fahrenheit (F = C × 9 / 5 + 32)
// y escríbela con un decimal, como en la salida pedida.
double[] celsius = [-10, 0, 21.5, 37, 100];
foreach (double c in celsius)
{
    double f = c * 9 / 5 + 32;
    Console.WriteLine($"{c,6:F1} °C = {f,6:F1} °F");
}
