using System.Text.RegularExpressions;

string texto = "Escríbeme a ada@ejemplo.com o a grace@ejemplo.org antes del 2026-12-24.";

foreach (Match m in Regex.Matches(texto, @"[\w.]+@[\w.]+\.\w+"))
    Console.WriteLine($"correo: {m.Value}");

var fecha = Regex.Match(texto, @"(?<anio>\d{4})-(?<mes>\d{2})-(?<dia>\d{2})");
Console.WriteLine($"día {fecha.Groups["dia"].Value}, mes {fecha.Groups["mes"].Value}, año {fecha.Groups["anio"].Value}");

Console.WriteLine(Regex.IsMatch("987654321", @"^9\d{8}$"));
Console.WriteLine(Regex.Replace("hola    mundo   desde C#", @"\s+", " "));
Console.WriteLine(string.Join("|", Regex.Split("uno, dos;tres ,cuatro", @"\s*[,;]\s*")));
