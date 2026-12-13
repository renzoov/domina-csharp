Func<decimal, Func<decimal, decimal>> aplicarTasa = tasa => monto => Math.Round(monto * (1 + tasa), 2);

var conIgv = aplicarTasa(0.18m);
var conPropina = aplicarTasa(0.10m);
Console.WriteLine(conIgv(100m));
Console.WriteLine(conPropina(100m));
Console.WriteLine(aplicarTasa(0.05m)(200m));

Func<string, Func<string, string>> etiquetar = nivel => mensaje => $"[{nivel}] {mensaje}";
var error = etiquetar("ERROR");
Console.WriteLine(error("sin conexión"));
