static class Paso3
{
    static Agenda Llena()
    {
        var a = new Agenda();
        a.Agregar(new() { Nombre = "Ana Torres", Telefono = "987 654 321" });
        a.Agregar(new() { Nombre = "Juan Pérez", Telefono = "912 345 678" });
        a.Agregar(new() { Nombre = "Lucía Ríos", Telefono = "955 111 222" });
        return a;
    }

    [Prueba("Buscar(\"an\") encuentra a Ana y a Juan")]
    static void PorNombre() => Afirmar.SecuenciaIgual(["Ana Torres", "Juan Pérez"], Llena().Buscar("an").Select(c => c.Nombre));

    [Prueba("No importan las mayúsculas")]
    static void Mayusculas() => Afirmar.SecuenciaIgual(["Lucía Ríos"], Llena().Buscar("LUC").Select(c => c.Nombre), "Buscar(\"LUC\")");

    [Prueba("También busca en el teléfono")]
    static void PorTelefono() => Afirmar.SecuenciaIgual(["Juan Pérez"], Llena().Buscar("912").Select(c => c.Nombre), "Buscar(\"912\")");

    [Prueba("Sin resultados devuelve una lista vacía")]
    static void Nada() => Afirmar.Igual(0, Llena().Buscar("zz").Count, "resultados de Buscar(\"zz\")");
}
