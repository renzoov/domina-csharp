public class Agenda
{
    private readonly List<Contacto> _contactos = [];

    public int Cantidad => _contactos.Count;

    // Pasos 2 y 5: agrega el contacto (false si ya hay uno con ese nombre).
    public bool Agregar(Contacto contacto)
    {
        throw new NotImplementedException();
    }

    // Paso 3: los que tienen el texto en el nombre o en el teléfono.
    public List<Contacto> Buscar(string texto)
    {
        throw new NotImplementedException();
    }

    // Paso 4: por nombre, en orden alfabético del español.
    public List<Contacto> Ordenados()
    {
        throw new NotImplementedException();
    }
}
