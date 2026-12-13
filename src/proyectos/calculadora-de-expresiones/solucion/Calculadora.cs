using System.Globalization;

public static class Calculadora
{
    public static double Evaluar(string texto) => new Evaluador(Lexico.Partir(texto)).Evaluar();

    public static Resultado Calcular(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return new Error("La expresión está vacía");
        try { return new Ok(Evaluar(texto)); }
        catch (FormatException e) { return new Error(e.Message); }
        catch (DivideByZeroException e) { return new Error(e.Message); }
    }

    public static string Mostrar(Resultado resultado) => resultado switch
    {
        Ok ok => $"= {ok.Valor.ToString(CultureInfo.InvariantCulture)}",
        Error e => $"Error: {e.Mensaje}",
        null => "",
    };
}
