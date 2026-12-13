// Completa Componer para que aplique las funciones en orden, de izquierda a derecha.
Func<string, string> limpiar = Componer<string>(
    s => s.Trim(),
    s => s.ToLower(),
    s => s.Replace("  ", " "));

Console.WriteLine($"[{limpiar("   Hola  MUNDO   ")}]");

Func<int, int> calculo = Componer<int>(x => x + 1, x => x * 2, x => x - 3);
Console.WriteLine(calculo(5));

Func<T, T> Componer<T>(params Func<T, T>[] funciones) => x => funciones.Aggregate(x, (acc, f) => f(acc));
