IRegistro consola = new RegistroConsola();
consola.Escribir("Arrancando");
consola.Error("Algo falló");

Console.WriteLine(IRegistro.Crear().GetType().Name);

interface IRegistro
{
    void Escribir(string mensaje);

    // Implementación por defecto: quien implemente la interfaz no está obligado a escribirla
    void Error(string mensaje) => Escribir($"[ERROR] {mensaje}");

    // Miembro estático en la interfaz
    static IRegistro Crear() => new RegistroConsola();
}

class RegistroConsola : IRegistro
{
    public void Escribir(string mensaje) => Console.WriteLine(mensaje);
}
