static class Paso5
{
    static Dictionary<string, List<int>> Curso() => new() { ["Ana"] = [14, 16, 18], ["Beto"] = [11, 8, 12], ["Lucía"] = [17, 18, 17] };
    static string[] Lineas() => Boletin.Reporte(Curso()).Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    [Prueba("Una línea por alumno")]
    static void UnaPorAlumno() => Afirmar.Igual(3, Lineas().Length, "líneas del reporte");

    [Prueba("Va del mejor promedio al peor")]
    static void Orden() => Afirmar.SecuenciaIgual(["Lucía", "Ana", "Beto"], Lineas().Select(l => l.Split(':')[0].Trim()));

    [Prueba("Cada línea tiene el formato «Lucía: 17.3 (aprobado)»")]
    static void Formato()
    {
        Afirmar.Igual("Lucía: 17.3 (aprobado)", Lineas()[0].Trim(), "la primera línea");
        Afirmar.Igual("Ana: 16.0 (aprobado)", Lineas()[1].Trim(), "la segunda línea (con el .0)");
    }

    [Prueba("Marca a los desaprobados")]
    static void Desaprobado() => Afirmar.Igual("Beto: 10.3 (desaprobado)", Lineas()[2].Trim(), "la última línea");
}
