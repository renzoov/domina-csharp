var resumen = ResumirNotas([14, 9, 17, 11, 6, 19]);
Console.WriteLine($"Aprobados: {resumen.Aprobados}, promedio: {resumen.Promedio:F1}");

static Resumen ResumirNotas(IReadOnlyCollection<int> notas)
{
    ArgumentNullException.ThrowIfNull(notas);
    const int NotaAprobatoria = 11;
    return new Resumen(
        Aprobados: notas.Count(n => n >= NotaAprobatoria),
        Promedio: notas.Average());
}

record Resumen(int Aprobados, double Promedio);
