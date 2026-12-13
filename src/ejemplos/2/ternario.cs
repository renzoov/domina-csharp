int stock = 0;
string estado = stock > 0 ? "Disponible" : "Agotado";
Console.WriteLine(estado);

int cantidad = 1;
Console.WriteLine($"{cantidad} {(cantidad == 1 ? "artículo" : "artículos")}");
