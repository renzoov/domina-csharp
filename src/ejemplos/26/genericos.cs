Console.WriteLine(typeof(List<int>) == typeof(List<string>));
Console.WriteLine(typeof(List<int>).GetGenericTypeDefinition() == typeof(List<>));

// Cada instanciación es un tipo distinto, con sus propios campos estáticos
Contador<int>.Incrementar();
Contador<int>.Incrementar();
Contador<string>.Incrementar();
Console.WriteLine($"Contador<int>: {Contador<int>.Valor}, Contador<string>: {Contador<string>.Valor}");

// Se pueden construir tipos genéricos al ejecutar
Type cerrado = typeof(Dictionary<,>).MakeGenericType(typeof(string), typeof(DateOnly));
Console.WriteLine(cerrado);
var dic = (System.Collections.IDictionary)Activator.CreateInstance(cerrado)!;
dic["lanzamiento"] = new DateOnly(2026, 11, 10);
Console.WriteLine(dic.Count);

static class Contador<T>
{
    public static int Valor;
    public static void Incrementar() => Valor++;
}
