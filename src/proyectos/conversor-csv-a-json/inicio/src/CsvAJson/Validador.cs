using System.Globalization;

namespace CsvAJson;

public static class Validador
{
    // Tarea 2: convierte los campos de una fila en un Producto, o en un Error que explica qué está mal:
    //   «Línea 4: se esperaban 5 campos y hay 3»
    //   «Línea 4: falta el código»
    //   «Línea 4: el precio «abc» no es un número»
    //   «Línea 4: el stock «-3» no es válido»          (tiene que ser un entero, 0 o más)
    //   «Línea 4: la fecha «15/01/2026» no tiene el formato AAAA-MM-DD»
    // El precio usa punto decimal, sin importar el idioma de la computadora.
    public static Fila Convertir(int linea, string[] campos)
    {
        // TODO
        throw new NotImplementedException();
    }
}
