Aviso avisos = PorConsola;
avisos += PorCorreo;
avisos += PorSms;
avisos("Pedido enviado");

avisos -= PorCorreo;
Console.WriteLine("--");
avisos("Pedido entregado");

void PorConsola(string m) => Console.WriteLine($"[consola] {m}");
void PorCorreo(string m) => Console.WriteLine($"[correo] {m}");
void PorSms(string m) => Console.WriteLine($"[sms] {m}");

delegate void Aviso(string mensaje);
