Empleado[] nomina = [new PorHoras("Ada", 120, 15m), new Fijo("Grace", 2400m)];
decimal total = 0;
foreach (var e in nomina)
{
    Console.WriteLine(e);
    total += e.Pago();
}
Console.WriteLine($"Total: {total:F2}");

abstract class Empleado(string nombre)
{
    public string Nombre { get; } = nombre;
    // Declara Pago() y redefine ToString() para escribir «Nombre: pago con 2 decimales».
    public abstract decimal Pago();
    public override string ToString() => $"{Nombre}: {Pago():F2}";
}

// Escribe PorHoras(nombre, horas, tarifa) y Fijo(nombre, sueldo).
class PorHoras(string nombre, int horas, decimal tarifa) : Empleado(nombre)
{
    public override decimal Pago() => horas * tarifa;
}

class Fijo(string nombre, decimal sueldo) : Empleado(nombre)
{
    public override decimal Pago() => sueldo;
}
