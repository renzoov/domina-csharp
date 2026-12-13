Libro[] libros =
[
    new("Cien años de soledad", "García Márquez", 1967, 471),
    new("La ciudad y los perros", "Vargas Llosa", 1963, 416),
    new("Rayuela", "Cortázar", 1963, 736),
    new("Pedro Páramo", "Rulfo", 1955, 124),
    new("Los ríos profundos", "Arguedas", 1958, 256),
];

var cortos = libros.Where(l => l.Paginas < 300);
foreach (var l in cortos) Console.WriteLine(l.Titulo);

Console.WriteLine("--");
var titulos = libros.Select(l => l.Titulo.ToUpper());
Console.WriteLine(string.Join(" | ", titulos));

Console.WriteLine("--");
var porAnio = libros.OrderBy(l => l.Anio).ThenBy(l => l.Titulo).Select(l => $"{l.Anio} {l.Titulo}");
foreach (var x in porAnio) Console.WriteLine(x);

Console.WriteLine("--");
var resumen = libros
    .Where(l => l.Anio < 1965)
    .OrderByDescending(l => l.Paginas)
    .Select((l, i) => $"{i + 1}. {l.Autor} ({l.Paginas} págs.)");
foreach (var x in resumen) Console.WriteLine(x);

record Libro(string Titulo, string Autor, int Anio, int Paginas);
