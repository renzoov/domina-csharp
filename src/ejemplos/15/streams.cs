using System.Text;

string ruta = Path.Combine(Path.GetTempPath(), "datos.csv");

using (var escritor = new StreamWriter(ruta))
{
    escritor.WriteLine("producto,precio");
    escritor.WriteLine("café,12.5");
    escritor.WriteLine("pan,0.4");
}

using (var lector = new StreamReader(ruta))
{
    string? linea;
    while ((linea = lector.ReadLine()) is not null)
        Console.WriteLine(linea.Replace(',', '\t'));
}

using (var fs = File.OpenRead(ruta))
{
    byte[] primeros = new byte[8];
    int leidos = fs.Read(primeros);
    Console.WriteLine($"{leidos} bytes: {Convert.ToHexString(primeros)}");
    Console.WriteLine($"como texto: {Encoding.UTF8.GetString(primeros)}");
}

using var memoria = new MemoryStream();
memoria.Write("¡ñ!"u8);
Console.WriteLine($"«¡ñ!» en UTF-8 son {memoria.Length} bytes");
File.Delete(ruta);
