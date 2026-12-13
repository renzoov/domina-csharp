int[] numeros = [5, 12, 8, 21, 3];

IEnumerable<int> enMemoria = numeros.Where(n => n > 6);
IQueryable<int> consultable = numeros.AsQueryable().Where(n => n > 6);

Console.WriteLine(enMemoria.GetType().Name);
Console.WriteLine(consultable.Expression);
Console.WriteLine(string.Join(", ", consultable));
