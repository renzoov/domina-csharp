public class Sensor(string nombre)
{
    public string Nombre { get; } = nombre;

    // Paso 5: los errores de los suscriptores que fallaron.
    public List<string> Errores { get; } = [];

    // Quien quiera enterarse de cada medición se suscribe con sensor.Midio += ...
    public event Action<Lectura>? Midio;

    // Pasos 1 y 5: crea la Lectura y avisa a los suscritos.
    public void Medir(double valor)
    {
        throw new NotImplementedException();
    }
}
