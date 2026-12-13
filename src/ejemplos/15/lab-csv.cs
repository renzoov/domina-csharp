using System.Globalization;

string csv = """
fecha,monto
2026-11-03,120.50
2026-11-15,80.00
2026-12-01,45.25
2026-12-20,210.00
""";

// Lee el CSV (saltando el encabezado) y muestra el total por mes, con formato «2026-11: 200.50».
// Usa la cultura invariante para leer los montos.
var inv = CultureInfo.InvariantCulture;
var porMes = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Skip(1)
    .Select(l => l.Split(','))
    .Select(p => (Fecha: DateOnly.Parse(p[0], inv), Monto: decimal.Parse(p[1], inv)))
    .GroupBy(x => x.Fecha.ToString("yyyy-MM", inv));

foreach (var g in porMes)
    Console.WriteLine($"{g.Key}: {g.Sum(x => x.Monto).ToString("F2", inv)}");
