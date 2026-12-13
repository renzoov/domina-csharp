decimal[] precios = [10m, 25.5m, 4m];
Console.WriteLine(Total(in precios[1], 3));

decimal Total(in decimal precio, int cantidad)
{
    // precio = 0;   // error CS8331: un parámetro «in» es de solo lectura
    return precio * cantidad;
}
