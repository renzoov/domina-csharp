MetodoPago[] pagos = [new Tarjeta("4242", 3), new Efectivo(50m), new Yape("987654321")];
foreach (var p in pagos)
    Console.WriteLine(Describir(p));

// Escribe un switch exhaustivo (sin _) que describa cada método de pago:
// «Tarjeta …4242 en 3 cuotas», «Efectivo: 50.00», «Yape al 987654321»
string Describir(MetodoPago p) => p switch
{
    Tarjeta t => $"Tarjeta …{t.Ultimos} en {t.Cuotas} cuotas",
    Efectivo e => $"Efectivo: {e.Monto:F2}",
    Yape y => $"Yape al {y.Celular}",
    null => "sin pago",
};

record Tarjeta(string Ultimos, int Cuotas);
record Efectivo(decimal Monto);
record Yape(string Celular);
union MetodoPago(Tarjeta, Efectivo, Yape);
