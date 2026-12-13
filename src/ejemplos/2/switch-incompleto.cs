int n = 7;
string tamaño = n switch
{
    < 5 => "chico",
    < 10 => "mediano",
};
Console.WriteLine(tamaño);

int m = 50;
Console.WriteLine(m switch { < 5 => "chico", < 10 => "mediano" });
