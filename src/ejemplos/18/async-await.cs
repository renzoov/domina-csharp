Console.WriteLine("1. pido la descarga");
Task<string> descarga = DescargarAsync("datos.json");
Console.WriteLine("3. mientras tanto, hago otra cosa");
string contenido = await descarga;
Console.WriteLine($"5. recibí: {contenido}");

async Task<string> DescargarAsync(string archivo)
{
    Console.WriteLine($"2. empieza la descarga de {archivo}");
    await Task.Delay(200);                 // aquí el método se suspende y devuelve el control
    Console.WriteLine("4. la descarga terminó");
    return "{ \"ok\": true }";
}
