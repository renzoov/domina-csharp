static class Paso4
{
    [Prueba("Ordena por nombre")]
    static void Orden()
    {
        var a = new Agenda();
        foreach (var n in new[] { "Zoe", "Beto", "Ana" }) a.Agregar(new() { Nombre = n, Telefono = "900 000 000" });
        Afirmar.SecuenciaIgual(["Ana", "Beto", "Zoe"], a.Ordenados().Select(c => c.Nombre));
    }

    [Prueba("«Ángel» va con la A, no al final")]
    static void Tildes()
    {
        var a = new Agenda();
        foreach (var n in new[] { "Zoe", "Ángel", "Beto", "Ana" }) a.Agregar(new() { Nombre = n, Telefono = "900 000 000" });
        Afirmar.SecuenciaIgual(["Ana", "Ángel", "Beto", "Zoe"], a.Ordenados().Select(c => c.Nombre));
    }

    [Prueba("Ordenar no cambia la agenda")]
    static void NoCambia()
    {
        var a = new Agenda();
        a.Agregar(new() { Nombre = "Zoe", Telefono = "900 000 000" });
        a.Agregar(new() { Nombre = "Ana", Telefono = "900 000 000" });
        a.Ordenados().Clear();
        Afirmar.Igual(2, a.Cantidad, "Cantidad después de vaciar la lista que devolvió Ordenados()");
    }
}
