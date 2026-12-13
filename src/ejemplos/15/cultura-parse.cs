using System.Globalization;

string texto = "3,5";
var peru = new CultureInfo("es-PE");
var espana = new CultureInfo("es-ES");

Console.WriteLine(double.Parse(texto, espana));                   // la coma es decimal
Console.WriteLine(double.Parse(texto, peru));                     // en es-PE la coma separa miles
Console.WriteLine(double.Parse("3.5", CultureInfo.InvariantCulture));

Console.WriteLine(string.Compare("árbol", "zorro", StringComparison.Ordinal) > 0);
Console.WriteLine(string.Compare("árbol", "zorro", espana, CompareOptions.None) > 0);
Console.WriteLine("İ".ToLower(new CultureInfo("tr-TR")) == "i");
Console.WriteLine("ARCHIVO".Equals("archivo", StringComparison.OrdinalIgnoreCase));
