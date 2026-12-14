Console.WriteLine(Doble(21));

static ref int Doble(int n)
{
    int resultado = n * 2;
    return ref resultado;
}
