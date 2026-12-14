namespace LectorDeLogs;

public class Estadisticas
{
    private readonly Dictionary<string, Ruta> _rutas = new(StringComparer.Ordinal);

    public int Lineas { get; private set; }
    public int Errores { get; private set; }
    public IReadOnlyDictionary<string, Ruta> PorRuta => _rutas;

    public void Agregar(ReadOnlySpan<char> linea)
    {
        var ruta = Analizador.Campo(linea, 3);
        int ms = Analizador.LeerDuracion(linea);
        if (Analizador.LeerNivel(linea) == Nivel.Error) Errores++;
        Lineas++;

        // Buscar con el span: el string de la ruta se crea solo la primera vez que aparece.
        var porSpan = _rutas.GetAlternateLookup<ReadOnlySpan<char>>();
        porSpan.TryGetValue(ruta, out var r);
        porSpan[ruta] = new Ruta(r.Pedidos + 1, r.TotalMs + ms);
    }
}
