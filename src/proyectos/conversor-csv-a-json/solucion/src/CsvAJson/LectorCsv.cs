using System.Text;

namespace CsvAJson;

public static class LectorCsv
{
    public static string[] Campos(string linea)
    {
        List<string> campos = [];
        var actual = new StringBuilder();
        bool entreComillas = false;
        for (int i = 0; i < linea.Length; i++)
        {
            char c = linea[i];
            if (c == '"')
            {
                if (entreComillas && i + 1 < linea.Length && linea[i + 1] == '"') { actual.Append('"'); i++; }
                else entreComillas = !entreComillas;
            }
            else if (c == ',' && !entreComillas) { campos.Add(actual.ToString()); actual.Clear(); }
            else actual.Append(c);
        }
        campos.Add(actual.ToString());
        return [.. campos];
    }

    public static IEnumerable<(int Linea, string[] Campos)> Filas(TextReader lector)
    {
        int numero = 0;
        while (lector.ReadLine() is { } linea)
        {
            numero++;
            if (numero == 1 || string.IsNullOrWhiteSpace(linea)) continue;
            yield return (numero, Campos(linea));
        }
    }
}
