using System.Globalization;

var inv = CultureInfo.InvariantCulture;
double pi = Math.PI;
int n = 42;
decimal monto = 1234567.891m;
DateTime fecha = new(2026, 11, 10, 14, 5, 0);

Console.WriteLine(string.Format(inv, "{0:F2} | {0:E3} | {0:P1}", pi / 10));
Console.WriteLine(string.Format(inv, "{0:D5} | {0:X} | {0:B8}", n));
Console.WriteLine(string.Format(inv, "{0:N2} | {0:0,0.0}", monto));
Console.WriteLine(string.Format(inv, "[{0,8}] [{0,-8}]", n));
Console.WriteLine(fecha.ToString("yyyy-MM-dd HH:mm", inv));
Console.WriteLine(fecha.ToString("o", inv));
Console.WriteLine(inv.Name == "" ? "(cultura invariante)" : inv.Name);
