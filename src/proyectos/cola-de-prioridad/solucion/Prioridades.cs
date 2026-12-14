public static class Prioridades
{
    public static List<T> LosPrimeros<T>(IEnumerable<T> items, int k) where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        var cola = new ColaDePrioridad<T>();
        foreach (var item in items) cola.Encolar(item);
        List<T> resultado = [];
        while (resultado.Count < k && !cola.EstaVacia) resultado.Add(cola.Desencolar());
        return resultado;
    }
}
