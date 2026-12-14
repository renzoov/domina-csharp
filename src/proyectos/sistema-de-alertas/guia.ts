import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Sensores de temperatura que <b>publican</b> cada medición con un <code>event</code>, y suscriptores que <b>reaccionan</b> solo a lo que les interesa. Las condiciones son <b>lambdas que recuerdan</b> sus datos (closures), cada suscriptor puede darse de baja, y uno que falla no deja sin aviso a los demás.',
  ejemplo: `cocina mide 24.0
cocina mide 31.5
  ⚠ ALERTA cocina: 31.5
servidores mide 45.0
  ⚠ ALERTA servidores: 45.0
  (el registro se dio de baja)
servidores mide 50.0
  ⚠ ALERTA servidores: 50.0`,
  archivos: [{ nombre: 'Sensor.cs' }, { nombre: 'Condiciones.cs' }, { nombre: 'Central.cs' }, { nombre: 'Lectura.cs', soloLectura: true }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'Publicar',
      consigna: '<code>Sensor</code> ya declara el evento <code>public event Action&lt;Lectura&gt;? Midio;</code>. Completa <code>Medir(valor)</code>: crea la <code>Lectura</code> con el nombre del sensor y avisa a todos los suscritos. Si nadie está suscrito, no pasa nada (no lanza).',
      pistas: [
        'Desde afuera se suscriben con <code>sensor.Midio += lectura =&gt; ...;</code>. Solo la clase que declara el evento puede dispararlo.',
        '<code>Midio?.Invoke(new Lectura(Nombre, valor));</code>: el <code>?.</code> evita el <code>NullReferenceException</code> cuando no hay suscriptores.',
      ],
    },
    {
      titulo: 'Condiciones que recuerdan',
      consigna: 'Completa en <code>Condiciones</code> tres funciones que <b>devuelven funciones</b>: <code>MayorQue(limite)</code>, <code>DelSensor(nombre)</code> y <code>Y(a, b)</code>, que se cumple cuando se cumplen las dos. Cada lambda que devuelves recuerda los datos con los que la creaste.',
      pistas: [
        '<code>public static Func&lt;Lectura, bool&gt; MayorQue(double limite) =&gt; l =&gt; l.Valor &gt; limite;</code>. La lambda <i>captura</i> <code>limite</code>: sigue existiendo después de que <code>MayorQue</code> terminó.',
        '<code>Y</code> recibe dos funciones y devuelve otra: <code>l =&gt; a(l) &amp;&amp; b(l)</code>.',
      ],
    },
    {
      titulo: 'La trampa del for',
      consigna: '<code>Condiciones.Niveles(limites)</code> ya está escrito: arma una condición por cada límite. Pero al usarlas lanza <code>IndexOutOfRangeException</code>. Descubre por qué y arréglalo, sin cambiar lo que devuelve.',
      pistas: [
        'Todas las lambdas capturan <b>la misma</b> variable <code>i</code> del <code>for</code>, no su valor en ese momento. Cuando las llamas, el bucle ya terminó e <code>i</code> vale <code>limites.Length</code>.',
        'Copia el valor dentro del bucle: <code>var limite = limites[i];</code> y usa <code>limite</code> en la lambda. Cada vuelta tiene su propia copia. (Con <code>foreach</code> no pasa: su variable es nueva en cada vuelta).',
      ],
    },
    {
      titulo: 'Suscribirse y darse de baja',
      consigna: 'Completa <code>Central.Suscribir(sensor, condicion, accion)</code>: suscribe al sensor un manejador que llama a <code>accion</code> solo cuando se cumple la <code>condicion</code>, y devuelve un <code>IDisposable</code>. Al llamar a su <code>Dispose()</code>, el manejador se da de baja.',
      pistas: [
        'Guarda el manejador en una variable para poder quitarlo después: <code>Action&lt;Lectura&gt; manejador = l =&gt; { if (condicion(l)) accion(l); };</code> y <code>sensor.Midio += manejador;</code>.',
        'Ya tienes la clase <code>Baja</code>, que recibe lo que hay que hacer al desechar: <code>return new Baja(() =&gt; sensor.Midio -= manejador);</code>.',
      ],
    },
    {
      titulo: 'Que uno no arruine a todos',
      consigna: 'Si un suscriptor lanza una excepción, <code>Invoke</code> se detiene ahí y los siguientes no se enteran. Cambia <code>Medir</code> para que avise a <b>cada</b> suscriptor por separado y, si alguno falla, guarde en <code>Errores</code> el texto <code>Falló un suscriptor: mensaje</code> y siga con el siguiente.',
      pistas: [
        'Un evento es un delegado <b>multicast</b>: <code>Midio.GetInvocationList()</code> te da cada suscriptor por separado.',
        '<code>foreach (Action&lt;Lectura&gt; s in Midio?.GetInvocationList() ?? []) { try { s(lectura); } catch (Exception e) { Errores.Add($"Falló un suscriptor: {e.Message}"); } }</code>',
      ],
    },
  ],
} satisfies GuiaProyecto;
