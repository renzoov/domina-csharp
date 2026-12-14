import type { GuiaDescarga } from '../tipos';

export default {
  intro: 'Un servidor escribe una línea por pedido y hay que contarlas: errores, pedidos y tiempo promedio por ruta. La versión con <code>Split</code> ya funciona, pero crea siete strings y un arreglo <b>por línea</b>: con un millón de líneas, más de 400 MB de basura. Vas a escribir la misma cuenta con <b>Span</b> y <b>ArrayPool</b>, sin crear nada por línea, y a <b>demostrarlo midiendo</b>.',
  ejemplo: `$ dotnet run -c Release --project src/LectorDeLogs -- generar app.log 1000000
$ dotnet run -c Release --project src/LectorDeLogs -- app.log
1.000.000 líneas · 20.177 errores
Tu versión:  0,31 s · pidió 8 KB
La ingenua:  0,45 s · pidió 443.056 KB
/carrito       167.414 pedidos · 59,9 ms de promedio
/              167.252 pedidos · 60,0 ms de promedio
…`,
  aprender: ['Span y ReadOnlySpan', 'Slice sin copiar', 'ArrayPool', 'búsquedas por span en un Dictionary', 'medir asignaciones', 'BenchmarkDotNet'],
  comandos: [
    { comando: 'dotnet run -c Release --project src/LectorDeLogs -- generar app.log 1000000', para: 'Crear un log de un millón de líneas' },
    { comando: 'dotnet run -c Release --project src/LectorDeLogs -- app.log', para: 'Analizarlo con tu versión y con la ingenua, y comparar la memoria' },
    { comando: 'dotnet run -c Release --project benchmarks/LectorDeLogs.Benchmarks', para: 'Al final: la comparación con BenchmarkDotNet (unos minutos)' },
  ],
  tareas: [
    {
      titulo: 'Cortar sin copiar',
      archivo: 'src/LectorDeLogs/Analizador.cs',
      pruebas: 'CamposTests',
      consigna: '<code>Campo</code> devuelve el campo pedido como un <b>corte</b> de la misma línea: nada de <code>Split</code>, <code>Substring</code> ni <code>ToString</code>. <code>LeerNivel</code> lo usa para reconocer <code>INFO</code>, <code>WARN</code> y <code>ERROR</code>. La prueba mide la memoria: tiene que ser cero.',
      pistas: [
        'Salta <code>indice</code> espacios: <code>int e = linea.IndexOf(\' \'); linea = linea[(e + 1)..];</code>. Un rango sobre un span es un <code>Slice</code>: otra vista de los mismos caracteres, sin copiarlos.',
        'Un <code>ReadOnlySpan&lt;char&gt;</code> se puede comparar en un <code>switch</code> con strings constantes: <code>Campo(linea, 1) switch { "INFO" =&gt; Nivel.Info, … }</code>, sin crear ningún string.',
      ],
    },
    {
      titulo: 'Números desde un span',
      archivo: 'src/LectorDeLogs/Analizador.cs',
      pruebas: 'NumerosTests',
      consigna: '<code>LeerEstado</code> y <code>LeerDuracion</code> convierten los campos 4 y 5 en números. A <code>35ms</code> hay que quitarle el <code>ms</code>, y si no lo tiene es un <code>FormatException</code>. Tampoco piden memoria.',
      pistas: [
        '<code>int.Parse</code> acepta un <code>ReadOnlySpan&lt;char&gt;</code>. Pásale <code>CultureInfo.InvariantCulture</code>, como siempre que leas datos de una máquina.',
        '<code>campo.EndsWith("ms")</code> y después <code>campo[..^2]</code>: todo menos los dos últimos.',
      ],
    },
    {
      titulo: 'Un diccionario que busca con spans',
      archivo: 'src/LectorDeLogs/Estadisticas.cs',
      pruebas: 'EstadisticasTests',
      consigna: '<code>Agregar</code> suma cada línea a la cuenta de su ruta. El diccionario tiene claves <code>string</code>, pero la ruta es un span: buscar con <code>ruta.ToString()</code> crearía un string por línea. Búscala <b>con el span</b>: el string se crea solo la primera vez que aparece una ruta.',
      pistas: [
        '<code>var porSpan = _rutas.GetAlternateLookup&lt;ReadOnlySpan&lt;char&gt;&gt;();</code> te da una vista del mismo diccionario que acepta spans como clave. Funciona porque se creó con <code>StringComparer.Ordinal</code>.',
        '<code>porSpan.TryGetValue(ruta, out var r); porSpan[ruta] = new Ruta(r.Pedidos + 1, r.TotalMs + ms);</code>. Si la ruta no estaba, <code>r</code> queda en cero y el indexador crea la clave.',
      ],
    },
    {
      titulo: 'Leer con un arreglo prestado',
      archivo: 'src/LectorDeLogs/LectorDeLineas.cs',
      pruebas: 'LectorTests',
      consigna: '<code>ReadLine</code> crea un string por línea. <code>Leer</code> llena un arreglo pedido a un <code>ArrayPool</code> y entrega cada línea como un span de ese arreglo. Una línea puede quedar <b>cortada</b> entre dos lecturas o ser <b>más larga</b> que el arreglo; y al final, todo lo pedido se devuelve al pool.',
      pistas: [
        'Después de entregar las líneas completas, lo que queda sin <code>\\n</code> es el comienzo de la próxima: cópialo al principio del arreglo (<code>pendiente.CopyTo(arreglo)</code>) y la siguiente lectura sigue desde ahí.',
        'Si el arreglo se llenó sin ningún <code>\\n</code>, pide uno del doble, copia lo que había y devuelve el viejo. Todo dentro de un <code>try/finally</code> que devuelve el último.',
      ],
    },
    {
      titulo: 'Todo junto, y medido',
      archivo: 'src/LectorDeLogs/LectorDeLineas.cs',
      pruebas: 'AnalizarTests',
      consigna: '<code>Analizar</code> lee con <code>Leer</code> y suma con <code>Agregar</code>. Con 100 000 líneas tiene que dar lo mismo que la versión ingenua y pedir <b>menos de 16 KB</b>. Después corre el programa con un millón de líneas, y los benchmarks: vas a ver la diferencia en tiempo y en memoria.',
      pistas: [
        '<code>var e = new Estadisticas(); Leer(lector, e.Agregar); return e;</code>. Un método que recibe un span puede ser un <code>Action&lt;ReadOnlySpan&lt;char&gt;&gt;</code> desde .NET 9.',
        'En la tabla de BenchmarkDotNet mira la columna <b>Allocated</b> y <b>Gen0</b>: cuántas veces tuvo que pasar el recolector (por cada mil operaciones). Con 10 000 líneas, la versión con <code>Split</code> pide unos 4,5 MB y la tuya menos de 1 KB. Corre siempre con <code>-c Release</code>: en Debug los números no dicen nada.',
      ],
    },
  ],
} satisfies GuiaDescarga;
