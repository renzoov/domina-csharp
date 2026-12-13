public static class Boletin
{
    public static double Promedio(List<int> notas) => notas.Count == 0 ? 0 : notas.Average();

    public static Dictionary<string, double> Promedios(Dictionary<string, List<int>> curso) =>
        curso.ToDictionary(a => a.Key, a => Math.Round(Promedio(a.Value), 1));

    public static string? MejorAlumno(Dictionary<string, List<int>> curso)
    {
        string? mejor = null;
        double nota = double.MinValue;
        foreach (var (nombre, promedio) in Promedios(curso))
            if (promedio > nota) (mejor, nota) = (nombre, promedio);
        return mejor;
    }

    public static List<string> Aprobados(Dictionary<string, List<int>> curso, int notaMinima = 11) =>
        Promedios(curso).Where(p => p.Value >= notaMinima).Select(p => p.Key).Order().ToList();

    public static string Reporte(Dictionary<string, List<int>> curso) =>
        string.Join("\n", Promedios(curso).OrderByDescending(p => p.Value)
            .Select(p => $"{p.Key}: {p.Value:0.0} ({(p.Value >= 11 ? "aprobado" : "desaprobado")})"));
}
