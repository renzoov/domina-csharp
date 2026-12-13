// Las notas de un curso: cada alumno (la clave) con su lista de notas de 0 a 20.
// Completa cada método en su paso: las pruebas los llaman directamente.
public static class Boletin
{
    // Paso 1: el promedio de una lista de notas (0 si está vacía).
    public static double Promedio(List<int> notas)
    {
        throw new NotImplementedException();
    }

    // Paso 2: el promedio de cada alumno, redondeado a un decimal.
    public static Dictionary<string, double> Promedios(Dictionary<string, List<int>> curso)
    {
        throw new NotImplementedException();
    }

    // Paso 3: el del mejor promedio (en un empate, el primero; null si no hay alumnos).
    public static string? MejorAlumno(Dictionary<string, List<int>> curso)
    {
        throw new NotImplementedException();
    }

    // Paso 4: los que aprobaron, en orden alfabético.
    public static List<string> Aprobados(Dictionary<string, List<int>> curso, int notaMinima = 11)
    {
        throw new NotImplementedException();
    }

    // Paso 5: una línea por alumno, del mejor al peor: «Lucía: 17.3 (aprobado)».
    public static string Reporte(Dictionary<string, List<int>> curso)
    {
        throw new NotImplementedException();
    }
}
