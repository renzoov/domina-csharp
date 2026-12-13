List<string> tareas = new();
tareas.Add("Instalar el SDK");
tareas.Add("Escribir hola mundo");
tareas.Add("Leer un error");
Console.WriteLine($"{tareas.Count} tareas");

tareas.Insert(0, "Elegir un editor");
tareas.Remove("Leer un error");
tareas[1] = "Instalar el SDK de .NET 11";

for (int i = 0; i < tareas.Count; i++)
    Console.WriteLine($"{i + 1}. {tareas[i]}");

Console.WriteLine(tareas.Contains("Escribir hola mundo"));
