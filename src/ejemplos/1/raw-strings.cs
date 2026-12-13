string nombre = "Ada";
string json = $$"""
    {
      "nombre": "{{nombre}}",
      "lenguaje": "C#"
    }
    """;
Console.WriteLine(json);
