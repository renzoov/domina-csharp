// Un mini «framework de pruebas» para ver la idea; en un proyecto real se usa xUnit
Probar("suma dos positivos", () => Calculadora.Sumar(2, 3) == 5);
Probar("suma con negativo", () => Calculadora.Sumar(-2, 3) == 1);
Probar("dividir por cero lanza", () =>
{
    try { Calculadora.Dividir(1, 0); return false; }
    catch (DivideByZeroException) { return true; }
});
Probar("promedio de vacío", () => Calculadora.Promedio([]) == 0);

static void Probar(string nombre, Func<bool> prueba)
{
    bool ok;
    try { ok = prueba(); } catch { ok = false; }
    Console.WriteLine($"{(ok ? "✔" : "✘")} {nombre}");
}

static class Calculadora
{
    public static int Sumar(int a, int b) => a + b;
    public static int Dividir(int a, int b) => a / b;
    public static double Promedio(int[] xs) => xs.Length == 0 ? 0 : xs.Average();
}
