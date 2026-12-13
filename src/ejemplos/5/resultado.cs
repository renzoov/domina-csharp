foreach (string texto in new[] { "18", "-3", "abc" })
{
    var (ok, edad, error) = LeerEdad(texto);
    Console.WriteLine(ok ? $"Edad válida: {edad}" : $"Error: {error}");
}

(bool Ok, int Edad, string? Error) LeerEdad(string texto)
{
    if (!int.TryParse(texto, out int edad))
        return (false, 0, $"«{texto}» no es un número");
    if (edad < 0)
        return (false, 0, "la edad no puede ser negativa");
    return (true, edad, null);
}
