Celsius hoy = 25;              // implícita: un double se convierte solo
double numero = hoy;           // implícita: y vuelve a ser un double
var f = (Fahrenheit)hoy;       // explícita: hay una cuenta, la pides a propósito

Console.WriteLine($"Hoy: {hoy}, en Fahrenheit: {f}");
Console.WriteLine(numero + 1);
Console.WriteLine($"El agua hierve a {(Celsius)new Fahrenheit(212)}");

// ¡Ojo!: WriteLine tiene una versión para double, y la conversión implícita la hace válida.
// El compilador la prefiere a la de object, así que no se usa tu ToString.
Console.WriteLine(hoy);

readonly record struct Celsius(double Grados)
{
    public static implicit operator Celsius(double grados) => new(grados);
    public static implicit operator double(Celsius c) => c.Grados;
    public static explicit operator Fahrenheit(Celsius c) => new(c.Grados * 9 / 5 + 32);

    public override string ToString() => $"{Grados} °C";
}

readonly record struct Fahrenheit(double Grados)
{
    public static explicit operator Celsius(Fahrenheit f) => new((f.Grados - 32) * 5 / 9);

    public override string ToString() => $"{Grados} °F";
}
