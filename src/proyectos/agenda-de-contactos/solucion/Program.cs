var agenda = new Agenda();
agenda.Agregar(new Contacto { Nombre = "Lucía Ríos", Telefono = "955 111 222" });
agenda.Agregar(new Contacto { Nombre = "Juan Pérez", Telefono = "912 345 678", Correo = "juan@correo.pe" });
agenda.Agregar(new Contacto { Nombre = "Ángel Ruiz", Telefono = "933 222 111" });
agenda.Agregar(new Contacto { Nombre = "Ana Torres", Telefono = "987 654 321" });

Console.WriteLine("> buscar an");
foreach (var c in agenda.Buscar("an")) Console.WriteLine($"  {c}");
Console.WriteLine("> ordenar");
Console.WriteLine($"  {string.Join(" · ", agenda.Ordenados().Select(c => c.Nombre))}");
