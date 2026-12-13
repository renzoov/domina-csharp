static class Paso2
{
    static Contacto C(string nombre) => new() { Nombre = nombre, Telefono = "987 654 321" };

    [Prueba("Agregar suma un contacto")]
    static void Suma()
    {
        var a = new Agenda();
        Afirmar.Verdadero(a.Agregar(C("Ana Torres")), "Agregar devolvió false con un contacto nuevo");
        Afirmar.Igual(1, a.Cantidad, "Cantidad después de agregar uno");
    }

    [Prueba("No agrega dos con el mismo nombre")]
    static void Repetido()
    {
        var a = new Agenda();
        a.Agregar(C("Ana Torres"));
        Afirmar.Falso(a.Agregar(C("Ana Torres")), "Agregar devolvió true con un nombre repetido");
        Afirmar.Igual(1, a.Cantidad, "Cantidad después de intentar repetir");
    }

    [Prueba("El nombre repetido no distingue mayúsculas")]
    static void Mayusculas()
    {
        var a = new Agenda();
        a.Agregar(C("Ana Torres"));
        Afirmar.Falso(a.Agregar(C("ANA TORRES")), "«ANA TORRES» es el mismo contacto que «Ana Torres»");
    }
}
