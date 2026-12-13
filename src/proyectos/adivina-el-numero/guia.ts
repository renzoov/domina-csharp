import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'El programa piensa un número del 1 al 100 y tú lo adivinas. Después de cada intento te dice si el número es <b>más alto</b> o <b>más bajo</b>, hasta que aciertes o se te acaben los intentos.',
  ejemplo: `Adivina (1 a 100): 50
Más bajo
Adivina (1 a 100): 25
Más alto
Adivina (1 a 100): 37
¡Correcto! Intentos: 3
¿Otra partida? (s/n) n
¡Gracias por jugar!`,
  archivos: [{ nombre: 'Program.cs' }, { nombre: 'NumeroSecreto.cs', soloLectura: true }],
  entrada: '50\n25\n37',
  pasos: [
    {
      titulo: 'Una pista',
      consigna: 'Lee un intento y compáralo con el número secreto. Si el secreto es mayor, escribe <code>Más alto</code>; si es menor, <code>Más bajo</code>; si es igual, <code>¡Correcto! Intentos: 1</code>.',
      pistas: [
        'Necesitas un <code>if</code> con dos <code>else if</code>, o un <code>if</code> / <code>else if</code> / <code>else</code>.',
        'Si <code>intento &lt; secreto</code>, el número que buscas está más arriba: «Más alto».',
      ],
    },
    {
      titulo: 'Hasta acertar',
      consigna: 'Repite la pregunta hasta que el jugador acierte, y cuenta los intentos: al acertar escribe <code>¡Correcto! Intentos: N</code> con el número real de intentos.',
      pistas: [
        'Un <code>while</code> que sigue mientras no haya acertado. La pregunta y la lectura van <i>dentro</i> del bucle.',
        'Declara <code>int intentos = 0;</code> antes del bucle y súmale uno cada vez que lees un número. Para salir al acertar, usa <code>break</code> o una variable <code>bool</code>.',
      ],
    },
    {
      titulo: 'Límite de intentos',
      consigna: 'El jugador tiene <b>7 intentos</b>. Si los gasta sin acertar, escribe <code>Te quedaste sin intentos. El número era N.</code> y no vuelve a preguntar.',
      pistas: [
        'La condición del <code>while</code> también tiene que mirar los intentos: <code>intentos &lt; 7</code>.',
        'Al salir del bucle hay dos casos: acertó o se acabaron los intentos. Una variable <code>bool acerto</code> te dice cuál fue.',
      ],
    },
    {
      titulo: 'Entradas inválidas',
      consigna: 'Si el jugador escribe algo que no es un número, o un número fuera del 1 al 100, escribe <code>Escribe un número del 1 al 100.</code> y vuelve a preguntar <b>sin gastar un intento</b>.',
      pistas: [
        '<code>int.Parse("hola")</code> lanza una excepción. <code>int.TryParse(texto, out int n)</code> en cambio devuelve <code>false</code>.',
        'Revisa la entrada antes de sumar el intento, y usa <code>continue</code> para volver al principio del bucle.',
      ],
    },
    {
      titulo: 'Otra partida',
      consigna: 'Al terminar una partida (ganada o perdida) pregunta <code>¿Otra partida? (s/n)</code>. Con <code>s</code> empieza otra con un número nuevo; con cualquier otra cosa escribe <code>¡Gracias por jugar!</code> y termina.',
      pistas: [
        'Envuelve toda la partida (elegir el número, el bucle de intentos y el mensaje final) en otro bucle.',
        'Cada partida necesita su propio <code>NumeroSecreto.Elegir()</code> y sus intentos en cero: van dentro del bucle de afuera.',
      ],
    },
  ],
} satisfies GuiaProyecto;
