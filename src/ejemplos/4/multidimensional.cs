int[,] tablero = new int[3, 3];
tablero[1, 1] = 5;
tablero[0, 2] = 7;

for (int fila = 0; fila < tablero.GetLength(0); fila++)
{
    for (int col = 0; col < tablero.GetLength(1); col++)
        Console.Write($"{tablero[fila, col]} ");
    Console.WriteLine();
}

int[][] escalonado = [[1], [2, 3], [4, 5, 6]];
foreach (int[] fila in escalonado)
    Console.WriteLine(string.Join(" ", fila));
