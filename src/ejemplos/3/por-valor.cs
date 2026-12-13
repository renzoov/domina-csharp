int puntos = 10;
Duplicar(puntos);
Console.WriteLine(puntos);

void Duplicar(int n)
{
    n *= 2;
    Console.WriteLine($"Dentro: {n}");
}
