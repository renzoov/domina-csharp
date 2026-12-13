using System.Globalization;

var momento = new DateTimeOffset(2026, 11, 10, 18, 0, 0, TimeSpan.Zero);   // 18:00 UTC
string[] zonas = ["America/Lima", "America/Mexico_City", "Europe/Madrid", "Asia/Tokyo"];
foreach (var id in zonas)
{
    var zona = TimeZoneInfo.FindSystemTimeZoneById(id);
    var local = TimeZoneInfo.ConvertTime(momento, zona);
    Console.WriteLine($"{id,-20} {local.ToString("HH:mm (zzz)", CultureInfo.InvariantCulture)}");
}
