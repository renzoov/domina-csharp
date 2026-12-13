Console.WriteLine(Mostrar.Valor(5));

static class Mostrar
{
    public static string Valor(long n) => "long";
    public static string Valor(double n) => "double";
    public static string Valor(int n, int veces = 1) => "int con opcional";
}
