using System.Text.Json;
using System.Text.Json.Nodes;

string json = """
{
  "ciudad": "Cusco",
  "altitud": 3399,
  "lugares": ["Sacsayhuamán", "Qorikancha"],
  "clima": { "min": 0, "max": 19 }
}
""";

using var doc = JsonDocument.Parse(json);
var raiz = doc.RootElement;
Console.WriteLine(raiz.GetProperty("ciudad").GetString());
Console.WriteLine(raiz.GetProperty("clima").GetProperty("max").GetInt32());
foreach (var l in raiz.GetProperty("lugares").EnumerateArray())
    Console.WriteLine($"- {l.GetString()}");

var nodo = JsonNode.Parse(json)!;
nodo["altitud"] = 3400;
nodo["lugares"]!.AsArray().Add("Pisac");
Console.WriteLine(nodo.ToJsonString());
