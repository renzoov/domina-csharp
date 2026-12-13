var semana = new Semana();
semana["lunes"] = 8;
semana["viernes"] = 6;
Console.WriteLine($"{semana["lunes"]} horas el lunes, {semana[4]} el viernes");
Console.WriteLine($"Total: {semana.Total}");

class Semana
{
    private static readonly string[] Dias = ["lunes", "martes", "miércoles", "jueves", "viernes"];
    private readonly int[] horas = new int[5];

    public int this[int i]
    {
        get => horas[i];
        set => horas[i] = value;
    }

    public int this[string dia]
    {
        get => horas[Array.IndexOf(Dias, dia)];
        set => horas[Array.IndexOf(Dias, dia)] = value;
    }

    public int Total => horas.Sum();
}
