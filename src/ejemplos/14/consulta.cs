Libro[] libros =
[
    new("Rayuela", "Cortázar", 1963), new("Pedro Páramo", "Rulfo", 1955),
    new("La ciudad y los perros", "Vargas Llosa", 1963), new("Los ríos profundos", "Arguedas", 1958),
];

var q1 = from l in libros
         where l.Anio < 1960
         orderby l.Titulo
         select l.Titulo;

var q2 = libros
    .Where(l => l.Anio < 1960)
    .OrderBy(l => l.Titulo)
    .Select(l => l.Titulo);

Console.WriteLine(string.Join(", ", q1));
Console.WriteLine(string.Join(", ", q2));

var porAnio = from l in libros
              group l by l.Anio into g
              orderby g.Key
              let autores = string.Join(" y ", g.Select(x => x.Autor))
              select $"{g.Key}: {autores}";
foreach (var x in porAnio) Console.WriteLine(x);

record Libro(string Titulo, string Autor, int Anio);
