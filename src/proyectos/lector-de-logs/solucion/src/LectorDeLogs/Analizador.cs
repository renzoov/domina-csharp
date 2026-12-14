using System.Globalization;

namespace LectorDeLogs;

public static class Analizador
{
    public static ReadOnlySpan<char> Campo(ReadOnlySpan<char> linea, int indice)
    {
        for (int i = 0; i < indice; i++)
        {
            int espacio = linea.IndexOf(' ');
            if (espacio < 0) throw new FormatException($"la línea no tiene el campo {indice}");
            linea = linea[(espacio + 1)..];
        }
        int fin = linea.IndexOf(' ');
        return fin < 0 ? linea : linea[..fin];
    }

    public static Nivel LeerNivel(ReadOnlySpan<char> linea) => Campo(linea, 1) switch
    {
        "INFO" => Nivel.Info,
        "WARN" => Nivel.Warn,
        "ERROR" => Nivel.Error,
        var otro => throw new FormatException($"nivel desconocido: {otro}"),
    };

    public static int LeerEstado(ReadOnlySpan<char> linea) => int.Parse(Campo(linea, 4), CultureInfo.InvariantCulture);

    public static int LeerDuracion(ReadOnlySpan<char> linea)
    {
        var campo = Campo(linea, 5);
        if (!campo.EndsWith("ms")) throw new FormatException($"duración sin «ms»: {campo}");
        return int.Parse(campo[..^2], CultureInfo.InvariantCulture);
    }
}
