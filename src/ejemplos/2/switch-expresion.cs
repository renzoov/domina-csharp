int codigo = 404;

string mensaje = codigo switch
{
    200 => "OK",
    301 or 302 => "Redirección",
    404 => "No encontrado",
    >= 500 and < 600 => "Error del servidor",
    _ => "Otro código",
};
Console.WriteLine(mensaje);

decimal Envio(decimal total) => total switch
{
    < 0 => throw new ArgumentException("Total negativo"),
    < 500 => 99m,
    < 1000 => 49m,
    _ => 0m,
};
Console.WriteLine(Envio(350m));
Console.WriteLine(Envio(1200m));
