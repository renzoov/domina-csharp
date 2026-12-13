// Sin ningún «using» arriba: el proyecto ya importa System, System.IO, System.Linq y otros.
string archivo = "informe-final.pdf";
Console.WriteLine(Path.GetExtension(archivo));              // System.IO
Console.WriteLine(Path.GetFileNameWithoutExtension(archivo));

List<int> numeros = [4, 8, 15, 16, 23, 42];                // System.Collections.Generic
Console.WriteLine(numeros.Where(n => n > 10).Count());     // System.Linq
