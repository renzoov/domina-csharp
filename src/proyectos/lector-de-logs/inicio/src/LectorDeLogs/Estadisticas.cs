namespace LectorDeLogs;

// Tarea 3: junta las líneas. Una ruta nueva crea su string una sola vez; las que ya están, ninguno.
public class Estadisticas
{
    private readonly Dictionary<string, Ruta> _rutas = new(StringComparer.Ordinal);

    public int Lineas { get; private set; }
    public int Errores { get; private set; }
    public IReadOnlyDictionary<string, Ruta> PorRuta => _rutas;

    public void Agregar(ReadOnlySpan<char> linea)
    {
        // TODO
        throw new NotImplementedException();
    }
}
