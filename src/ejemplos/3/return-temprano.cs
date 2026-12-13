Console.WriteLine(Clasificar(-5));
Console.WriteLine(Clasificar(0));
Console.WriteLine(Clasificar(42));

string Clasificar(int n)
{
    if (n < 0) return "negativo";
    if (n == 0) return "cero";
    return "positivo";
}
