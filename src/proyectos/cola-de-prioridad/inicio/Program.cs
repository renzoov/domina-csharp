// Aquí pruebas tu cola a mano con «Ejecutar ▶». Las pruebas de cada paso la revisan por dentro.
var cola = new ColaDePrioridad<int>();
foreach (var n in new[] { 5, 3, 8, 1 })
    cola.Encolar(n);

Console.WriteLine($"Hay {cola.Cantidad}; el menor es {cola.Mirar()}");
