using System.Reflection;

var c = new Cliente { Nombre = "", Correo = "ada@", Edad = 200 };
foreach (var error in Validador.Validar(c))
    Console.WriteLine(error);

[AttributeUsage(AttributeTargets.Property)]
class RequeridoAttribute : Attribute;

[AttributeUsage(AttributeTargets.Property)]
class RangoAttribute(int min, int max) : Attribute
{
    public int Min => min;
    public int Max => max;
}

[AttributeUsage(AttributeTargets.Property)]
class PatronAttribute(string regex, string mensaje) : Attribute
{
    public string Regex => regex;
    public string Mensaje => mensaje;
}

class Cliente
{
    [Requerido] public string Nombre { get; set; } = "";
    [Patron(@"^[^@]+@[^@]+\.\w+$", "no es un correo válido")] public string Correo { get; set; } = "";
    [Rango(0, 150)] public int Edad { get; set; }
}

static class Validador
{
    public static IEnumerable<string> Validar(object obj)
    {
        foreach (var p in obj.GetType().GetProperties())
        {
            object? valor = p.GetValue(obj);
            if (p.GetCustomAttribute<RequeridoAttribute>() is not null && string.IsNullOrEmpty(valor as string))
                yield return $"{p.Name}: es obligatorio";
            if (p.GetCustomAttribute<RangoAttribute>() is { } r && valor is int n && (n < r.Min || n > r.Max))
                yield return $"{p.Name}: debe estar entre {r.Min} y {r.Max}";
            if (p.GetCustomAttribute<PatronAttribute>() is { } pa && valor is string s
                && !System.Text.RegularExpressions.Regex.IsMatch(s, pa.Regex))
                yield return $"{p.Name}: {pa.Mensaje}";
        }
    }
}
