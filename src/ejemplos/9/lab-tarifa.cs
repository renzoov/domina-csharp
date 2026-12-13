Viaje[] viajes = [new(5, false, 30), new(5, true, 30), new(20, false, 70), new(2, false, 10)];
foreach (var v in viajes)
    Console.WriteLine($"{v} → {Tarifa(v):F2}");

// Con un switch de patrones:
// - menores de 6 años: gratis (0)
// - estudiantes: 1.50
// - mayores de 65: 1.00
// - el resto: 3.00
decimal Tarifa(Viaje v) => v switch
{
    { Edad: < 6 } => 0m,
    { Estudiante: true } => 1.50m,
    { Edad: > 65 } => 1.00m,
    _ => 3.00m,
};

record Viaje(int Km, bool Estudiante, int Edad);
