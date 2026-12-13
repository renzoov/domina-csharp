// Escribe expresiones en la caja de la consola, una por línea, y pulsa «Ejecutar ▶».
while (Console.ReadLine() is { } linea)
    Console.WriteLine($"  {Calculadora.Mostrar(Calculadora.Calcular(linea))}");
