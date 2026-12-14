var tareas = new ColaDePrioridad<Tarea>();
Tarea[] nuevas = [new("Responder correos", 3), new("Servidor caído", 1), new("Pagar luz", 2), new("Café", 5)];
foreach (var t in nuevas) tareas.Encolar(t);
Console.WriteLine($"Encolando: {string.Join(", ", nuevas)}");
for (int i = 0; i < 3; i++) Console.WriteLine($"Saca: {tareas.Desencolar()}");
Console.WriteLine($"Los 2 números más chicos de [42, 7, 19, 3, 25]: {string.Join(", ", Prioridades.LosPrimeros([42, 7, 19, 3, 25], 2))}");
