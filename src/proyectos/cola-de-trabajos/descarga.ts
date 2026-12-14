import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'Varios <b>productores</b> dejan trabajos en una cola y varios <b>consumidores</b> los toman, todos al mismo tiempo y en hilos de verdad. Lo difícil no es que funcione una vez: es que <b>nada se pierda ni se haga dos veces</b> en ninguna de mil corridas, que la cola no crezca sin fin y que un trabajo que falla no tire abajo a los demás.',
  ejemplo: `$ dotnet run --project src/ColaDeTrabajos
4 productores encolaron 2000 trabajos
4 consumidores procesaron 1980 en 1.3 s
Fallaron 20: 100, 200, 300, …
En espera, como máximo: 50 (capacidad 50)`,
  aprender: ['condiciones de carrera', 'Interlocked', 'Channel<T>', 'productor y consumidor', 'contrapresión', 'errores en tareas concurrentes'],
  comandos: [
    { comando: 'dotnet run --project src/ColaDeTrabajos', para: 'Ver la cola funcionando con 2000 trabajos' },
    { comando: 'dotnet test --filter SinPerderTests', para: 'Correr solo las pruebas de una tarea' },
  ],
  tareas: [
    {
      titulo: 'Un contador sin carreras',
      archivo: 'src/ColaDeTrabajos/Contador.cs',
      pruebas: 'ContadorTests',
      consigna: '<code>_valor++</code> parece una sola operación, pero son tres: leer, sumar y escribir. Con 8 hilos, dos leen el mismo valor y una suma se pierde. Haz que <code>Incrementar</code> y <code>Sumar</code> sean <b>atómicas</b>.',
      pistas: [
        'Corre la prueba antes de arreglarla: el total no llega a 8 000 000, y cambia de una corrida a otra. Eso es una condición de carrera.',
        '<code>Interlocked.Increment(ref _valor)</code> y <code>Interlocked.Add(ref _valor, cantidad)</code> hacen las tres cosas como una sola, sin <code>lock</code>.',
      ],
    },
    {
      titulo: 'La cola con un Channel',
      archivo: 'src/ColaDeTrabajos/ColaDeTrabajos.cs',
      pruebas: 'CanalTests',
      consigna: '<code>Encolar</code> escribe en el canal, <code>Cerrar</code> avisa que no habrá más, y <code>Procesar</code> arranca los consumidores: cada uno lee trabajos hasta que la cola está <b>cerrada y vacía</b>. Mientras está vacía pero abierta, esperan sin gastar CPU.',
      pistas: [
        '<code>await _canal.Writer.WriteAsync(trabajo, ct)</code> para encolar y <code>_canal.Writer.TryComplete()</code> para cerrar. Escribir en un canal cerrado lanza <code>ChannelClosedException</code>, que es una <code>InvalidOperationException</code>.',
        'Un consumidor es un <code>await foreach (var t in _canal.Reader.ReadAllAsync(ct))</code>: el bucle termina solo cuando el canal se cierra y se vacía. Arranca varios con <code>Task.Run</code> y espéralos con <code>Task.WhenAll</code>.',
      ],
    },
    {
      titulo: 'Ni perdidos ni repetidos',
      archivo: 'src/ColaDeTrabajos/ColaDeTrabajos.cs',
      pruebas: 'SinPerderTests',
      consigna: 'Con 4 productores y 4 consumidores, 10 000 trabajos, cinco veces seguidas: cada trabajo se hace <b>exactamente una vez</b> y <code>Procesados</code> da 10 000. Y los consumidores trabajan a la vez, no por turnos.',
      pistas: [
        'Un <code>Channel</code> ya entrega cada elemento a un solo lector: lo que suele fallar acá es el conteo. Cuenta con tu <code>Contador</code> de la tarea 1, no con un <code>int</code> y <code>++</code>.',
        'Si los consumidores no trabajan a la vez, revisa que no estés esperando a cada uno antes de arrancar el siguiente: créalos todos y después <code>await Task.WhenAll(...)</code>.',
      ],
    },
    {
      titulo: 'Una cola con límite',
      archivo: 'src/ColaDeTrabajos/ColaDeTrabajos.cs',
      pruebas: 'CapacidadTests',
      consigna: 'Si los productores son más rápidos que los consumidores, una cola sin límite crece hasta acabarse la memoria. Usa la <code>capacidad</code>: cuando la cola está llena, <code>Encolar</code> <b>espera</b> a que haya lugar. Eso se llama contrapresión.',
      pistas: [
        '<code>Channel.CreateBounded&lt;Trabajo&gt;(new BoundedChannelOptions(capacidad) { FullMode = BoundedChannelFullMode.Wait })</code>.',
        'No hace falta cambiar <code>Encolar</code>: <code>WriteAsync</code> en un canal acotado y lleno ya espera. Lo otro de <code>FullMode</code> (descartar el más viejo o el nuevo) sirve para otras cosas, como métricas.',
      ],
    },
    {
      titulo: 'Fallos y cancelación',
      archivo: 'src/ColaDeTrabajos/ColaDeTrabajos.cs',
      pruebas: 'ErroresTests',
      consigna: 'Si un trabajo lanza una excepción, su <code>Id</code> va a <code>Fallidos</code> (ordenados) y el consumidor sigue con el próximo. Pero si cancelan el <code>CancellationToken</code>, todos se detienen y <code>Procesar</code> lanza <code>OperationCanceledException</code>.',
      pistas: [
        'Un <code>try/catch</code> alrededor de <code>await trabajar(t, ct)</code>, dentro del bucle. Junta los fallidos en un <code>ConcurrentBag&lt;int&gt;</code>: una <code>List</code> no aguanta varios hilos agregando a la vez.',
        'Que la cancelación no termine en <code>Fallidos</code>: <code>catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }</code> antes del <code>catch (Exception)</code>.',
      ],
    },
  ],
} satisfies GuiaDescarga;
