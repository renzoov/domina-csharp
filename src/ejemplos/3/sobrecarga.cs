Console.WriteLine(Formato.Precio(1500));
Console.WriteLine(Formato.Precio(1500.5m));
Console.WriteLine(Formato.Precio(1500.5m, "USD"));
Console.WriteLine(Formato.Precio("1500"));

static class Formato
{
    public static string Precio(int pesos) => $"${pesos} (entero)";
    public static string Precio(decimal monto) => $"${monto:F2}";
    public static string Precio(decimal monto, string moneda) => $"{monto:F2} {moneda}";
    public static string Precio(string texto) => $"«{texto}» no es un número todavía";
}
