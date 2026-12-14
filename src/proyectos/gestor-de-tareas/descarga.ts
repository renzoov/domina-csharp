import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'El proyecto final: una herramienta de consola que vas a querer usar, con <b>todo lo que aprendiste junto</b>. Los comandos son una <b>unión</b>, el tablero es <b>inmutable</b>, las consultas son <b>LINQ</b>, las tareas se guardan en <b>JSON</b> con async y sin riesgo de dejar el archivo a medias, y cada pieza tiene sus <b>pruebas</b>.',
  ejemplo: `$ tareas agregar "Pagar la luz" --prioridad alta --vence 2026-12-15 --etiqueta casa
Agregada la tarea 1: Pagar la luz
$ tareas listar --orden vence
[ ]   2  Informe · ¡venció hace 2 días!
[ ]   1  Pagar la luz · alta · vence en 2 días · #casa
[x]   3  Pan · baja
2 pendientes · 1 hechas · 1 vencidas`,
  aprender: ['patrones de lista', 'uniones', 'records e inmutabilidad', 'LINQ', 'System.Text.Json', 'async y archivos', 'diseñar para probar'],
  comandos: [
    { comando: 'dotnet run --project src/Tareas -- agregar "Probar" --prioridad alta', para: 'Usar la herramienta mientras la construyes' },
    { comando: 'dotnet run --project src/Tareas -- listar --orden prioridad', para: 'Ver el tablero' },
    { comando: 'dotnet publish src/Tareas -c Release -o ~/bin/tareas', para: 'Al final: instalarla como un comando más (agrega la carpeta al PATH)' },
  ],
  tareas: [
    {
      titulo: 'Leer los comandos',
      archivo: 'src/Tareas/Interprete.cs',
      pruebas: 'InterpreteTests',
      consigna: '<code>Leer</code> convierte los argumentos en uno de los casos de la unión <code>Comando</code>. Cada error de uso es un <code>ErrorDeUso</code> con un mensaje claro, nunca una excepción: escribir mal un comando es algo que pasa, no algo excepcional.',
      pistas: [
        'Los <b>patrones de lista</b> leen los argumentos de un vistazo: <code>args switch { ["agregar", var titulo, .. var resto] =&gt; …, ["hecha", var id] =&gt; …, [] =&gt; new ErrorDeUso(Uso), … }</code>. El orden de los brazos importa: el más específico primero.',
        'Las opciones, con un <code>for</code> que avanza de a dos (<code>resto[++i]</code> es el valor). Fechas con <code>DateOnly.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, …)</code>. Cada caso se convierte solo en un <code>Comando</code>: puedes devolver <code>new Completar(n)</code> directamente.',
      ],
    },
    {
      titulo: 'Un tablero inmutable',
      archivo: 'src/Tareas/Tablero.cs',
      pruebas: 'TableroTests',
      consigna: '<code>Aplicar</code> no cambia el tablero: devuelve un <code>Cambio</code> con un tablero <b>nuevo</b> y un mensaje, o un <code>Problema</code> si no se puede (la tarea no existe, o ya estaba hecha). Así deshacer, probar o guardar es trivial: el tablero de antes sigue ahí.',
      pistas: [
        'Un <code>switch</code> sobre la unión: <code>comando switch { Agregar a =&gt; …, Completar c =&gt; …, Borrar b =&gt; …, Listar or ErrorDeUso =&gt; … }</code>. Sin <code>_</code>: si mañana agregas un comando, el compilador te avisa dónde falta.',
        '<code>ImmutableList</code> devuelve una lista nueva en cada operación: <code>Tareas.Add(t)</code>, <code>Tareas.Remove(t)</code>, <code>Tareas.Replace(t, t with { Hecha = true })</code>. Y <code>this with { Tareas = … }</code> te da el tablero nuevo.',
      ],
    },
    {
      titulo: 'Consultas con LINQ',
      archivo: 'src/Tareas/Consultas.cs',
      pruebas: 'ConsultasTests',
      consigna: '<code>Filtrar</code> deja las pendientes o las de una etiqueta y ordena por id, por vencimiento (las que no tienen fecha, al final) o por prioridad. <code>Resumir</code> cuenta pendientes y hechas, junta las vencidas y cuenta las etiquetas de lo pendiente. <code>Cuando</code> dice una fecha en palabras.',
      pistas: [
        'Para mandar al final las que no tienen fecha: <code>OrderBy(t =&gt; t.Vence is null).ThenBy(t =&gt; t.Vence)</code>. <code>false</code> va antes que <code>true</code>.',
        '<code>SelectMany(t =&gt; t.Etiquetas).CountBy(e =&gt; e).ToDictionary()</code> cuenta las etiquetas en una línea. Para <code>Cuando</code>, la diferencia en días es <code>dia.DayNumber - hoy.DayNumber</code>, y un <code>switch</code> con <code>&gt; 1 and var n</code>.',
      ],
    },
    {
      titulo: 'Guardar en JSON',
      archivo: 'src/Tareas/Almacen.cs',
      pruebas: 'AlmacenTests',
      consigna: 'Guarda el tablero en JSON legible (camelCase, la prioridad en palabras) y lo carga; si el archivo no existe, el tablero está vacío. Escribe primero en un <b>temporal</b> y después reemplaza el archivo: si el programa se corta a la mitad, el archivo viejo sigue entero. Un archivo dañado es un <code>InvalidDataException</code> que dice cuál.',
      pistas: [
        '<code>new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } }</code>, una sola vez en un campo estático. <code>DateOnly</code> e <code>ImmutableList</code> ya se saben serializar.',
        '<code>await JsonSerializer.SerializeAsync(archivo, tablero.Tareas, Opciones)</code> en <code>ruta + ".tmp"</code>, cerrarlo, y <code>File.Move(temporal, ruta, overwrite: true)</code>. Al cargar, atrapa <code>JsonException</code> y lánzala envuelta.',
      ],
    },
    {
      titulo: 'La herramienta',
      archivo: 'src/Tareas/App.cs',
      pruebas: 'AppTests',
      consigna: '<code>EjecutarAsync</code> es todo el programa: lee el comando, carga, aplica, guarda solo si algo cambió y escribe lo que pasó. Devuelve el <b>código de salida</b>: 0 si salió bien, 1 si el comando está mal o no se pudo, 2 si el archivo está dañado (y en ese caso no lo pisa).',
      pistas: [
        'Primero los casos que no necesitan el archivo (<code>ErrorDeUso</code>), después cargar, después <code>Listar</code>, que solo lee, y al final <code>tablero.Aplicar(comando)</code> con un <code>switch</code> sobre <code>Cambio</code> y <code>Problema</code>.',
        'Para cada tarea de la lista usa <code>Formato.Linea(t, hoy)</code>, que ya está hecho. La última línea es <code>{r.Pendientes} pendientes · {r.Hechas} hechas · {r.Vencidas.Count} vencidas</code>.',
      ],
    },
  ],
} satisfies GuiaDescarga;
