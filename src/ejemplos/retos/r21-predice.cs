using System.Reflection;

var u = new Usuario { Nombre = "Ada", Clave = "secreta", Ciudad = "Lima" };
foreach (var p in typeof(Usuario).GetProperties())
    if (p.GetCustomAttribute<VisibleAttribute>() is not null)
        Console.WriteLine($"{p.Name}: {p.GetValue(u)}");

class VisibleAttribute : Attribute;

class Usuario
{
    [Visible] public string Nombre { get; set; } = "";
    public string Clave { get; set; } = "";
    [Visible] public string Ciudad { get; set; } = "";
}
