foreach (string t in new[] { "30", "abc", "-5", "200" })
{
    Console.WriteLine(ValidarEdad(t) switch
    {
        Valida v => $"edad {v.Edad}",
        Invalida i => $"inválida: {i.Motivo}",
        null => "?",
    });
}

Validacion ValidarEdad(string texto)
{
    if (!int.TryParse(texto, out int edad)) return new Invalida("no es un número");
    if (edad < 0) return new Invalida("negativa");
    if (edad > 150) return new Invalida("demasiado grande");
    return new Valida(edad);
}

record Valida(int Edad);
record Invalida(string Motivo);
union Validacion(Valida, Invalida);
