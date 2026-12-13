string nombre = "Ada";
string? apodo = null;

Console.WriteLine(Saludar(nombre, apodo));
Console.WriteLine(Saludar("Grace", "la almirante"));

string Saludar(string nombre, string? apodo)
{
    if (apodo is null)
        return $"Hola, {nombre}";
    return $"Hola, {nombre}, {apodo.ToUpper()}";   // aquí el compilador sabe que no es null
}
