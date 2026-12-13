using System.Globalization;

decimal precio = 1234.5m;
DateTime fecha = new(2026, 11, 10);
string[] culturas = ["es-PE", "es-ES", "en-US", "de-DE", "ja-JP"];

foreach (var nombre in culturas)
{
    var c = new CultureInfo(nombre);
    Console.WriteLine($"{nombre}: {precio.ToString("C", c),14} | {precio.ToString("N2", c),10} | {fecha.ToString("D", c)}");
}
