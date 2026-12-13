public class Agenda
{
    private readonly List<Contacto> _contactos = [];

    public int Cantidad => _contactos.Count;

    public bool Agregar(Contacto contacto)
    {
        if (string.IsNullOrWhiteSpace(contacto.Nombre)) throw new ArgumentException("El nombre no puede estar vacío");
        if (contacto.Telefono.Count(char.IsDigit) < 9) throw new ArgumentException("El teléfono necesita 9 dígitos");
        if (contacto.Correo is not null && !contacto.Correo.Contains('@')) throw new ArgumentException("El correo no tiene @");
        if (_contactos.Any(c => string.Equals(c.Nombre, contacto.Nombre, StringComparison.OrdinalIgnoreCase))) return false;
        _contactos.Add(contacto);
        return true;
    }

    public List<Contacto> Buscar(string texto) =>
        _contactos.Where(c => c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) || c.Telefono.Contains(texto)).ToList();

    public List<Contacto> Ordenados() => _contactos.OrderBy(c => c.Nombre).ToList();
}
