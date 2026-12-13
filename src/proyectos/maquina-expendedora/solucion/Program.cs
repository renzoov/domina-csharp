// La máquina por consola: un número es una moneda (en céntimos), un código elige (A1…B3) y «x» cancela.
// Escribe las acciones en la caja de la consola, una por línea, y pulsa «Ejecutar ▶».
Estado estado = new Esperando();

while (Console.ReadLine() is { } linea)
{
    Accion accion = linea.Trim() switch
    {
        "x" or "X" => new Cancelar(),
        var texto when int.TryParse(texto, out var centimos) => new Moneda(centimos),
        var texto => new Elegir(texto.ToUpper()),
    };
    var respuesta = Maquina.Procesar(estado, accion);
    estado = respuesta.Estado;
    Console.WriteLine($"  {respuesta.Mensaje}");
}
