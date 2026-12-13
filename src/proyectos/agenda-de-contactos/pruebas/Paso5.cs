static class Paso5
{
    [Prueba("Un nombre en blanco lanza ArgumentException")]
    static void SinNombre() => Afirmar.Lanza<ArgumentException>(() => new Agenda().Agregar(new() { Nombre = "   ", Telefono = "987 654 321" }), "nombre \"   \"");

    [Prueba("Un teléfono con menos de 9 dígitos lanza ArgumentException")]
    static void TelefonoCorto() => Afirmar.Lanza<ArgumentException>(() => new Agenda().Agregar(new() { Nombre = "Ana", Telefono = "987 654" }), "teléfono \"987 654\"");

    [Prueba("Un correo sin @ lanza ArgumentException")]
    static void CorreoMalo() => Afirmar.Lanza<ArgumentException>(() => new Agenda().Agregar(new() { Nombre = "Ana", Telefono = "987 654 321", Correo = "ana.correo.pe" }), "correo \"ana.correo.pe\"");

    [Prueba("Los datos válidos se siguen agregando")]
    static void Validos()
    {
        var a = new Agenda();
        Afirmar.Verdadero(a.Agregar(new() { Nombre = "Ana", Telefono = "987654321", Correo = "ana@correo.pe" }), "no agregó un contacto válido");
        Afirmar.Verdadero(a.Agregar(new() { Nombre = "Juan", Telefono = "912 345 678" }), "no agregó un contacto sin correo");
    }
}
