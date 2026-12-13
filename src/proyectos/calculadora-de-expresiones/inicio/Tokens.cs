// Las piezas de la calculadora. Con «union», un Token es un Numero, un Operador o un Parentesis, y nada más.
public record Numero(double Valor);
public record Operador(char Simbolo);
public record Parentesis(bool Abre);

public union Token(Numero, Operador, Parentesis);

// Lo que devuelve Calcular: el valor, o por qué no se pudo.
public record Ok(double Valor);
public record Error(string Mensaje);

public union Resultado(Ok, Error);
