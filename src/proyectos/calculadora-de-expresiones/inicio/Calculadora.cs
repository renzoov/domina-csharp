public static class Calculadora
{
    // Lanza FormatException si la expresión está mal escrita.
    public static double Evaluar(string texto) => new Evaluador(Lexico.Partir(texto)).Evaluar();

    // Paso 5: Ok con el valor, o Error con el mensaje.
    public static Resultado Calcular(string texto)
    {
        throw new NotImplementedException();
    }

    // Paso 5: «= 11» o «Error: Falta un número».
    public static string Mostrar(Resultado resultado)
    {
        throw new NotImplementedException();
    }
}
