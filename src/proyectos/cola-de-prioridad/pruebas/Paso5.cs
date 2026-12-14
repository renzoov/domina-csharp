static class Paso5
{
    [Prueba("Los 2 más chicos de una lista de números")]
    static void Numeros() => Afirmar.SecuenciaIgual([3, 7], Prioridades.LosPrimeros([42, 7, 19, 3, 25], 2));

    [Prueba("Funciona con tareas")]
    static void Tareas() => Afirmar.SecuenciaIgual(["Servidor"],
        Prioridades.LosPrimeros([new Tarea("Correos", 3), new Tarea("Servidor", 1)], 1).Select(t => t.Nombre));

    [Prueba("Si pides más de los que hay, devuelve todos")]
    static void Todos() => Afirmar.SecuenciaIgual(["a", "b"], Prioridades.LosPrimeros(["b", "a"], 10));

    [Prueba("Con k = 0 devuelve una lista vacía")]
    static void Cero() => Afirmar.Igual(0, Prioridades.LosPrimeros([1, 2], 0).Count);

    [Prueba("Un k negativo lanza ArgumentOutOfRangeException")]
    static void Negativo() => Afirmar.Lanza<ArgumentOutOfRangeException>(() => Prioridades.LosPrimeros([1, 2], -1));
}
