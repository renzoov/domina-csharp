Empleado e = new Gerente("Grace", 2500m, 3);   // un gerente ES un empleado
Console.WriteLine(e.Nombre);
Console.WriteLine(e is Gerente);
// Console.WriteLine(e.Equipo);   // no compila: para el compilador, e es un Empleado

if (e is Gerente g)
    Console.WriteLine($"Equipo: {g.Equipo}");

class Empleado(string nombre, decimal sueldo)
{
    public string Nombre { get; } = nombre;
    public decimal Sueldo { get; } = sueldo;
}

class Gerente(string nombre, decimal sueldo, int equipo) : Empleado(nombre, sueldo)
{
    public int Equipo { get; } = equipo;
}
