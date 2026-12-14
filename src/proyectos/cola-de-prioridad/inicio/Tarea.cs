public record Tarea(string Nombre, int Prioridad) : IComparable<Tarea>
{
    // Paso 4: primero la de menor Prioridad; si empatan, por Nombre.
    public int CompareTo(Tarea? otra)
    {
        throw new NotImplementedException();
    }

    public override string ToString() => $"{Nombre} ({Prioridad})";
}
