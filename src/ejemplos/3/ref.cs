int puntos = 10;
Duplicar(ref puntos);
Console.WriteLine(puntos);

int a = 1, b = 2;
Intercambiar(ref a, ref b);
Console.WriteLine($"a = {a}, b = {b}");

void Duplicar(ref int n) => n *= 2;

void Intercambiar(ref int x, ref int y)
{
    int temporal = x;
    x = y;
    y = temporal;
}
