Console.WriteLine(Saludo("Ada"));
Console.WriteLine(Saludo("Ada", "Buenas noches"));
Console.WriteLine(Saludo(nombre: "Grace", signos: 3));
Console.WriteLine(Saludo(signos: 0, nombre: "Linus"));

string Saludo(string nombre, string saludo = "Hola", int signos = 1)
{
    return $"{saludo}, {nombre}{new string('!', signos)}";
}
