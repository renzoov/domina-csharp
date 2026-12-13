var (aprobados, mejor, promedio) = Resumen([15, 9, 18, 11, 7, 20]);
Console.WriteLine($"Aprobados: {aprobados}");
Console.WriteLine($"Mejor nota: {mejor}");
Console.WriteLine($"Promedio: {promedio:F2}");

// Devuelve cuántas notas son >= 11, la nota más alta y el promedio.
(int Aprobados, int Mejor, double Promedio) Resumen(params int[] notas)
{
    int aprobados = 0, mejor = notas[0], suma = 0;
    foreach (int n in notas)
    {
        if (n >= 11) aprobados++;
        if (n > mejor) mejor = n;
        suma += n;
    }
    return (aprobados, mejor, (double)suma / notas.Length);
}
