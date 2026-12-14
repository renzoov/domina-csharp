namespace LectorDeLogs;

public enum Nivel { Info, Warn, Error }

// Lo que se junta de cada ruta.
public readonly record struct Ruta(int Pedidos, long TotalMs)
{
    public double Promedio => Pedidos == 0 ? 0 : (double)TotalMs / Pedidos;
}
