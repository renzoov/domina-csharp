var t = new Termometro();
t.Celsius = 25;
Console.WriteLine($"{t.Celsius} °C = {t.Fahrenheit} °F");

try
{
    t.Celsius = -300;
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("No existe una temperatura menor que el cero absoluto");
}
Console.WriteLine($"Sigue en {t.Celsius} °C");

class Termometro
{
    private double celsius;

    public double Celsius
    {
        get => celsius;
        set
        {
            if (value < -273.15) throw new ArgumentOutOfRangeException(nameof(value));
            celsius = value;
        }
    }

    public double Fahrenheit => celsius * 9 / 5 + 32;    // solo lectura, calculada
}
