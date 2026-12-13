try
{
    Saludar(null!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"Parámetro: {e.ParamName}");
}

void Saludar(string nombre)
{
    ArgumentNullException.ThrowIfNull(nombre);
    Console.WriteLine($"Hola, {nombre}");
}
