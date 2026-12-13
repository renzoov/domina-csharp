Pedido[] pedidos =
[
    new("Ada", 1200m, new("Lima", "PE")),
    new("Grace", 80m, new("Austin", "US")),
    new("Linus", 300m, new("Helsinki", "FI")),
    new("Ana", 40m, new("Arequipa", "PE")),
];

foreach (var p in pedidos)
    Console.WriteLine($"{p.Cliente}: {Envio(p)}");

string Envio(Pedido p) => p switch
{
    { Total: >= 1000m } => "gratis (pedido grande)",
    { Destino.Pais: "PE", Destino.Ciudad: "Lima" } => "local, 10.00",
    { Destino.Pais: "PE" } => "nacional, 15.00",
    _ => "internacional, 40.00",
};

record Direccion(string Ciudad, string Pais);
record Pedido(string Cliente, decimal Total, Direccion Destino);
