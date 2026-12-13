Saludar("Ada");
Saludar("Linus");

int resultado = Sumar(2, 3);
Console.WriteLine(resultado);
Console.WriteLine(Sumar(10, Sumar(1, 1)));

void Saludar(string nombre)
{
    Console.WriteLine($"¡Hola, {nombre}!");
}

int Sumar(int a, int b)
{
    return a + b;
}
