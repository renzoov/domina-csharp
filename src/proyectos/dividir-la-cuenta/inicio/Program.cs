// Aquí pruebas tus métodos a mano con «Ejecutar ▶». Las pruebas de cada paso revisan Cuenta.cs.
decimal consumo = 100m;
int porcentaje = 10;
int personas = 3;

Console.WriteLine($"Propina: {Cuenta.Propina(consumo, porcentaje)}");
// Console.WriteLine($"Partes: {string.Join(" + ", Cuenta.Dividir(consumo + Cuenta.Propina(consumo, porcentaje), personas))}");
