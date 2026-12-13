var curso = new Dictionary<string, List<int>>
{
    ["Ana"] = [14, 16, 18],
    ["Beto"] = [11, 8, 12],
    ["Lucía"] = [17, 18, 17],
    ["Mateo"] = [15, 14, 16],
};
Console.WriteLine(Boletin.Reporte(curso));
Console.WriteLine($"Mejor alumno: {Boletin.MejorAlumno(curso)}");
