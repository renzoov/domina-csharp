int dia = 6;

switch (dia)
{
    case 1:
        Console.WriteLine("Lunes: empieza la semana");
        break;
    case 6:
    case 7:
        Console.WriteLine("Fin de semana");
        break;
    default:
        Console.WriteLine("Día de trabajo");
        break;
}
