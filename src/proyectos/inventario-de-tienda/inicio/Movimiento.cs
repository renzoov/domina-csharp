public enum TipoMovimiento { Entrada, Salida }

// Un struct inmutable que se compara por valor: lo usarás en el paso 5.
public readonly record struct Movimiento(string Codigo, TipoMovimiento Tipo, int Cantidad);

// Cuánto hay de un producto. Es un struct: al asignarlo se copia entero.
public struct Existencia
{
    public int Cantidad;
}
