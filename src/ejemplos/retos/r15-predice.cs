using System.Globalization;

string s = "  hola  ";
s.Trim();
s.Replace("h", "H");
s = s.ToUpper();
Console.WriteLine($"[{s}]");

var inv = CultureInfo.InvariantCulture;
Console.WriteLine(string.Format(inv, "{0:D3} {1:P0}", 7, 0.25));
