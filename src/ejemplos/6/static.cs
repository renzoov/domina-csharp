var a = new Ticket();
var b = new Ticket();
var c = new Ticket();
Console.WriteLine($"{a.Numero} {b.Numero} {c.Numero}");
Console.WriteLine($"Emitidos: {Ticket.Emitidos}");
Console.WriteLine(Conversor.KmAMillas(42.195).ToString("F2"));

class Ticket
{
    public static int Emitidos { get; private set; }
    public int Numero { get; }

    public Ticket() => Numero = ++Emitidos;
}

static class Conversor
{
    public const double MillasPorKm = 0.621371;
    public static double KmAMillas(double km) => km * MillasPorKm;
}
