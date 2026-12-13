public class Evaluador(List<Token> tokens)
{
    private int _pos;

    private Token Actual => _pos < tokens.Count ? tokens[_pos] : default;
    private void Avanzar() => _pos++;

    public double Evaluar()
    {
        double valor = Expresion();
        if (_pos < tokens.Count) throw new FormatException("Sobra algo al final");
        return valor;
    }

    private double Expresion()
    {
        var valor = Termino();
        while (Actual is Operador { Simbolo: '+' or '-' } op)
        {
            Avanzar();
            var otro = Termino();
            valor = op.Simbolo == '+' ? valor + otro : valor - otro;
        }
        return valor;
    }

    private double Termino()
    {
        var valor = Factor();
        while (Actual is Operador { Simbolo: '*' or '/' } op)
        {
            Avanzar();
            var otro = Factor();
            if (op.Simbolo == '/' && otro == 0) throw new DivideByZeroException("No se puede dividir por cero");
            valor = op.Simbolo == '*' ? valor * otro : valor / otro;
        }
        return valor;
    }

    private double Factor()
    {
        if (Actual is Numero n) { Avanzar(); return n.Valor; }
        if (Actual is Operador { Simbolo: '-' }) { Avanzar(); return -Factor(); }
        if (Actual is Parentesis { Abre: true })
        {
            Avanzar();
            var valor = Expresion();
            if (Actual is not Parentesis { Abre: false }) throw new FormatException("Falta cerrar un paréntesis");
            Avanzar();
            return valor;
        }
        throw new FormatException("Falta un número");
    }
}
