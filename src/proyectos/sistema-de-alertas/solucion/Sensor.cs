public class Sensor(string nombre)
{
    public string Nombre { get; } = nombre;

    public List<string> Errores { get; } = [];

    public event Action<Lectura>? Midio;

    public void Medir(double valor)
    {
        var lectura = new Lectura(Nombre, valor);
        foreach (Action<Lectura> suscriptor in Midio?.GetInvocationList() ?? [])
        {
            try { suscriptor(lectura); }
            catch (Exception e) { Errores.Add($"Falló un suscriptor: {e.Message}"); }
        }
    }
}
