string frase = "  hola   mundo  desde   C#  ";
Console.WriteLine(frase.ContarPalabras());
Console.WriteLine("Ada Lovelace".Iniciales());
Console.WriteLine(Textos.ContarPalabras(frase));   // es solo un método estático

int[] notas = [14, 18, 9, 16];
Console.WriteLine(notas.Promedio2());

static class Textos
{
    public static int ContarPalabras(this string s) =>
        s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

    public static string Iniciales(this string s) =>
        string.Concat(s.Split(' ').Select(p => p[0]));
}

static class Numeros
{
    public static double Promedio2(this int[] xs) => Math.Round(xs.Average(), 2);
}
