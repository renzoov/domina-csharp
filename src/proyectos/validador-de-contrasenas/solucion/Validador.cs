public static class Validador
{
    static readonly List<Func<string, string?>> reglas = [Reglas.LargoMinimo, Reglas.TieneMayuscula, Reglas.TieneNumero];

    public static List<string> Validar(string clave) =>
        reglas.Select(r => r(clave)).OfType<string>().ToList();

    public static string Explicar(string clave)
    {
        var motivos = Validar(clave);
        return motivos.Count == 0 ? "Contraseña válida." : $"No sirve: {string.Join(", ", motivos.Select(m => m.ToLower()))}.";
    }

    public static void Exigir(string? clave)
    {
        ArgumentNullException.ThrowIfNull(clave);
        var motivos = Validar(clave);
        if (motivos.Count > 0) throw new ClaveInvalidaException(motivos, Explicar(clave));
    }
}

public class ClaveInvalidaException(List<string> motivos, string mensaje) : Exception(mensaje)
{
    public List<string> Motivos { get; } = motivos;
}
