public class Contacto
{
    public required string Nombre { get; init; }
    public required string Telefono { get; init; }
    public string? Correo { get; init; }

    // Paso 1: sobrescribe ToString() para mostrar «Nombre · Teléfono» (y « · correo» si tiene).
}
