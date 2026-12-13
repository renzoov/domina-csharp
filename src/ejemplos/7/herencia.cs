var e = new Empleado("Ada", 1200m);
var g = new Gerente("Grace", 2500m, 3);
e.Presentarse();
g.Presentarse();
Console.WriteLine($"{g.Nombre} dirige a {g.Equipo} personas");

class Empleado
{
    public string Nombre { get; }
    public decimal Sueldo { get; }

    public Empleado(string nombre, decimal sueldo)
    {
        Nombre = nombre;
        Sueldo = sueldo;
    }

    public void Presentarse() => Console.WriteLine($"Soy {Nombre} y gano {Sueldo}");
}

class Gerente : Empleado
{
    public int Equipo { get; }

    public Gerente(string nombre, decimal sueldo, int equipo) : base(nombre, sueldo)
    {
        Equipo = equipo;
    }
}
