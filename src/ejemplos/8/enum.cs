Estado e = Estado.Enviado;
Console.WriteLine(e);
Console.WriteLine((int)e);
Console.WriteLine(e == Estado.Enviado);

Console.WriteLine(Enum.Parse<Estado>("Entregado"));
Console.WriteLine(Enum.IsDefined((Estado)7));
Console.WriteLine(string.Join(", ", Enum.GetNames<Estado>()));

string texto = e switch
{
    Estado.Pendiente => "Esperando el pago",
    Estado.Enviado => "En camino",
    Estado.Entregado => "Recibido",
    _ => "Desconocido",
};
Console.WriteLine(texto);

enum Estado { Pendiente, Enviado = 5, Entregado }
