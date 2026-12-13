public class Contacto
{
    public required string Nombre { get; init; }
    public required string Telefono { get; init; }
    public string? Correo { get; init; }

    public override string ToString() => Correo is null ? $"{Nombre} · {Telefono}" : $"{Nombre} · {Telefono} · {Correo}";
}
