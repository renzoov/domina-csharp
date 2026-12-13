var r = Cuenta.Resumen(100m, 10, 3);
Console.WriteLine($"Propina: {r.Propina}");
Console.WriteLine($"Total: {r.Total}");
Console.WriteLine($"Partes: {string.Join(" + ", Cuenta.Dividir(r.Total, 3))}");
var cada = Cuenta.PorConsumo(new() { ["Ana"] = 40m, ["Beto"] = 60m }, 10);
Console.WriteLine($"Por consumo: {string.Join(" · ", cada.Select(c => $"{c.Key} {c.Value:0.00}"))}");
