// Evalúa una lista de tokens leyéndola de izquierda a derecha, una función por nivel de precedencia:
//   Expresion = Termino { (+ | -) Termino }
//   Termino   = Factor  { (* | /) Factor }
//   Factor    = número | ( Expresion ) | - Factor
public class Evaluador(List<Token> tokens)
{
    private int _pos;

    // El token que toca mirar. Pasado el final es la unión vacía: no coincide con ningún caso.
    private Token Actual => _pos < tokens.Count ? tokens[_pos] : default;
    private void Avanzar() => _pos++;

    public double Evaluar()
    {
        double valor = Expresion();
        if (_pos < tokens.Count) throw new FormatException("Sobra algo al final");
        return valor;
    }

    // Paso 3
    private double Expresion()
    {
        throw new NotImplementedException();
    }

    // Paso 3 (y la división por cero en el paso 5)
    private double Termino()
    {
        throw new NotImplementedException();
    }

    // Paso 3: un número. Paso 4: paréntesis y signo menos.
    private double Factor()
    {
        throw new NotImplementedException();
    }
}
