int contador = 0;
var hilos = Enumerable.Range(0, 4).Select(_ => new Thread(() =>
{
    for (int i = 0; i < 100_000; i++)
        contador++;          // leer, sumar, escribir: tres pasos que se pueden mezclar
})).ToList();

hilos.ForEach(h => h.Start());
hilos.ForEach(h => h.Join());

Console.WriteLine($"Esperado: 400000");
Console.WriteLine($"Obtenido: {contador}");
