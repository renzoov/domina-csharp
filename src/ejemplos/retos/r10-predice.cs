string[] lineas = ["sumar 2 3", "decir hola", "salir"];
Comando[] comandos = new Comando[4];
for (int i = 0; i < lineas.Length; i++)
    comandos[i] = Leer(lineas[i]);

foreach (var c in comandos)
{
    Console.WriteLine(c switch
    {
        Sumar s => $"= {s.A + s.B}",
        Decir d => d.Texto.ToUpper(),
        Salir => "adiós",
        null => "(vacío)",
    });
}

Comando Leer(string linea) => linea.Split(' ') switch
{
    ["sumar", var a, var b] => new Sumar(int.Parse(a), int.Parse(b)),
    ["decir", var t] => new Decir(t),
    _ => new Salir(),
};

record Sumar(int A, int B);
record Decir(string Texto);
record Salir;
union Comando(Sumar, Decir, Salir);
