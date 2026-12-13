for (int i = 1; i <= 5; i++)
    Console.Write($"{i} ");
Console.WriteLine();

for (int i = 10; i > 0; i -= 3)
    Console.Write($"{i} ");
Console.WriteLine();

for (int fila = 1; fila <= 3; fila++)
{
    for (int col = 1; col <= 3; col++)
        Console.Write($"{fila * col,4}");
    Console.WriteLine();
}
