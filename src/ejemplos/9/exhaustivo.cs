Console.WriteLine(Descuento(Membresia.Oro));

decimal Descuento(Membresia m) => m switch
{
    Membresia.Basica => 0m,
    Membresia.Plata => 0.05m,
};

enum Membresia { Basica, Plata, Oro }
