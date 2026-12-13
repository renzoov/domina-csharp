Console.WriteLine(Promedio(8, 9));
Console.WriteLine(Promedio(5, 7, 10, 2));
Console.WriteLine(Promedio());

int[] notas = [14, 16, 18];
Console.WriteLine(Promedio(notas));

double Promedio(params int[] numeros)
{
    if (numeros.Length == 0) return 0;
    int suma = 0;
    foreach (int n in numeros) suma += n;
    return (double)suma / numeros.Length;
}
