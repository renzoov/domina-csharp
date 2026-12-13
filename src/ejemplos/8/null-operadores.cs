string? nombre = null;
Console.WriteLine(nombre?.Length);          // null, sin excepción
Console.WriteLine(nombre?.Length ?? 0);     // 0
Console.WriteLine(nombre ?? "anónimo");

nombre ??= "Ada";                            // asigna solo si es null
Console.WriteLine(nombre);

int? edad = null;
Console.WriteLine(edad.HasValue);
edad = 36;
Console.WriteLine(edad.Value + 1);

Pedido? pedido = new() { Cliente = new() { Correo = null } };
Console.WriteLine(pedido?.Cliente?.Correo?.ToUpper() ?? "(sin correo)");

pedido.Cliente?.Correo ??= "nuevo@correo.com";
Console.WriteLine(pedido.Cliente!.Correo);

class Pedido { public Cliente? Cliente { get; set; } }
class Cliente { public string? Correo { get; set; } }
