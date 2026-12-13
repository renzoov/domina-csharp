using System.Linq.Expressions;

// Construir x => x * 2 + 1 pieza por pieza
ParameterExpression x = Expression.Parameter(typeof(int), "x");
Expression cuerpo = Expression.Add(
    Expression.Multiply(x, Expression.Constant(2)),
    Expression.Constant(1));
var lambda = Expression.Lambda<Func<int, int>>(cuerpo, x);

Console.WriteLine(lambda);
Func<int, int> f = lambda.Compile();
Console.WriteLine(f(20));
