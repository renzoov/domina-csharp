using System.Linq.Expressions;

Func<int, bool> comoCodigo = x => x > 5 && x < 10;
Expression<Func<int, bool>> comoDatos = x => x > 5 && x < 10;

Console.WriteLine(comoCodigo(7));
Console.WriteLine(comoDatos);
Console.WriteLine(comoDatos.Body.NodeType);

var cuerpo = (BinaryExpression)comoDatos.Body;
Console.WriteLine($"Izquierda: {cuerpo.Left}");
Console.WriteLine($"Derecha: {cuerpo.Right}");

Func<int, bool> compilada = comoDatos.Compile();
Console.WriteLine(compilada(12));
