// Paso 1: conviértelo en un record posicional.
public class Producto
{
    public Producto(string codigo, string nombre, decimal precio)
    {
        Codigo = codigo;
        Nombre = nombre;
        Precio = precio;
    }

    public string Codigo { get; }
    public string Nombre { get; }
    public decimal Precio { get; }
}
