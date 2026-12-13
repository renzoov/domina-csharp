public abstract class Figura : IComparable<Figura>
{
    public abstract string Nombre { get; }
    public abstract double Area();
    public abstract double Perimetro();

    public string Describir() => $"{Nombre}: área {Area():0.00}, perímetro {Perimetro():0.00}";

    public int CompareTo(Figura? otra) => otra is null ? 1 : Area().CompareTo(otra.Area());
}
