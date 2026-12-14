namespace Muestra;

public interface IFigura
{
    double Area();
}

public record Circulo(double Radio) : IFigura
{
    public double Area() => Math.PI * Radio * Radio;
}

public struct Punto
{
    public int X;
    public int Y;
}

public enum Color { Rojo, Verde, Azul }

public static class Calculadora
{
    public static int Sumar(int a, int b) => a + b;

    public static int Factorial(int n)
    {
        int resultado = 1;
        for (int i = 2; i <= n; i++) resultado *= i;
        return resultado;
    }

    public static string Saludo(string nombre) => "Hola, " + nombre;
}

// Lo que Native AOT no puede ver de antemano: tipos que se eligen con un texto mientras corre.
public static class Fabrica
{
    public static object? Crear(string tipo) => Activator.CreateInstance(Type.GetType(tipo)!);

    public static object Lista(Type tipo) => Activator.CreateInstance(typeof(List<>).MakeGenericType(tipo))!;
}
