static class Paso1
{
    [Prueba("Muestra nombre y teléfono")]
    static void Simple() => Afirmar.Igual("Ana Torres · 987 654 321", new Contacto { Nombre = "Ana Torres", Telefono = "987 654 321" }.ToString());

    [Prueba("Si tiene correo, también lo muestra")]
    static void ConCorreo() => Afirmar.Igual("Juan Pérez · 912 345 678 · juan@correo.pe",
        new Contacto { Nombre = "Juan Pérez", Telefono = "912 345 678", Correo = "juan@correo.pe" }.ToString());

    [Prueba("Funciona en una interpolación")]
    static void Interpolado() => Afirmar.Igual("[Ana · 900 000 000]", $"[{new Contacto { Nombre = "Ana", Telefono = "900 000 000" }}]");
}
