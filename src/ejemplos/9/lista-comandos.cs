string[] lineas = ["ayuda", "suma 2 3", "saluda Ada", "suma 1", "repite 3 eco", ""];
foreach (string l in lineas)
    Console.WriteLine($"> {l,-14} {Ejecutar(l.Split(' ', StringSplitOptions.RemoveEmptyEntries))}");

string Ejecutar(string[] partes) => partes switch
{
    ["ayuda"] => "comandos: suma, saluda, repite",
    ["suma", var a, var b] => (int.Parse(a) + int.Parse(b)).ToString(),
    ["suma", ..] => "suma necesita dos números",
    ["saluda", var nombre] => $"¡Hola, {nombre}!",
    ["repite", var n, .. var resto] => string.Join(" ", Enumerable.Repeat(string.Join(" ", resto), int.Parse(n))),
    [] => "(vacío)",
    [var cmd, ..] => $"comando desconocido: {cmd}",
};
