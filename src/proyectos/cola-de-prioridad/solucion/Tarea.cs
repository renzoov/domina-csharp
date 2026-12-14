public record Tarea(string Nombre, int Prioridad) : IComparable<Tarea>
{
    public int CompareTo(Tarea? otra)
    {
        if (otra is null) return -1;
        int porPrioridad = Prioridad.CompareTo(otra.Prioridad);
        return porPrioridad != 0 ? porPrioridad : string.CompareOrdinal(Nombre, otra.Nombre);
    }

    public override string ToString() => $"{Nombre} ({Prioridad})";
}
