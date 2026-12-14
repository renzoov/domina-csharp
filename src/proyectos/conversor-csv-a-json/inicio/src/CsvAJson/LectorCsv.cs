namespace CsvAJson;

public static class LectorCsv
{
    // Tarea 1: separa una línea en campos. Los campos van separados por comas, pero un campo entre
    // comillas puede tener comas adentro: «TAZ-02,"Taza grande, blanca",18.00» son tres campos.
    public static string[] Campos(string linea)
    {
        // TODO
        throw new NotImplementedException();
    }

    // Tarea 1: las filas de datos con su número de línea (la cabecera es la línea 1).
    // Salta la cabecera y las líneas vacías. Lee de a una línea: el archivo podría ser enorme.
    public static IEnumerable<(int Linea, string[] Campos)> Filas(TextReader lector)
    {
        // TODO
        throw new NotImplementedException();
    }
}
