using System.Reflection;

Type t = typeof(Producto);
Console.WriteLine($"Tipo: {t.Name}, ¿es clase? {t.IsClass}");

foreach (PropertyInfo p in t.GetProperties())
    Console.WriteLine($"  propiedad {p.Name}: {p.PropertyType.Name}");

foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
    if (!m.IsSpecialName) Console.WriteLine($"  método {m.Name}({string.Join(", ", m.GetParameters().Select(x => x.ParameterType.Name))})");

var prod = new Producto { Nombre = "Café", Precio = 12.5m };
PropertyInfo precio = t.GetProperty("Precio")!;
precio.SetValue(prod, 15m);
Console.WriteLine($"Precio leído por reflexión: {precio.GetValue(prod)}");

MethodInfo aplicar = t.GetMethod("AplicarDescuento")!;
aplicar.Invoke(prod, [0.1m]);
Console.WriteLine($"Después del descuento: {prod.Precio}");

object creado = Activator.CreateInstance(t)!;
Console.WriteLine($"Creado por nombre de tipo: {creado.GetType().Name}");

class Producto
{
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public void AplicarDescuento(decimal porcentaje) => Precio -= Precio * porcentaje;
}
