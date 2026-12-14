using System.Runtime.CompilerServices;

// El promedio de 7, 8 y 10 debería ser 8.33… pero el programa dice otra cosa.
Console.WriteLine(Notas.Promedio([7, 8, 10]));

static class Notas
{
    public static double Promedio(int[] notas)
    {
        int suma = 0;
        foreach (var nota in notas) suma += nota;
        Rastro($"suma = {suma}, cantidad = {notas.Length}");
        double resultado = suma / notas.Length;
        Rastro($"resultado = {resultado}");
        return resultado;
    }

    // Un ayudante para dejar rastros: el compilador completa solo el método y la línea.
    static void Rastro(string mensaje, [CallerMemberName] string metodo = "", [CallerLineNumber] int linea = 0) =>
        Console.WriteLine($"  [{metodo}, línea {linea}] {mensaje}");
}
