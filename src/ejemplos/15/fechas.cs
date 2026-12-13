using System.Globalization;

var inv = CultureInfo.InvariantCulture;
DateOnly lanzamiento = new(2026, 11, 10);
TimeOnly hora = new(9, 30);
DateTime inicio = lanzamiento.ToDateTime(hora);

Console.WriteLine(lanzamiento.ToString("yyyy-MM-dd", inv));
Console.WriteLine(lanzamiento.DayOfWeek);
Console.WriteLine(lanzamiento.AddMonths(3).ToString("yyyy-MM-dd", inv));

TimeSpan duracion = TimeSpan.FromHours(2.5);
DateTime fin = inicio + duracion;
Console.WriteLine($"{inicio.ToString("HH:mm", inv)} → {fin.ToString("HH:mm", inv)} ({duracion.TotalMinutes} min)");

DateOnly navidad = new(2026, 12, 25);
Console.WriteLine($"Faltan {navidad.DayNumber - lanzamiento.DayNumber} días");

var conZona = new DateTimeOffset(inicio, TimeSpan.FromHours(-5));
Console.WriteLine(conZona.ToString("o", inv));
Console.WriteLine(conZona.ToUniversalTime().ToString("yyyy-MM-dd HH:mm 'UTC'", inv));
