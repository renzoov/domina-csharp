object? valor = "texto";
if (valor is not null and not "")
    Console.WriteLine("tiene algo");

int dia = 6;
bool finDeSemana = dia is 6 or 7;
Console.WriteLine(finDeSemana);

string? s = null;
if (s is not { Length: > 0 })
    Console.WriteLine("vacío o nulo");
