int[] numeros = [4, 8, 15, 16, 23, 42];
var (cantidad, promedio) = MayoresQue(numeros, umbral: 10);
Console.WriteLine($"{cantidad} {promedio}");

static (int Cantidad, double Promedio) MayoresQue(IEnumerable<int> numeros, int umbral)
{
    var mayores = numeros.Where(n => n > umbral).ToList();
    return mayores.Count == 0
        ? (0, 0)
        : (mayores.Count, mayores.Average());
}
