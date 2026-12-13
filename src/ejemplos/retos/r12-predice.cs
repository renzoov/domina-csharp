int total = 1;
Action paso = () => total += 2;
paso += () => total *= 2;
Func<string> mostrar = () => $"total = {total}";

paso();
Console.WriteLine(mostrar());
paso();
Console.WriteLine(mostrar());
