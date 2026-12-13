using System.IO;

/// <summary>
/// La entrada de la consola para los programas del alumno: lee del texto dado y, como una terminal,
/// escribe en la salida lo que «se tecleó». Así «Edad: » seguido de ReadLine() muestra «Edad: 30».
/// Lo usan el motor del navegador (Compilador) y el verificador de ejemplos (Ejecutor), para que
/// las dos salidas sean idénticas.
/// </summary>
public sealed class EcoLector(string texto, TextWriter eco) : TextReader
{
    private readonly StringReader lector = new(texto);

    public override string? ReadLine()
    {
        var linea = lector.ReadLine();
        if (linea is not null) eco.WriteLine(linea);
        return linea;
    }

    public override int Read()
    {
        var c = lector.Read();
        if (c >= 0) eco.Write((char)c);
        return c;
    }

    public override int Peek() => lector.Peek();

    public override string ReadToEnd()
    {
        var resto = lector.ReadToEnd();
        eco.Write(resto);
        return resto;
    }
}
