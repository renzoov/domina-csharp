Cliente? c = null;
c?.Nombre = "Ada";            // c es null: no hace nada
Console.WriteLine(c is null);

c = new Cliente();
c?.Nombre = "Grace";          // ahora sí asigna
Console.WriteLine(c.Nombre);

class Cliente { public string Nombre { get; set; } = ""; }
