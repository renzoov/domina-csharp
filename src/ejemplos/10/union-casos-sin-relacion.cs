Entrada[] entradas = ["42", 3.5, 10, new Uri("https://dot.net")];
foreach (Entrada e in entradas)
    Console.WriteLine(Procesar(e));

string Procesar(Entrada e) => e switch
{
    string s => $"texto: {s}",
    int n => $"entero: {n}",
    double d => $"decimal: {d}",
    Uri u => $"dirección: {u.Host}",
};

union Entrada(string, int, double, Uri);
