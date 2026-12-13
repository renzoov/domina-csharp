int[] datos = [1, 2, 3, 4, 5];

Span<int> todo = datos;
todo.Reverse();
Console.WriteLine(string.Join(" ", datos));

Span<int> medio = datos.AsSpan(1, 3);
medio.Fill(0);
Console.WriteLine(string.Join(" ", datos));
