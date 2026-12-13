string[] palabras = ["roma", "amor", "perro", "mora", "ramo", "porre", "gato"];
// Agrupa los anagramas y escribe cada grupo separado por comas, en el orden en que aparece su primera palabra.
var grupos = new Dictionary<string, List<string>>();
foreach (string p in palabras)
{
    char[] l = p.ToCharArray();
    Array.Sort(l);
    string clave = new string(l);
    if (!grupos.TryGetValue(clave, out var lista))
    {
        lista = [];
        grupos[clave] = lista;
    }
    lista.Add(p);
}
foreach (var grupo in grupos.Values)
    Console.WriteLine(string.Join(", ", grupo));
