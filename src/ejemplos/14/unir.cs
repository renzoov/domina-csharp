Cliente[] clientes = [new(1, "Ada"), new(2, "Grace"), new(3, "Linus")];
Pedido[] pedidos = [new(101, 1, 50m), new(102, 2, 30m), new(103, 1, 20m)];

var unidos = clientes.Join(pedidos,
    c => c.Id,
    p => p.ClienteId,
    (c, p) => $"{c.Nombre} → pedido {p.Numero} (S/ {p.Total})");
foreach (var x in unidos) Console.WriteLine(x);

Console.WriteLine("--");
var porCliente = clientes.GroupJoin(pedidos,
    c => c.Id,
    p => p.ClienteId,
    (c, ps) => $"{c.Nombre}: S/ {ps.Sum(p => p.Total)} (pedidos: {ps.Count()})");
foreach (var x in porCliente) Console.WriteLine(x);

Console.WriteLine("--");
var conCero = clientes.LeftJoin(pedidos,
    c => c.Id,
    p => p.ClienteId,
    (c, p) => $"{c.Nombre}: {p?.Numero.ToString() ?? "sin pedidos"}");
foreach (var x in conCero) Console.WriteLine(x);

record Cliente(int Id, string Nombre);
record Pedido(int Numero, int ClienteId, decimal Total);
