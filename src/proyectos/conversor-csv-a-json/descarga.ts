import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'Una herramienta de consola de verdad: lee un archivo CSV de productos <b>línea por línea</b>, valida cada fila sin dejarse engañar por el idioma de la computadora, escribe un <b>JSON</b> limpio y cierra bien los archivos. Las filas con errores no se pierden en silencio: la herramienta dice cuáles fallaron y por qué.',
  ejemplo: `$ dotnet run --project src/CsvAJson -- datos/productos.csv productos.json
3 productos convertidos, 2 filas con errores:
  Línea 4: el precio «abc» no es un número
  Línea 6: el stock «-3» no es válido`,
  aprender: ['TextReader y StreamReader', 'yield return', 'CultureInfo', 'System.Text.Json', 'using', 'códigos de salida'],
  comandos: [{ comando: 'dotnet run --project src/CsvAJson -- datos/productos.csv productos.json', para: 'Probar la herramienta con el CSV de ejemplo' }],
  tareas: [
    {
      titulo: 'Leer el CSV',
      archivo: 'src/CsvAJson/LectorCsv.cs',
      pruebas: 'LecturaTests',
      consigna: '<code>Campos</code> separa una línea por comas, respetando los campos entre comillas (que pueden tener comas adentro). <code>Filas</code> lee de un <code>TextReader</code> <b>de a una línea</b> y devuelve cada fila con su número, saltando la cabecera y las líneas vacías.',
      pistas: [
        'En <code>Campos</code>, recorre carácter por carácter con un <code>StringBuilder</code> y un <code>bool entreComillas</code>: una coma solo corta el campo si no estás entre comillas.',
        'Para que <code>Filas</code> no lea todo el archivo de golpe, usa <code>yield return</code> dentro de <code>while (lector.ReadLine() is { } linea)</code>: cada fila se lee recién cuando alguien la pide.',
      ],
    },
    {
      titulo: 'Validar cada fila',
      archivo: 'src/CsvAJson/Validador.cs',
      pruebas: 'ValidacionTests',
      consigna: '<code>Convertir</code> devuelve una <code>Fila</code> (una <code>union</code> de <code>Producto</code> y <code>Error</code>): el producto, o un error que dice la línea y qué está mal. El precio usa punto decimal, <b>también en una computadora configurada en español</b>.',
      pistas: [
        'Usa <code>TryParse</code> en vez de <code>Parse</code>: no lanza, y te deja armar el mensaje. Recorta cada campo con <code>Trim()</code> antes.',
        'Sin indicar la cultura, <code>decimal.Parse("25.50")</code> en una computadora en es-ES da 2550 (el punto es separador de miles). Pasa <code>CultureInfo.InvariantCulture</code>, y para el stock <code>NumberStyles.None</code> (sin signo ni decimales).',
      ],
    },
    {
      titulo: 'Escribir JSON',
      archivo: 'src/CsvAJson/Conversor.cs',
      pruebas: 'JsonTests',
      consigna: '<code>AJson</code> convierte los productos en JSON con <code>System.Text.Json</code>: nombres en camelCase, con sangría, la fecha como <code>"2026-01-15"</code> y las tildes tal cual: <code>"Café"</code>, no <code>"Caf\\u00E9"</code>.',
      pistas: [
        'Crea las opciones una sola vez, en un campo <code>static readonly</code>: <code>new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true }</code>.',
        'Por seguridad, el JSON escapa todo lo que no es ASCII. <code>Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)</code> deja pasar las letras de cualquier idioma y sigue escapando lo peligroso, como las comillas. <code>DateOnly</code> ya se escribe como <code>"2026-01-15"</code>.',
      ],
    },
    {
      titulo: 'Archivos que se cierran',
      archivo: 'src/CsvAJson/Conversor.cs',
      pruebas: 'ArchivosTests',
      consigna: '<code>Convertir(rutaCsv, rutaJson)</code> abre el CSV con un <code>StreamReader</code>, valida cada fila, escribe el JSON de los productos válidos con un <code>StreamWriter</code> y devuelve el <code>Informe</code>. Los dos archivos tienen que quedar <b>cerrados</b> al terminar.',
      pistas: [
        '<code>using var lector = new StreamReader(rutaCsv);</code> lo cierra al salir del bloque, aunque haya una excepción. Si el archivo no existe, el constructor ya lanza <code>FileNotFoundException</code>.',
        'Un <code>switch</code> sobre <code>Validador.Convertir(...).Value</code> con <code>case Producto p</code> y <code>case Error e</code> reparte cada fila en su lista.',
      ],
    },
    {
      titulo: 'La herramienta de consola',
      archivo: 'src/CsvAJson/Cli.cs',
      pruebas: 'ConsolaTests',
      consigna: '<code>Ejecutar(args, salida)</code> es todo el programa: revisa los argumentos, convierte y escribe el informe. Devuelve el <b>código de salida</b> (0, 1 o 2), que es lo que ven los scripts que usen tu herramienta. Escribe en <code>salida</code>, no en <code>Console</code>, para que las pruebas puedan leerlo.',
      pistas: [
        'Un patrón de lista revisa los argumentos de una vez: <code>if (args is not [var entrada, var destino]) { ... return 1; }</code>.',
        '<code>Program.cs</code> ya hace <code>return Cli.Ejecutar(args, Console.Out);</code>: el número que devuelves es el código de salida del proceso.',
      ],
    },
  ],
} satisfies GuiaDescarga;
