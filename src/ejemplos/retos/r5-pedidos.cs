string[] cantidades = ["3", "dos", "4", "5"];
int stock = 10;

foreach (string texto in cantidades)
{
    if (!int.TryParse(texto, out int cantidad))
    {
        Console.WriteLine($"«{texto}»: inválido");
        continue;
    }
    try
    {
        stock = Reservar(stock, cantidad);
        Console.WriteLine($"Reservados {cantidad}, quedan {stock}");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine(e.Message);
    }
}

int Reservar(int disponible, int pedido)
{
    if (pedido > disponible)
        throw new InvalidOperationException($"Sin stock para {pedido}: quedan {disponible}");
    return disponible - pedido;
}
