namespace CsvAJson;

public static class Cli
{
    public static int Ejecutar(string[] args, TextWriter salida)
    {
        if (args is not [var entrada, var destino])
        {
            salida.WriteLine("Uso: CsvAJson <entrada.csv> <salida.json>");
            return 1;
        }
        if (!File.Exists(entrada))
        {
            salida.WriteLine($"No existe el archivo {entrada}");
            return 2;
        }

        var informe = Conversor.Convertir(entrada, destino);
        if (informe.Errores.Count == 0)
        {
            salida.WriteLine($"{informe.Convertidos} productos convertidos.");
            return 0;
        }
        salida.WriteLine($"{informe.Convertidos} productos convertidos, {informe.Errores.Count} filas con errores:");
        foreach (var e in informe.Errores) salida.WriteLine($"  {e}");
        return 0;
    }
}
