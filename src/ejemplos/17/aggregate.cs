int[] numeros = [3, 1, 4, 1, 5];

int suma = numeros.Aggregate(0, (acc, n) => acc + n);
int maximo = numeros.Aggregate((a, b) => Math.Max(a, b));
string texto = numeros.Aggregate("", (acc, n) => acc + n);

Console.WriteLine($"{suma} {maximo} {texto}");

var pasos = numeros.Aggregate(new List<int>(), (acc, n) =>
{
    acc.Add((acc.Count > 0 ? acc[^1] : 0) + n);
    return acc;
});
Console.WriteLine($"Sumas acumuladas: {string.Join(", ", pasos)}");
