namespace CsvAJson;

public record Producto(string Codigo, string Nombre, decimal Precio, int Stock, DateOnly Alta);

// Lo que sale de validar una fila: un producto, o el motivo por el que no se pudo leer.
public record Error(string Mensaje);

public union Fila(Producto, Error);

// Lo que informa la conversión de un archivo.
public record Informe(int Convertidos, List<string> Errores);
