Console.WriteLine(Informe([18, 7, 15, 11, 20]));

string Informe(int[] notas)
{
    int aprobadas = 0;
    foreach (int n in notas)
        if (Aprobo(n)) aprobadas++;
    return $"{aprobadas} de {notas.Length} aprobadas";

    // Solo existe dentro de Informe
    static bool Aprobo(int nota) => nota >= 11;
}
