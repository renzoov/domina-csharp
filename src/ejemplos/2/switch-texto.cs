string comando = "salir";

switch (comando.ToLower())
{
    case "ayuda":
        Console.WriteLine("Comandos: ayuda, saludar, salir");
        break;
    case "saludar":
        Console.WriteLine("¡Hola!");
        break;
    case "salir":
        Console.WriteLine("Hasta luego");
        break;
    default:
        Console.WriteLine($"No conozco «{comando}»");
        break;
}
