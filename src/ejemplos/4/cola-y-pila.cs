Queue<string> fila = new();
fila.Enqueue("Ana");
fila.Enqueue("Beto");
fila.Enqueue("Carla");
Console.WriteLine($"Atiende a {fila.Dequeue()}, sigue {fila.Peek()}");

Stack<string> deshacer = new();
deshacer.Push("escribir «hola»");
deshacer.Push("poner negrita");
deshacer.Push("borrar línea");
Console.WriteLine($"Deshacer: {deshacer.Pop()}");
Console.WriteLine($"Deshacer: {deshacer.Pop()}");
Console.WriteLine($"Queda: {deshacer.Count}");
