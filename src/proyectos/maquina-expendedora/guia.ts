import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Una máquina expendedora es una <b>máquina de estados</b>: lo que hace al recibir una moneda, un código o «cancelar» depende de en qué estado está. Vas a escribir su corazón con un <code>switch</code> sobre el par <b>(estado, acción)</b> y patrones de tipo, de propiedad, relacionales y de lista.',
  ejemplo: `> 100
  Saldo: 1.00
> 200
  Saldo: 3.00
> A2
  Entregando Galletas. Vuelto: 1.00
> x
  No hay nada que devolver`,
  archivos: [{ nombre: 'Maquina.cs' }, { nombre: 'Modelo.cs', soloLectura: true }, { nombre: 'Program.cs' }],
  entrada: '100\n200\nA2\nx',
  pasos: [
    {
      titulo: 'La ranura',
      consigna: 'Completa <code>EsMonedaValida(centimos)</code>: la máquina acepta monedas de 10, 20, 50, 100 y 200 céntimos, y nada más. Los montos van en <b>céntimos</b> (<code>int</code>) para no lidiar con decimales.',
      pistas: [
        'Con un patrón lógico queda en una línea: <code>centimos is 10 or 20 or 50 or 100 or 200</code>.',
        'Es lo mismo que cinco <code>==</code> unidos con <code>||</code>, pero sin repetir <code>centimos</code>.',
      ],
    },
    {
      titulo: 'Meter monedas',
      consigna: 'En <code>Procesar</code>, agrega los casos de <code>Moneda</code>: desde <code>Esperando</code> pasa a <code>ConSaldo</code> con esa moneda; desde <code>ConSaldo</code> suma al saldo. El mensaje es <code>Saldo: 1.50</code>. Una moneda inválida no cambia el estado y responde <code>Moneda rechazada: 0.05</code>.',
      pistas: [
        'Cada caso es un patrón de tupla: <code>(Esperando, Moneda m) when EsMonedaValida(m.Centimos) =&gt; new(new ConSaldo(m.Centimos), ...)</code>.',
        'Pon primero el caso de la moneda inválida, para cualquier estado: <code>(_, Moneda m) when !EsMonedaValida(m.Centimos) =&gt; new(estado, ...)</code>. Para los textos usa <code>Dinero.Texto(centimos)</code>, de Modelo.cs.',
      ],
    },
    {
      titulo: 'Elegir un producto',
      consigna: 'Agrega <code>(ConSaldo, Elegir)</code>. Si el código no está en <code>Catalogo</code>: <code>No existe el código C9</code>. Si no alcanza: <code>Faltan 1.50 para Chocolate</code> (el saldo se queda). Si alcanza: vuelve a <code>Esperando</code> con <code>Entregando Galletas. Vuelto: 0.50</code>.',
      pistas: [
        'Un patrón de propiedad saca los datos: <code>(ConSaldo { Saldo: var saldo }, Elegir { Codigo: var codigo })</code>. Igual sirve <code>(ConSaldo s, Elegir e)</code>.',
        'Separa los tres casos con <code>when</code>: <code>when !Catalogo.Productos.ContainsKey(codigo)</code>, <code>when saldo &lt; Catalogo.Productos[codigo].Precio</code>, y el último sin condición.',
      ],
    },
    {
      titulo: 'Lo que no se puede',
      consigna: 'Cancelar con saldo lo devuelve: <code>Devolviendo 1.50</code> y a <code>Esperando</code>. Sin saldo: <code>No hay nada que devolver</code>. Elegir sin saldo: <code>Primero ingresa monedas</code>. Con estos casos ya cubriste todas las combinaciones: cambia el <code>_ =&gt; throw</code> del final por una respuesta que no cambie el estado.',
      pistas: [
        '<code>(ConSaldo s, Cancelar) =&gt; new(new Esperando(), $"Devolviendo {Dinero.Texto(s.Saldo)}")</code>.',
        'Para los de <code>Esperando</code> el estado no cambia: <code>(Esperando, Elegir) =&gt; new(estado, "Primero ingresa monedas")</code>. El <code>_</code> del final se queda: <code>Estado</code> y <code>Accion</code> son abstractos y alguien podría crear otra derivada, así que el compilador no puede saber que las cubriste todas.',
      ],
    },
    {
      titulo: 'El vuelto en monedas',
      consigna: 'Completa <code>Vuelto(centimos)</code>: las monedas a devolver, de la más grande a la más chica, usando las menos posibles (80 → 50, 20, 10). Y <code>DescribirVuelto(monedas)</code> con <b>patrones de lista</b>: <code>Sin vuelto</code>, <code>Una moneda de 0.50</code> o <code>3 monedas, de 0.50 a 0.10</code>.',
      pistas: [
        'Recorre <code>[200, 100, 50, 20, 10]</code> y, mientras quede monto, agrega la moneda y réstala (un <code>while</code> dentro del <code>foreach</code>).',
        '<code>monedas switch { [] =&gt; ..., [var una] =&gt; ..., [var mayor, .., var menor] =&gt; ... }</code>. El <code>..</code> acepta cualquier cantidad de monedas en el medio.',
      ],
    },
  ],
} satisfies GuiaProyecto;
