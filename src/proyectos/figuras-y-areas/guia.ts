import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una familia de figuras que comparten una <b>clase base abstracta</b>: círculos, rectángulos y triángulos que saben calcular su área y su perímetro. Después las juntas en una lista y las comparas sin preguntar de qué tipo es cada una: eso es el <b>polimorfismo</b>.',
  ejemplo: `Círculo: área 78.54, perímetro 31.42
Rectángulo: área 12.00, perímetro 14.00
Triángulo: área 6.00, perímetro 12.00
Área total: 96.54
De menor a mayor: Triángulo, Rectángulo, Círculo`,
  archivos: [{ nombre: 'Figura.cs' }, { nombre: 'Circulo.cs' }, { nombre: 'Rectangulo.cs' }, { nombre: 'Triangulo.cs' }, { nombre: 'Figuras.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'La clase base',
      consigna: '<code>Figura</code> es <b>abstracta</b>: dice que toda figura tiene <code>Nombre</code>, <code>Area()</code> y <code>Perimetro()</code>, pero no cómo se calculan. Completa <code>Describir()</code>, que sí es igual para todas: <code>Cuadrado: área 4.00, perímetro 8.00</code>, con dos decimales.',
      pistas: [
        '<code>Describir</code> puede llamar a <code>Area()</code> aunque sea abstracto: en tiempo de ejecución se usa el de la figura concreta.',
        'Dos decimales en la interpolación: <code>$"{Nombre}: área {Area():0.00}, perímetro {Perimetro():0.00}"</code>.',
      ],
    },
    {
      titulo: 'El círculo',
      consigna: 'Completa <code>Circulo</code>: guarda el radio, y calcula el área (<code>π·r²</code>) y el perímetro (<code>2·π·r</code>). Un radio de 0 o negativo lanza <code>ArgumentOutOfRangeException</code>.',
      pistas: [
        'Guarda el radio en un campo privado: <code>private readonly double _radio;</code>, y asígnalo en el constructor.',
        '<code>Math.PI</code> es π. Para validar: <code>ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(radio, 0);</code>',
      ],
    },
    {
      titulo: 'Rectángulo y triángulo',
      consigna: 'Completa <code>Rectangulo</code> (ancho y alto) y <code>Triangulo</code> (sus tres lados). El área del triángulo sale con la <b>fórmula de Herón</b>. Un lado de 0 o negativo, o tres lados que no forman un triángulo (1, 2 y 10), lanzan <code>ArgumentException</code>.',
      pistas: [
        'Herón: con <code>s = (a + b + c) / 2</code>, el área es <code>Math.Sqrt(s * (s - a) * (s - b) * (s - c))</code>.',
        'Tres lados forman un triángulo si cada uno es menor que la suma de los otros dos: <code>a &lt; b + c</code>, <code>b &lt; a + c</code> y <code>c &lt; a + b</code>.',
      ],
    },
    {
      titulo: 'Una lista de figuras',
      consigna: 'Completa <code>Figuras.AreaTotal(figuras)</code> (la suma de las áreas) y <code>Figuras.LaMasGrande(figuras)</code> (la de mayor área, o <code>null</code> si no hay ninguna). Reciben figuras de cualquier tipo mezcladas.',
      pistas: [
        'Recorre la lista como <code>Figura</code>: <code>foreach (Figura f in figuras)</code>. <code>f.Area()</code> llama al de cada tipo sin que tengas que preguntar cuál es.',
        'Con LINQ: <code>figuras.Sum(f =&gt; f.Area())</code> y <code>figuras.MaxBy(f =&gt; f.Area())</code>.',
      ],
    },
    {
      titulo: 'Comparar por área',
      consigna: 'Haz que <code>Figura</code> implemente <code>IComparable&lt;Figura&gt;</code> comparando por área. Así una <code>List&lt;Figura&gt;</code> se ordena sola con <code>Sort()</code>, de la más chica a la más grande.',
      pistas: [
        'Agrega la interfaz a la declaración: <code>public abstract class Figura : IComparable&lt;Figura&gt;</code>, y el método <code>public int CompareTo(Figura? otra)</code>.',
        '<code>double</code> ya sabe compararse: <code>Area().CompareTo(otra.Area())</code>. Si <code>otra</code> es <code>null</code>, esta va después: devuelve 1.',
      ],
    },
  ],
} satisfies GuiaProyecto;
