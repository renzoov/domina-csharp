dynamic x = 10;
Console.WriteLine(x + 5);          // se resuelve al ejecutar
x = "hola";
Console.WriteLine(x.ToUpper());    // ahora es un string
x = new List<int> { 1, 2, 3 };
Console.WriteLine(x.Count);

dynamic persona = new System.Dynamic.ExpandoObject();
persona.Nombre = "Ada";            // propiedades que se crean al vuelo
persona.Saludar = (Func<string>)(() => $"Hola, soy {persona.Nombre}");
Console.WriteLine(persona.Saludar());

try
{
    dynamic n = 42;
    n.Volar();                     // compila, pero falla al ejecutar
}
catch (Exception e)
{
    Console.WriteLine(e.GetType().Name);
}
