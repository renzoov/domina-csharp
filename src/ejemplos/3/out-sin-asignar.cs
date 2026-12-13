bool Buscar(string texto, out int posicion)
{
    if (texto.Length == 0)
        return false;
    posicion = 0;
    return true;
}
Console.WriteLine(Buscar("", out int p));
