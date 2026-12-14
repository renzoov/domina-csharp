namespace Tareas;

// Tarea 1: convierte los argumentos de la línea de comandos en un Comando.
public static class Interprete
{
    public const string Uso = """
        Uso:
          tareas agregar "<título>" [--prioridad baja|media|alta] [--vence AAAA-MM-DD] [--etiqueta <e>]…
          tareas hecha <id>
          tareas borrar <id>
          tareas listar [--pendientes] [--etiqueta <e>] [--orden id|vence|prioridad]
        """;

    public static Comando Leer(string[] args)
    {
        // TODO
        throw new NotImplementedException();
    }
}
