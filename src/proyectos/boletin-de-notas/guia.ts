import type { GuiaProyecto } from '../tipos';

export default {
  intro: 'Las notas de un curso (de 0 a 20) en un diccionario: cada alumno con su lista de notas. Vas a sacar <b>promedios</b>, encontrar al <b>mejor alumno</b>, ver <b>quién aprobó</b> y armar el boletín.',
  ejemplo: `Lucía: 17.3 (aprobado)
Ana: 16.0 (aprobado)
Mateo: 15.0 (aprobado)
Beto: 10.3 (desaprobado)
Mejor alumno: Lucía`,
  archivos: [{ nombre: 'Boletin.cs' }, { nombre: 'Program.cs' }],
  pasos: [
    {
      titulo: 'El promedio',
      consigna: 'Completa <code>Boletin.Promedio(notas)</code>: el promedio de una lista de notas, como <code>double</code>. Una lista vacía tiene promedio <b>0</b>.',
      pistas: [
        'Suma las notas con un <code>foreach</code> y divide entre <code>notas.Count</code>. O usa <code>notas.Average()</code>.',
        'Cuidado: <code>suma / notas.Count</code> con dos <code>int</code> da un <code>int</code> (15 / 2 = 7). Convierte uno: <code>(double)suma / notas.Count</code>. Y <code>Average()</code> de una lista vacía lanza una excepción.',
      ],
    },
    {
      titulo: 'Promedio de cada uno',
      consigna: 'Completa <code>Boletin.Promedios(curso)</code>: un diccionario nuevo con el promedio de cada alumno, <b>redondeado a un decimal</b> (Lucía, con 17, 18 y 17, tiene 17.3).',
      pistas: [
        'Recorre el curso con <code>foreach (var (nombre, notas) in curso)</code> y guarda <code>Promedio(notas)</code> en el diccionario nuevo.',
        '<code>Math.Round(valor, 1)</code> redondea a un decimal.',
      ],
    },
    {
      titulo: 'El mejor alumno',
      consigna: 'Completa <code>Boletin.MejorAlumno(curso)</code>: el nombre del alumno con el mejor promedio. Si dos empatan, gana <b>el que aparece primero</b>. Si el curso está vacío, devuelve <code>null</code>.',
      pistas: [
        'Guarda «el mejor hasta ahora» (nombre y promedio) y recorre el curso comparando.',
        'Para respetar el empate compara con <code>&gt;</code> y no con <code>&gt;=</code>: así uno nuevo solo reemplaza al anterior si es estrictamente mejor.',
      ],
    },
    {
      titulo: 'Quién aprobó',
      consigna: 'Completa <code>Boletin.Aprobados(curso, notaMinima)</code>: los nombres de los que tienen promedio mayor o igual a la nota mínima (11 si no se indica), <b>en orden alfabético</b>.',
      pistas: [
        'Filtra con un <code>if</code> dentro del <code>foreach</code>, o con <code>Where</code>. Usa el promedio redondeado de <code>Promedios</code>.',
        'Para ordenar: <code>lista.Sort()</code> o <code>OrderBy(n =&gt; n)</code>.',
      ],
    },
    {
      titulo: 'El boletín impreso',
      consigna: 'Completa <code>Boletin.Reporte(curso)</code>: un texto con una línea por alumno, <b>del mejor promedio al peor</b>, con el formato <code>Lucía: 17.3 (aprobado)</code> o <code>Beto: 10.3 (desaprobado)</code>.',
      pistas: [
        'Ordena los promedios con <code>OrderByDescending(p =&gt; p.Value)</code> y arma cada línea con interpolación: <code>$"{nombre}: {promedio:0.0} ({estado})"</code>.',
        'Junta las líneas con <code>string.Join("\\n", lineas)</code>.',
      ],
    },
  ],
} satisfies GuiaProyecto;
