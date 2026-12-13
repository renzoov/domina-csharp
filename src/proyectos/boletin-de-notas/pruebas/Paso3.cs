static class Paso3
{
    [Prueba("Elige al de mejor promedio")]
    static void Mejor() => Afirmar.Igual("Lucía", Boletin.MejorAlumno(new() { ["Ana"] = [14, 16, 18], ["Lucía"] = [17, 18, 17], ["Mateo"] = [15, 15, 15] }));

    [Prueba("En un empate gana el primero")]
    static void Empate() => Afirmar.Igual("Ana", Boletin.MejorAlumno(new() { ["Ana"] = [15, 17], ["Beto"] = [16, 16], ["Caro"] = [10, 12] }), "Ana y Beto empatan con 16");

    [Prueba("Sin alumnos devuelve null")]
    static void Vacio() => Afirmar.Nulo(Boletin.MejorAlumno([]), "MejorAlumno de un curso vacío");
}
