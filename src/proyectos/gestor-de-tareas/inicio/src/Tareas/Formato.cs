namespace Tareas;

// Cómo se ve una tarea en la consola:  [ ]   1  Pagar la luz · alta · vence en 2 días · #casa
public static class Formato
{
    public static string Linea(Tarea t, DateOnly hoy)
    {
        var partes = new List<string> { $"[{(t.Hecha ? 'x' : ' ')}] {t.Id,3}  {t.Titulo}" };
        if (t.Prioridad != Prioridad.Media) partes.Add(t.Prioridad.ToString().ToLowerInvariant());
        if (t.Vence is { } dia)
            partes.Add(!t.Hecha && dia < hoy ? $"¡venció {Consultas.Cuando(dia, hoy)}!" : $"vence {Consultas.Cuando(dia, hoy)}");
        if (t.Etiquetas.Count > 0) partes.Add(string.Join(' ', t.Etiquetas.Select(e => "#" + e)));
        return string.Join(" · ", partes);
    }
}
