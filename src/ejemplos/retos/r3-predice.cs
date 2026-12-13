int x = 3, y = 4;
Probar(x, ref y, out int z);
Console.WriteLine($"{x} {y} {z}");
Console.WriteLine(Texto.Doble(2));
Console.WriteLine(Texto.Doble(2.5));
Console.WriteLine(Texto.Doble("2"));

void Probar(int a, ref int b, out int c)
{
    a *= 10;
    b *= 10;
    c = a + b;
}

static class Texto
{
    public static string Doble(int n) => $"int {n * 2}";
    public static string Doble(double n) => $"double {n * 2}";
    public static string Doble(string s) => $"string {s + s}";
}
