import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una cola donde no sale el primero que llegó, sino el <b>más urgente</b>. La vas a escribir una sola vez, como <code>ColaDePrioridad&lt;T&gt;</code>, y servirá para números, textos o tus propias tareas: solo pide que <code>T</code> se sepa <b>comparar</b>. Por dentro es un <b>montículo</b>: un árbol guardado en una lista, donde cada padre es menor que sus hijos.',
  ejemplo: `Encolando: Responder correos (3), Servidor caído (1), Pagar luz (2), Café (5)
Saca: Servidor caído (1)
Saca: Pagar luz (2)
Saca: Responder correos (3)
Los 2 números más chicos de [42, 7, 19, 3, 25]: 3, 7`,
  archivos: [{ nombre: 'ColaDePrioridad.cs' }, { nombre: 'Tarea.cs' }, { nombre: 'Prioridades.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'La restricción',
      consigna: 'Para saber cuál es el menor, la cola tiene que poder llamar a <code>CompareTo</code>, y eso solo se puede si <code>T</code> lo garantiza. Agrega <code>where T : IComparable&lt;T&gt;</code> a la clase y completa <code>Encolar</code>, <code>Cantidad</code>, <code>EstaVacia</code> y <code>Mirar()</code>: el menor, sin sacarlo. Mirar una cola vacía lanza <code>InvalidOperationException</code>.',
      pistas: [
        'Sin la restricción, <code>a.CompareTo(b)</code> no compila: para el compilador, <code>T</code> podría ser cualquier tipo. Con ella, <code>a.CompareTo(b) &lt; 0</code> significa «a va antes que b».',
        'Por ahora alcanza con agregar al final de <code>_datos</code> y, en <code>Mirar</code>, recorrer la lista buscando el menor. En el paso 2 lo harás rápido.',
      ],
    },
    {
      titulo: 'Subir',
      consigna: 'Haz de <code>_datos</code> un montículo: el padre del índice <code>i</code> está en <code>(i - 1) / 2</code> y nunca es mayor que su hijo. En <code>Encolar</code>, agrega al final y llama a <code>Subir</code>: mientras el nuevo sea menor que su padre, intercámbialos. Así el menor queda siempre en <code>_datos[0]</code> y <code>Mirar</code> ya no recorre nada.',
      pistas: [
        '<code>while (i &gt; 0) { int padre = (i - 1) / 2; if (_datos[i].CompareTo(_datos[padre]) &gt;= 0) break; (_datos[i], _datos[padre]) = (_datos[padre], _datos[i]); i = padre; }</code>',
        'Cada intercambio sube un nivel del árbol: con un millón de elementos, son a lo sumo unos 20.',
      ],
    },
    {
      titulo: 'Bajar',
      consigna: 'Completa <code>Desencolar()</code>: devuelve el menor (<code>_datos[0]</code>), pone el último elemento en su lugar y llama a <code>Bajar</code>, que lo intercambia con el <b>menor de sus hijos</b> (<code>2i + 1</code> y <code>2i + 2</code>) hasta que esté en su sitio. Desencolar una cola vacía lanza <code>InvalidOperationException</code>.',
      pistas: [
        'Guarda el primero, copia el último en la posición 0 y quita el último con <code>_datos.RemoveAt(_datos.Count - 1)</code>. Si quedó algo, <code>Bajar(0)</code>.',
        'En <code>Bajar</code>: elige <code>menor = i</code>, compáralo con cada hijo que exista (<code>hijo &lt; _datos.Count</code>); si <code>menor</code> sigue siendo <code>i</code>, terminaste; si no, intercambia y sigue desde <code>menor</code>.',
      ],
    },
    {
      titulo: 'Tus propias tareas',
      consigna: 'La cola sirve para cualquier <code>T</code> comparable. Haz que <code>Tarea</code> implemente <code>CompareTo</code>: primero la de <b>menor número de prioridad</b> (1 es lo más urgente) y, si empatan, por nombre en orden alfabético. Un <code>null</code> va al final.',
      pistas: [
        '<code>int porPrioridad = Prioridad.CompareTo(otra.Prioridad);</code> y si da 0, <code>string.CompareOrdinal(Nombre, otra.Nombre)</code>.',
        '<code>if (otra is null) return -1;</code>: esta tarea va antes que «ninguna tarea».',
      ],
    },
    {
      titulo: 'Un método genérico',
      consigna: 'Completa <code>Prioridades.LosPrimeros(items, k)</code>: los <code>k</code> más chicos, en orden, usando tu cola. Sirve para cualquier tipo comparable, así que el <b>método</b> también necesita su <code>where</code>. Si hay menos de <code>k</code>, devuelve todos; un <code>k</code> negativo lanza <code>ArgumentOutOfRangeException</code>.',
      pistas: [
        'La firma queda <code>public static List&lt;T&gt; LosPrimeros&lt;T&gt;(IEnumerable&lt;T&gt; items, int k) where T : IComparable&lt;T&gt;</code>. Sin el <code>where</code>, <code>new ColaDePrioridad&lt;T&gt;()</code> no compila.',
        'Encola todos, y después desencola mientras <code>resultado.Count &lt; k &amp;&amp; !cola.EstaVacia</code>.',
      ],
    },
  ],
} satisfies GuiaProyecto;
