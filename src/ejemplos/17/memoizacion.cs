int llamadas = 0;
Func<int, long> fibLento = null!;
fibLento = n => { llamadas++; return n < 2 ? n : fibLento(n - 1) + fibLento(n - 2); };
Console.WriteLine($"fib(25) = {fibLento(25)} con {llamadas:N0} llamadas");

llamadas = 0;
Func<int, long> fib = null!;
fib = Memoizar((int n) => { llamadas++; return n < 2 ? n : fib(n - 1) + fib(n - 2); });
Console.WriteLine($"fib(25) = {fib(25)} con {llamadas} llamadas");
Console.WriteLine($"fib(90) = {fib(90)}");

Func<T, R> Memoizar<T, R>(Func<T, R> f) where T : notnull
{
    var cache = new Dictionary<T, R>();
    return x => cache.TryGetValue(x, out var r) ? r : cache[x] = f(x);
}
