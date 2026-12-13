using System.Globalization;

decimal precio = 1234.5m;
Console.WriteLine(precio.Soles);
Console.WriteLine(precio.ConIgv());
Console.WriteLine(precio.ConIgv().Soles);

static class Extensiones
{
    extension(decimal d)
    {
        // Escribe la propiedad Soles y el método ConIgv
        public string Soles => "S/ " + d.ToString("N2", CultureInfo.InvariantCulture);
        public decimal ConIgv() => Math.Round(d * 1.18m, 2);
    }
}
