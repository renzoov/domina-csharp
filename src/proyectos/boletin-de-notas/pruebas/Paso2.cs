static class Paso2
{
    static Dictionary<string, List<int>> Curso() => new() { ["Ana"] = [14, 16, 18], ["Lucía"] = [17, 18, 17] };

    [Prueba("Tiene un promedio por alumno")]
    static void UnoPorAlumno() => Afirmar.Igual(2, Boletin.Promedios(Curso()).Count, "alumnos en el resultado");

    [Prueba("Calcula el promedio de cada uno")]
    static void Ana() => Afirmar.Igual(16.0, Boletin.Promedios(Curso())["Ana"], "el promedio de Ana");

    [Prueba("Redondea a un decimal")]
    static void Lucia() => Afirmar.Igual(17.3, Boletin.Promedios(Curso())["Lucía"], "el promedio de Lucía (17, 18, 17)");
}
