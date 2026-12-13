bool jugar = true;
while (jugar)
{
    int secreto = NumeroSecreto.Elegir();
    int intentos = 0;
    bool acerto = false;

    while (intentos < 7)
    {
        Console.Write("Adivina (1 a 100): ");
        if (!int.TryParse(Console.ReadLine(), out int intento) || intento < 1 || intento > 100)
        {
            Console.WriteLine("Escribe un número del 1 al 100.");
            continue;
        }
        intentos++;

        if (intento < secreto) Console.WriteLine("Más alto");
        else if (intento > secreto) Console.WriteLine("Más bajo");
        else
        {
            Console.WriteLine($"¡Correcto! Intentos: {intentos}");
            acerto = true;
            break;
        }
    }

    if (!acerto) Console.WriteLine($"Te quedaste sin intentos. El número era {secreto}.");

    Console.Write("¿Otra partida? (s/n) ");
    jugar = Console.ReadLine()?.Trim().ToLower() == "s";
}
Console.WriteLine("¡Gracias por jugar!");
