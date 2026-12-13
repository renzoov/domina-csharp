using System.Text.Json;

Id[] ids = [42, "pe-0007", 15];
string json = JsonSerializer.Serialize(ids);
Console.WriteLine(json);

foreach (var id in JsonSerializer.Deserialize<Id[]>(json)!)
    Console.WriteLine(id switch
    {
        int n => $"número {n}",
        string s => $"código {s}",
        null => "nada",
    });

union Id(int, string);
