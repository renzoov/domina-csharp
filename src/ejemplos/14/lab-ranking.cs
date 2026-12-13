Alumno[] alumnos =
[
    new("Ana", "A", 17), new("Luis", "B", 12), new("Rosa", "A", 19),
    new("Juan", "B", 15), new("Eva", "A", 11), new("Iván", "B", 18),
];

// Con LINQ: para cada sección (ordenadas), muestra el promedio con un decimal
// y el nombre del mejor alumno. Formato: «A: promedio 15.7, mejor Rosa»
var reporte = alumnos
    .GroupBy(a => a.Seccion)
    .OrderBy(g => g.Key)
    .Select(g => $"{g.Key}: promedio {g.Average(a => a.Nota):F1}, mejor {g.MaxBy(a => a.Nota)!.Nombre}");

foreach (var linea in reporte) Console.WriteLine(linea);

record Alumno(string Nombre, string Seccion, int Nota);
