using System.Runtime.CompilerServices;

namespace Fuga;

public static class Etiquetas
{
    // Una ConditionalWeakTable no mantiene vivas a sus claves: cuando el objeto se libera, su etiqueta también.
    private static readonly ConditionalWeakTable<object, string> _etiquetas = new();

    public static void Poner(object objeto, string etiqueta) => _etiquetas.AddOrUpdate(objeto, etiqueta);

    public static string? Leer(object objeto) => _etiquetas.TryGetValue(objeto, out var etiqueta) ? etiqueta : null;
}
