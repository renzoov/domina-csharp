// Las piezas de la máquina. Son records: se comparan por valor y sirven para el pattern matching.

// Lo que puede hacer quien usa la máquina.
public abstract record Accion;
public record Moneda(int Centimos) : Accion;
public record Elegir(string Codigo) : Accion;
public record Cancelar : Accion;

// En qué está la máquina.
public abstract record Estado;
public record Esperando : Estado;
public record ConSaldo(int Saldo) : Estado;

// Lo que devuelve Procesar: el estado nuevo y lo que muestra la pantalla.
public record Respuesta(Estado Estado, string Mensaje);

public static class Catalogo
{
    public static readonly Dictionary<string, (string Nombre, int Precio)> Productos = new()
    {
        ["A1"] = ("Agua", 150), ["A2"] = ("Galletas", 200), ["A3"] = ("Jugo", 180),
        ["B1"] = ("Chocolate", 250), ["B2"] = ("Maní", 120), ["B3"] = ("Café", 300),
    };
}

public static class Dinero
{
    // 150 → "1.50"
    public static string Texto(int centimos) => $"{centimos / 100}.{centimos % 100:00}";
}
