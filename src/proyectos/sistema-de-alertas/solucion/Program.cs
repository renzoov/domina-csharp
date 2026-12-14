var cocina = new Sensor("cocina");
var servidores = new Sensor("servidores");
foreach (var s in new[] { cocina, servidores })
    s.Midio += l => Console.WriteLine($"{l.Sensor} mide {l.Valor:0.0}");

Action<Lectura> alerta = l => Console.WriteLine($"  ⚠ ALERTA {l.Sensor}: {l.Valor:0.0}");
Central.Suscribir(cocina, Condiciones.MayorQue(30), alerta);
var registro = Central.Suscribir(servidores, Condiciones.MayorQue(40), alerta);

cocina.Medir(24.0);
cocina.Medir(31.5);
servidores.Medir(45.0);
registro.Dispose();
Console.WriteLine("  (el registro se dio de baja)");
Central.Suscribir(servidores, Condiciones.Y(Condiciones.DelSensor("servidores"), Condiciones.MayorQue(48)), alerta);
servidores.Medir(50.0);
