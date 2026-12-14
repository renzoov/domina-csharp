import type { GuiaDescarga } from '../tipos';

export default {
  intro: '<code>src/Fuga</code> es un servidor que atiende más de mil pedidos por segundo… y no para de crecer. En .NET nadie libera memoria a mano: el recolector libera todo lo que ya <b>no se puede alcanzar</b>. El problema es lo que sigue alcanzable sin que nadie lo use. Vas a mirarlo con <b>dotnet-counters</b>, encerrar a los <b>cinco culpables</b> con pruebas y arreglarlos.',
  ejemplo: `$ dotnet run -c Release --project src/Fuga
Fuga · pid 18244 · Ctrl+C para salir
   2 s ·    2.800 pedidos · heap   16 MB · gen2:  83
   4 s ·    4.800 pedidos · heap   28 MB · gen2: 115
   6 s ·    6.400 pedidos · heap   32 MB · gen2: 133     ← con las fugas

   2 s ·    3.100 pedidos · heap    2 MB · gen2:   0
   4 s ·    6.300 pedidos · heap    2 MB · gen2:   0
   6 s ·    9.500 pedidos · heap    1 MB · gen2:   0     ← arreglado`,
  requisitos: ['dotnet-counters (dotnet tool install -g dotnet-counters)'],
  aprender: ['qué es alcanzable', 'eventos que retienen', 'Timer e IDisposable', 'ConditionalWeakTable', 'cachés con límite', 'Large Object Heap', 'dotnet-counters'],
  comandos: [
    { comando: 'dotnet tool install -g dotnet-counters', para: 'Instalar la herramienta de contadores (una sola vez)' },
    { comando: 'dotnet run -c Release --project src/Fuga', para: 'Correr el servidor que pierde memoria' },
    { comando: 'dotnet-counters monitor -n Fuga', para: 'En otra terminal: GC Heap Size, Gen 2 GC Count y LOH Size en vivo' },
  ],
  tareas: [
    {
      titulo: 'El evento que no suelta',
      archivo: 'src/Fuga/Vista.cs',
      pruebas: 'EventosTests',
      consigna: 'Cada pedido crea una <code>Vista</code> que se suscribe al <code>Notificador</code>, que vive para siempre. Un evento guarda un delegado, y el delegado <b>apunta a la vista</b>: aunque nadie más la use, sigue alcanzable. Haz que <code>Dispose</code> la desuscriba.',
      pistas: [
        'Mira la prueba <i>Después de Dispose, el recolector puede liberar la vista</i>: crea la vista, la suelta, pasa el recolector y pregunta con una <code>WeakReference</code> si sigue viva.',
        '<code>_notificador.Cambio -= AlCambiar;</code>. Para quitar un manejador hace falta el mismo método: con una lambda escrita en el <code>+=</code> no podrías.',
      ],
    },
    {
      titulo: 'El Timer que nadie detiene',
      archivo: 'src/Fuga/Sesion.cs',
      pruebas: 'TimerTests',
      consigna: 'Cada sesión crea un <code>Timer</code> que revisa algo cada cinco minutos. El runtime guarda los timers activos en una cola, la cola apunta al timer, el timer a su lambda y la lambda <b>a la sesión</b>. Detén el timer en <code>Dispose</code>.',
      pistas: [
        'La lambda <code>_ =&gt; Revisiones++</code> usa <code>this</code>: por eso la sesión queda atrapada en la cadena.',
        '<code>_reloj.Dispose();</code> saca el timer de la cola. Con <code>dotnet-counters</code> mira <i>Number of Active Timers</i>: antes del arreglo no para de subir.',
      ],
    },
    {
      titulo: 'Etiquetas que no retienen',
      archivo: 'src/Fuga/Etiquetas.cs',
      pruebas: 'EtiquetasTests',
      consigna: '<code>Etiquetas</code> le pega un texto a cualquier objeto, sin tocar su clase. Pero un <code>Dictionary</code> estático guarda sus claves <b>para siempre</b>: cada pedido etiquetado queda vivo. Usa una tabla que no mantenga vivas a sus claves.',
      pistas: [
        '<code>ConditionalWeakTable&lt;object, string&gt;</code> (en <code>System.Runtime.CompilerServices</code>): cuando la clave se libera, su valor también. Compara por referencia y aguanta varios hilos sin <code>lock</code>.',
        '<code>_etiquetas.AddOrUpdate(objeto, etiqueta)</code> para poner y <code>TryGetValue</code> para leer.',
      ],
    },
    {
      titulo: 'Una caché con límite',
      archivo: 'src/Fuga/Cache.cs',
      pruebas: 'CacheTests',
      consigna: 'Una caché sin límite es una fuga con buena intención. Que nunca guarde más que su <code>capacidad</code>: cuando está llena, se va la entrada que hace <b>más tiempo que nadie pide</b> (LRU). Pedir una entrada la vuelve la más reciente.',
      pistas: [
        'Un <code>Dictionary</code> para encontrar rápido y una <code>LinkedList</code> para el orden: la más reciente adelante, la más vieja al final.',
        'Guarda en el diccionario el <code>LinkedListNode</code>: así <code>_orden.Remove(nodo)</code> y <code>_orden.AddFirst(nodo)</code> son O(1), sin recorrer la lista.',
      ],
    },
    {
      titulo: 'La basura grande',
      archivo: 'src/Fuga/Respuesta.cs',
      pruebas: 'RespuestaTests',
      consigna: 'Cada respuesta crea un arreglo de 120 000 bytes. Todo lo que pasa de 85 000 va al <b>Large Object Heap</b>, que solo se limpia en las recolecciones de generación 2, las más caras. Pide el arreglo prestado a un pool. La última prueba corre el servidor entero: con los cinco arreglos, no retiene memoria.',
      pistas: [
        '<code>ArrayPool&lt;byte&gt;.Shared.Rent(tamano)</code> y <code>Return</code> en un <code>finally</code>.',
        'El pool puede prestarte un arreglo <b>más grande</b> que el pedido: trabaja con <code>arreglo.AsSpan(0, tamano)</code>, o vas a escribir bytes de más.',
      ],
    },
  ],
} satisfies GuiaDescarga;
