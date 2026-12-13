var u = new Usuario();
u.Nombre = "   ada lovelace  ";
Console.WriteLine($"[{u.Nombre}]");

class Usuario
{
    public string Nombre
    {
        get;
        set => field = value.Trim();
    } = "";
}
