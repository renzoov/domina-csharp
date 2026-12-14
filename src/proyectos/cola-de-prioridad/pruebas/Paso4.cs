static class Paso4
{
    [Prueba("Primero la de menor número de prioridad")]
    static void Prioridad() => Afirmar.Verdadero(new Tarea("B", 1).CompareTo(new Tarea("A", 2)) < 0, "una tarea de prioridad 1 debería ir antes que una de prioridad 2");

    [Prueba("Si empatan, por nombre")]
    static void Empate() => Afirmar.Verdadero(new Tarea("Ana", 2).CompareTo(new Tarea("Beto", 2)) < 0, "con la misma prioridad, «Ana» debería ir antes que «Beto»");

    [Prueba("La cola ordena tareas")]
    static void Cola()
    {
        var c = new ColaDePrioridad<Tarea>();
        foreach (var t in new Tarea[] { new("Correos", 3), new("Servidor", 1), new("Luz", 2), new("Agua", 2) }) c.Encolar(t);
        List<string> orden = [];
        while (!c.EstaVacia) orden.Add(c.Desencolar().Nombre);
        Afirmar.SecuenciaIgual(["Servidor", "Agua", "Luz", "Correos"], orden);
    }

    [Prueba("La misma cola sirve para textos")]
    static void Textos()
    {
        var c = new ColaDePrioridad<string>();
        foreach (var s in new[] { "pera", "kiwi", "uva" }) c.Encolar(s);
        Afirmar.Igual("kiwi", c.Desencolar());
    }
}
