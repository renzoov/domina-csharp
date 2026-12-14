namespace Fuga;

// Tarea 3: le pega un texto a cualquier objeto, para los logs. El objeto no sabe nada de su etiqueta.
public static class Etiquetas
{
    // TODO: un diccionario guarda sus claves para siempre.
    private static readonly Dictionary<object, string> _etiquetas = new(ReferenceEqualityComparer.Instance);

    public static void Poner(object objeto, string etiqueta)
    {
        lock (_etiquetas) _etiquetas[objeto] = etiqueta;
    }

    public static string? Leer(object objeto)
    {
        lock (_etiquetas) return _etiquetas.GetValueOrDefault(objeto);
    }
}
