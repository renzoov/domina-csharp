IEnumerable<string> textos = ["a", "b"];
IEnumerable<object> objetos = textos;        // covarianza: out T
Console.WriteLine(objetos.Count());

Action<object> imprimir = o => Console.WriteLine($"objeto: {o}");
Action<string> imprimirTexto = imprimir;     // contravarianza: in T
imprimirTexto("hola");

Func<string> dameTexto = () => "texto";
Func<object> dameObjeto = dameTexto;
Console.WriteLine(dameObjeto());
