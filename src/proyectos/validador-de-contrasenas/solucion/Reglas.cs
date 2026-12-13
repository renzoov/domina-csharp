public static class Reglas
{
    public static string? LargoMinimo(string clave) => clave.Length >= 8 ? null : "Tiene menos de 8 caracteres";
    public static string? TieneMayuscula(string clave) => clave.Any(char.IsUpper) ? null : "No tiene mayúsculas";
    public static string? TieneNumero(string clave) => clave.Any(char.IsDigit) ? null : "No tiene números";
}
