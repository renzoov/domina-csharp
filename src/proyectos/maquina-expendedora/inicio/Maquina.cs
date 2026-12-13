public static class Maquina
{
    // Paso 1: 10, 20, 50, 100 o 200 céntimos.
    public static bool EsMonedaValida(int centimos)
    {
        throw new NotImplementedException();
    }

    // Pasos 2 a 4: qué pasa con cada acción en cada estado.
    public static Respuesta Procesar(Estado estado, Accion accion) => (estado, accion) switch
    {
        // Paso 2: monedas
        // Paso 3: elegir con saldo
        // Paso 4: cancelar, y lo que no se puede sin saldo
        _ => throw new NotImplementedException(),
    };

    // Paso 5: las monedas del vuelto, de la más grande a la más chica.
    public static int[] Vuelto(int centimos)
    {
        throw new NotImplementedException();
    }

    // Paso 5: «Sin vuelto», «Una moneda de 0.50» o «3 monedas, de 0.50 a 0.10».
    public static string DescribirVuelto(int[] monedas)
    {
        throw new NotImplementedException();
    }
}
