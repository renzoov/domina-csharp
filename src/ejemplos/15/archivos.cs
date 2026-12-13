string ruta = Path.Combine(Path.GetTempPath(), "notas.txt");

File.WriteAllText(ruta, "Primera línea\n");
File.AppendAllLines(ruta, ["Segunda línea", "Tercera línea"]);

Console.WriteLine(File.Exists(ruta));
foreach (string linea in File.ReadLines(ruta))
    Console.WriteLine($"> {linea}");

Console.WriteLine(Path.GetFileName(ruta));
Console.WriteLine(Path.GetExtension(ruta));
Console.WriteLine(new FileInfo(ruta).Length + " bytes");
File.Delete(ruta);
Console.WriteLine(File.Exists(ruta));
