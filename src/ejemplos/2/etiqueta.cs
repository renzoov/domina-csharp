int[,] tablero =
{
    { 1, 0, 3 },
    { 4, 5, 0 },
    { 7, 8, 9 },
};

filas:
for (int f = 0; f < 3; f++)
{
    for (int c = 0; c < 3; c++)
    {
        if (tablero[f, c] == 0)
        {
            Console.WriteLine($"Fila {f}: hay un cero, paso a la siguiente fila");
            continue filas;
        }
        if (tablero[f, c] == 8)
        {
            Console.WriteLine($"Encontré el 8 en ({f},{c}): termino todo");
            break filas;
        }
        Console.WriteLine($"({f},{c}) = {tablero[f, c]}");
    }
}
Console.WriteLine("Fin");
