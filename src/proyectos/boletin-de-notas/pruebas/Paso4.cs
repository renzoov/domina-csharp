static class Paso4
{
    static Dictionary<string, List<int>> Curso() => new() { ["Mateo"] = [15, 14, 16], ["Beto"] = [11, 8, 12], ["Ana"] = [14, 16, 18], ["Caro"] = [11, 11, 11] };

    [Prueba("Deja afuera a los que no llegan a 11")]
    static void Filtra() => Afirmar.Falso(Boletin.Aprobados(Curso()).Contains("Beto"), "Beto tiene 10.3 y aparece como aprobado");

    [Prueba("Con 11 justo, aprueba")]
    static void Justo() => Afirmar.Verdadero(Boletin.Aprobados(Curso()).Contains("Caro"), "Caro tiene 11.0 y no aparece como aprobada");

    [Prueba("Están en orden alfabético")]
    static void Orden() => Afirmar.SecuenciaIgual(["Ana", "Caro", "Mateo"], Boletin.Aprobados(Curso()));

    [Prueba("Respeta otra nota mínima")]
    static void OtraMinima() => Afirmar.SecuenciaIgual(["Ana", "Mateo"], Boletin.Aprobados(Curso(), 14), "Aprobados(curso, 14)");
}
