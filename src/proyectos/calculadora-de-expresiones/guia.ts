import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una calculadora que entiende <code>2 + 3 * (4 - 1)</code>. Primero parte el texto en <b>tokens</b> (una <code>union</code>: número, operador o paréntesis), después lo evalúa con funciones <b>recursivas</b> que respetan la precedencia, y al final devuelve un <code>Resultado</code>: el valor o un error que se puede explicar.',
  ejemplo: `> 2 + 3 * (4 - 1)
  = 11
> -(8 / 4) + 0.5
  = -1.5
> 1 / (2 - 2)
  Error: No se puede dividir por cero
> 3 * (2 + 1
  Error: Falta cerrar un paréntesis`,
  archivos: [{ nombre: 'Lexico.cs' }, { nombre: 'Evaluador.cs' }, { nombre: 'Calculadora.cs' }, { nombre: 'Tokens.cs', soloLectura: true }, { nombre: 'Program.cs' }],
  entrada: '2 + 3 * (4 - 1)\n-(8 / 4) + 0.5\n1 / (2 - 2)\n3 * (2 + 1',
  pasos: [
    {
      titulo: 'Partir en tokens',
      consigna: 'Completa <code>Lexico.Partir(texto)</code>: recorre el texto y arma la lista de <code>Token</code>. Los dígitos seguidos (con un punto decimal opcional) son un <code>Numero</code>; <code>+ - * /</code> son un <code>Operador</code>; <code>(</code> y <code>)</code> un <code>Parentesis</code>. Los espacios se saltan. Cualquier otro carácter lanza <code>FormatException</code> con el mensaje <code>Carácter inesperado: x</code>.',
      pistas: [
        'Recorre con un <code>while (i &lt; texto.Length)</code> y un índice. Para un número, avanza mientras <code>char.IsDigit(texto[j]) || texto[j] == \'.\'</code> y conviértelo con <code>double.Parse(texto[i..j], CultureInfo.InvariantCulture)</code>.',
        'Gracias a la <code>union</code>, puedes agregar cualquiera de los casos directamente: <code>tokens.Add(new Operador(c));</code>. Para los paréntesis: <code>new Parentesis(Abre: c == \'(\')</code>.',
      ],
    },
    {
      titulo: 'Mostrar sin _',
      consigna: 'Completa <code>Lexico.Mostrar(token)</code> con un <code>switch</code> sobre la unión, <b>sin <code>_</code></b>: un número se muestra como <code>3.5</code>, un operador como su símbolo, un paréntesis como <code>(</code> o <code>)</code>. Después <code>Mostrar(tokens)</code> los junta con un espacio: <code>2 + 3 * ( 4 - 1 )</code>.',
      pistas: [
        '<code>token switch { Numero n =&gt; ..., Operador o =&gt; ..., Parentesis p =&gt; ..., null =&gt; "" }</code>. El brazo <code>null</code> cubre la unión vacía sin esconder casos futuros.',
        'Para el número usa <code>n.Valor.ToString(CultureInfo.InvariantCulture)</code>, que escribe <code>3.5</code> con punto y <code>2</code> sin decimales.',
      ],
    },
    {
      titulo: 'La precedencia',
      consigna: 'En <code>Evaluador</code>, completa <code>Expresion</code>, <code>Termino</code> y <code>Factor</code> (por ahora, solo números) para que <code>2 + 3 * 4</code> dé 14 y <code>10 - 4 - 3</code> dé 3. Una expresión son términos unidos por <code>+</code> o <code>-</code>; un término, factores unidos por <code>*</code> o <code>/</code>.',
      pistas: [
        '<code>Expresion</code>: <code>var valor = Termino();</code> y después <code>while (Actual is Operador { Simbolo: \'+\' or \'-\' } op) { Avanzar(); ... }</code>, sumando o restando el siguiente <code>Termino()</code>. <code>Termino</code> es igual, con <code>*</code>, <code>/</code> y <code>Factor()</code>.',
        '<code>Factor</code>: si <code>Actual is Numero n</code>, avanza y devuelve <code>n.Valor</code>; si no, lanza <code>FormatException("Falta un número")</code>. Como <code>Expresion</code> llama a <code>Termino</code> y este a <code>Factor</code>, el <code>*</code> «se resuelve antes».',
      ],
    },
    {
      titulo: 'Paréntesis y signo menos',
      consigna: 'Amplía <code>Factor</code>: un <code>(</code> abre una expresión completa que debe cerrarse con <code>)</code> (si no, <code>FormatException("Falta cerrar un paréntesis")</code>), y un <code>-</code> delante de un factor lo vuelve negativo: <code>2 * -(1 + 1)</code> da -4.',
      pistas: [
        'Aquí está la recursión: dentro de <code>Factor</code>, para un <code>(</code>, avanza, llama a <code>Expresion()</code> y después exige el <code>)</code>.',
        'El signo menos: <code>if (Actual is Operador { Simbolo: \'-\' }) { Avanzar(); return -Factor(); }</code>.',
      ],
    },
    {
      titulo: 'Errores con Resultado',
      consigna: 'Completa <code>Calculadora.Calcular(texto)</code>: devuelve un <code>Resultado</code>, que es <code>Ok</code> con el valor o <code>Error</code> con el mensaje, en vez de lanzar. Agrega <code>La expresión está vacía</code> y <code>No se puede dividir por cero</code>. Y <code>Mostrar(resultado)</code>, sin <code>_</code>: <code>= 11</code> o <code>Error: Falta un número</code>.',
      pistas: [
        'Envuelve <code>Evaluar(texto)</code> en un <code>try</code> y atrapa <code>FormatException</code> y <code>DivideByZeroException</code>: <code>catch (FormatException e) { return new Error(e.Message); }</code>. La unión convierte sola el <code>Ok</code> o el <code>Error</code>.',
        'La división por cero de dos <code>double</code> no lanza (da infinito): en <code>Termino</code>, antes de dividir, revisa si el divisor es 0 y lanza <code>DivideByZeroException("No se puede dividir por cero")</code>.',
      ],
    },
  ],
} satisfies GuiaProyecto;
