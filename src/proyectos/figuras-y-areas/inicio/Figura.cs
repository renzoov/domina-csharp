// La base de todas las figuras. Es abstracta: no se puede hacer new Figura(), solo de sus derivadas.
public abstract class Figura
{
    public abstract string Nombre { get; }
    public abstract double Area();
    public abstract double Perimetro();

    // Paso 1: «Círculo: área 78.54, perímetro 31.42» (con dos decimales).
    public string Describir()
    {
        throw new NotImplementedException();
    }

    // Paso 5: Figura implementa IComparable<Figura> y compara por área.
}
