// Lee el total de la cuenta y el porcentaje de propina (enteros),
// y escribe la propina y el total a pagar con dos decimales.
// Si algo no es un número, escribe «Dato inválido».
Console.Write("Cuenta: ");
bool ok1 = decimal.TryParse(Console.ReadLine(), out decimal cuenta);
Console.Write("Propina (%): ");
bool ok2 = int.TryParse(Console.ReadLine(), out int porcentaje);

if (!ok1 || !ok2)
{
    Console.WriteLine("Dato inválido");
}
else
{
    decimal propina = cuenta * porcentaje / 100;
    Console.WriteLine($"Propina: {propina:F2}");
    Console.WriteLine($"Total: {cuenta + propina:F2}");
}
