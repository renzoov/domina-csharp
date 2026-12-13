// Base común de los bocetos de domina-csharp: arma la portada y la lección
// «De Program.cs a la CPU», con el viaje del código animado con GSAP.
// Cada boceto define window.BOCETO = { layout, trazo, nodo, paquete, radioNodo, lema,
// etiqueta, titular, bajada, logo, portada(ctx), despues(ctx) } antes de cargar este archivo.

(() => {
  const B = Object.assign(
    { layout: 'serpiente', trazo: 'recta', nodo: 'circulo', paquete: 'punto', radioNodo: 8, lema: 'C# por dentro' },
    window.BOCETO || {}
  );
  const NS = 'http://www.w3.org/2000/svg';
  const reducido = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const gsap = window.gsap;

  // ---------- Tema claro / oscuro ----------

  const raiz = document.documentElement;
  const temaUrl = new URLSearchParams(location.search).get('tema');
  const temaInicial = temaUrl || (matchMedia('(prefers-color-scheme: light)').matches ? 'claro' : 'oscuro');
  raiz.dataset.tema = temaInicial;

  // ---------- Resaltado de código ----------

  const esc = (s) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
  const PALABRAS_CS = new Set('int string bool var static void return new class record struct union public private internal if else for foreach while in out ref using namespace true false null await async'.split(' '));

  function resaltar(codigo, lenguaje) {
    if (lenguaje === 'cs') {
      return codigo.replace(/(\/\/[^\n]*)|("(?:[^"\\]|\\.)*")|(\b\d+\b)|([A-Za-z_]\w*)|([^\w\s])/g, (m, com, str, num, id, op) => {
        if (com) return `<span class="c">${esc(com)}</span>`;
        if (str) return `<span class="s">${esc(str)}</span>`;
        if (num) return `<span class="n">${num}</span>`;
        if (id) return PALABRAS_CS.has(id) ? `<span class="k">${id}</span>` : /^[A-Z]/.test(id) ? `<span class="t">${id}</span>` : id;
        return `<span class="op">${esc(op)}</span>`;
      });
    }
    if (lenguaje === 'il' || lenguaje === 'asm') {
      return codigo.split('\n').map((linea) => {
        const [codigoLinea, comentario] = linea.split(/(?=\/\/|;)/);
        let h = esc(codigoLinea || '')
          .replace(/^(\s*)([a-z][\w.]*)/, '$1<span class="k">$2</span>')
          .replace(/\b(int32|rcx|rdx|eax|static)\b/g, '<span class="t">$1</span>')
          .replace(/(\.method|\.maxstack)/g, '<span class="m">$1</span>')
          .replace(/('[^']*')/g, '<span class="s">$1</span>');
        if (comentario) h += `<span class="c">${esc(comentario)}</span>`;
        return h;
      }).join('\n');
    }
    if (lenguaje === 'arbol') {
      return esc(codigo).replace(/([├└│─]+)/g, '<span class="op">$1</span>').replace(/\b([A-Z]\w+)\b/g, '<span class="t">$1</span>');
    }
    if (lenguaje === 'consola') {
      return esc(codigo).replace(/^(\$ .*)$/gm, '<span class="k">$1</span>').replace(/(→)/g, '<span class="op">$1</span>');
    }
    return esc(codigo);
  }

  // ---------- Datos de la lección ----------

  const NODOS = {
    fuente: { nombre: 'Program.cs', sub: 'texto C#', icono: 'C#' },
    roslyn: { nombre: 'Roslyn', sub: 'el compilador', icono: 'csc' },
    dll: { nombre: 'App.dll', sub: 'IL + metadatos', icono: 'IL' },
    host: { nombre: 'dotnet', sub: 'el host', icono: '>_' },
    clr: { nombre: 'CLR', sub: 'el runtime', icono: 'CLR' },
    jit: { nombre: 'JIT', sub: 'IL → x64', icono: 'JIT' },
    cpu: { nombre: 'CPU', sub: 'ejecuta', icono: 'CPU' },
  };
  const ORDEN = Object.keys(NODOS);

  const FUENTE = `int Sumar(int a, int b) => a + b;

Console.WriteLine(Sumar(2, 3));`;

  const PASOS = [
    { en: 'fuente', titulo: 'Program.cs', lenguaje: 'cs', artefacto: FUENTE,
      texto: 'Escribiste dos líneas de C#. Para la computadora todavía son solo letras: un archivo de texto como cualquier otro.' },
    { de: 'fuente', a: 'roslyn', carga: 'texto', titulo: 'Árbol de sintaxis', lenguaje: 'arbol',
      artefacto: `CompilationUnit
├─ LocalFunctionStatement  Sumar
│  ├─ ParameterList  (int a, int b)
│  └─ ArrowExpressionClause  a + b
└─ GlobalStatement
   └─ InvocationExpression  Console.WriteLine`,
      texto: '`dotnet build` le pasa el texto a Roslyn. Roslyn lo parte en tokens, arma un árbol de sintaxis y comprueba los tipos. Si algo no cuadra, aquí nace el error CS####.' },
    { de: 'roslyn', a: 'dll', carga: 'IL', titulo: 'IL dentro de App.dll', lenguaje: 'il',
      artefacto: `.method static int32 Sumar(int32 a, int32 b)
{
  ldarg.0    // apila a
  ldarg.1    // apila b
  add        // saca los dos y apila la suma
  ret        // devuelve lo que quedó arriba
}`,
      texto: 'Roslyn no genera código para tu procesador: genera IL, el lenguaje de una máquina de pila imaginaria, y lo guarda en App.dll junto con los metadatos.' },
    { de: 'dll', a: 'host', carga: 'App.dll', titulo: 'El arranque', lenguaje: 'consola',
      artefacto: `$ dotnet run
dotnet → hostfxr
       → hostpolicy → coreclr
runtimeconfig.json:
  Microsoft.NETCore.App 11.0`,
      texto: 'Ejecutas el programa. El host lee App.runtimeconfig.json, busca el runtime de .NET 11 instalado y lo arranca.' },
    { de: 'host', a: 'clr', carga: 'carga', titulo: 'Lo que prepara el CLR', lenguaje: 'consola',
      artefacto: `App.dll   cargado
Program   → MethodTable
Sumar     → stub
            (aún sin x64)`,
      texto: 'El CLR carga el ensamblado y arma en memoria la descripción de cada tipo. Cada método apunta a un stub: todavía no existe su código máquina.' },
    { de: 'clr', a: 'jit', carga: 'IL de Sumar', titulo: 'Código máquina x64', lenguaje: 'asm',
      artefacto: `; Sumar(int, int)
lea   eax, [rcx+rdx]   ; eax = a + b
ret`,
      texto: 'La primera vez que alguien llama a Sumar, el stub despierta al JIT. El JIT traduce el IL a instrucciones x64 y el CLR cambia el stub por ese código: las llamadas siguientes van directo.' },
    { de: 'jit', a: 'cpu', carga: 'x64', titulo: 'Consola', lenguaje: 'consola',
      artefacto: `$ dotnet run
5`,
      texto: 'La CPU ejecuta las instrucciones: suma 2 y 3 en un registro, y Console.WriteLine escribe 5. Todo el viaje tomó unos milisegundos.' },
  ];

  const LAYOUTS = {
    serpiente: { fuente: [95, 105], roslyn: [300, 105], dll: [505, 105], host: [705, 105], clr: [705, 255], jit: [455, 255], cpu: [200, 255] },
    recta: Object.fromEntries(ORDEN.map((k, i) => [k, [62 + i * 112.6, 170]])),
    arco: Object.fromEntries(ORDEN.map((k, i) => { const a = Math.PI * (1 - i / 6); return [k, [400 + 330 * Math.cos(a), 275 - 195 * Math.sin(a)]]; })),
    escalera: Object.fromEntries(ORDEN.map((k, i) => [k, [70 + i * 110, 55 + i * 37]])),
    zigzag: Object.fromEntries(ORDEN.map((k, i) => [k, [70 + i * 110, i % 2 ? 235 : 95]])),
    onda: Object.fromEntries(ORDEN.map((k, i) => [k, [70 + i * 110, 175 - 85 * Math.sin((i * Math.PI) / 3)]])),
    dial: Object.fromEntries(ORDEN.map((k, i) => { const a = ((210 - i * 40) * Math.PI) / 180; return [k, [400 + 310 * Math.cos(a), 210 - 128 * Math.sin(a)]]; })),
  };
  const pos = LAYOUTS[B.layout] || LAYOUTS.serpiente;

  // ---------- Marcado ----------

  const LOGO = B.logo || `<svg viewBox="0 0 40 40" aria-hidden="true">
    <rect x="1.5" y="1.5" width="37" height="37" rx="9" fill="none" stroke="var(--acento)" stroke-width="2"/>
    <path d="M15 12 L9 20 L15 28 M25 12 L31 20 L25 28" fill="none" stroke="var(--texto)" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/>
    <circle cx="20" cy="20" r="3" fill="var(--acento)"/></svg>`;

  const ICONO_SOL = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4"/></svg>';
  const ICONO_LUNA = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 12.8A9 9 0 1 1 11.2 3a7 7 0 0 0 9.8 9.8z"/></svg>';

  const LINEAS = {
    1: { nombre: 'El lenguaje', hechas: '12 de 150 lecciones hechas', secciones: [
      ['0', 'Antes de empezar', '5/5'], ['1', 'Fundamentos', '7/8'], ['2', 'Control de flujo', '0/6'], ['3', 'Métodos', '0/6'],
      ['4', 'Colecciones', '0/6'], ['5', 'Errores y excepciones', '0/5'], ['6', 'Clases y objetos', '0/7'], ['7', 'Herencia e interfaces', '0/7'],
      ['8', 'Valor y referencia', '0/8'], ['9', 'Pattern matching', '0/5'], ['10', 'Uniones', '0/6', 'C# 15'], ['11', 'Genéricos', '0/5'],
      ['12', 'Delegados, lambdas y eventos', '0/7'], ['13', 'Extensiones', '0/3'], ['14', 'Iteradores y LINQ', '0/7'], ['15', 'Texto, fechas y datos', '0/7'],
      ['16', 'Recursos', '0/4'], ['17', 'Estilo funcional', '0/5'], ['18', 'Asincronía', '0/11'], ['19', 'Concurrencia y paralelismo', '0/9'],
      ['20', 'Alto rendimiento', '0/8'], ['21', 'Metaprogramación', '0/5'], ['22', 'Escribir buen C#', '0/4'],
    ] },
    2: { nombre: 'Por dentro', hechas: '0 de 36 lecciones hechas', secciones: [
      ['23', 'El viaje completo', '0/4'], ['24', 'Roslyn, el compilador', '0/6'], ['25', 'El ensamblado', '0/5'],
      ['26', 'El CLR', '0/7'], ['27', 'JIT y AOT', '0/7'], ['28', 'Memoria y recolector de basura', '0/7'],
    ] },
    3: { nombre: 'Historia de .NET', hechas: '0 de 6 lecciones hechas', secciones: [['29', 'La evolución de .NET', '0/6']] },
  };
  const LECCIONES = [
    ['De Program.cs a la CPU', 'actual'], ['CPU, memoria y sistema operativo', ''],
    ['Compilado, interpretado y máquina virtual', ''], ['Reto de la sección', 'reto'],
  ];
  const CAMINO = [
    ['Rayos C#', 'M4 6h16v12H4z M8 10l3 2-3 2 M13 14h3'], ['Novedades por versión', 'M12 3l2.5 5 5.5.8-4 3.9.9 5.5L12 15.6 7.1 18.2 8 12.7 4 8.8l5.5-.8z'],
    ['Errores del compilador', 'M12 3l9 16H3z M12 10v4 M12 17v.5'], ['¿Qué puedo construir?', 'M3 21h18 M5 21V9l7-5 7 5v12 M10 21v-6h4v6'],
    ['Glosario', 'M5 4h11a3 3 0 0 1 3 3v13H8a3 3 0 0 1-3-3z M5 17a3 3 0 0 1 3-3h11'], ['Mi progreso', 'M4 20V10 M10 20V4 M16 20v-7 M22 20H2'],
  ];

  const bloque = (codigo, lenguaje, cabeza, salida, version = 'C# 15') => `
    <div class="bloque-codigo">
      ${cabeza ? `<div class="bloque-cabeza"><span>${cabeza}</span><span>${version}</span></div>` : ''}
      <pre class="codigo"><code>${resaltar(codigo, lenguaje)}</code></pre>
      ${salida ? `<div class="bloque-pie"><span class="salida-et">Salida</span><span class="salida">${esc(salida)}</span><button type="button">Editar y ejecutar</button></div>` : ''}
    </div>`;

  const UNION = `Mascota m = new Perro("Firulais");

Console.WriteLine(m switch
{
    Perro p => $"Perro: {p.Nombre}",
    Gato g => $"Gato: {g.Nombre}",
});

record Perro(string Nombre);
record Gato(string Nombre);
union Mascota(Perro, Gato);`;

  const VIAJE = `
    <figure class="viaje" aria-label="El viaje de Program.cs hasta la CPU" tabindex="-1">
      <div class="viaje-cabeza"><h3 class="viaje-titulo">El viaje de tu código</h3><span class="paso-n"></span></div>
      <div class="mapa-caja"><svg class="mapa" viewBox="0 0 800 360" role="img" aria-label="Diagrama: Program.cs, Roslyn, App.dll, dotnet, CLR, JIT y CPU"></svg></div>
      <div class="artefacto">
        <p class="artefacto-titulo">Lo que hay ahora: <b class="art-nombre"></b></p>
        <pre class="codigo art-codigo"><code></code></pre>
        <p class="paso-texto" aria-live="polite"></p>
      </div>
      <div class="viaje-controles">
        <button type="button" class="anterior">← Anterior</button>
        <button type="button" class="siguiente primario">Siguiente →</button>
        <button type="button" class="reproducir">▶ Todo el viaje</button>
        <span class="puntos">${PASOS.map(() => '<i></i>').join('')}</span>
      </div>
    </figure>`;

  document.body.insertAdjacentHTML('afterbegin', `
    <div class="app">
      <aside class="lateral" aria-label="Temario">
        <a class="marca" href="#" data-ir="inicio">${LOGO}<span><span class="marca-nombre">domina<span class="punto">.</span>csharp</span><span class="marca-lema">${B.lema}</span></span></a>
        <div class="buscar"><svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"><circle cx="11" cy="11" r="7"/><path d="m20 20-3.5-3.5"/></svg>Buscar un tema…<kbd>/</kbd></div>
        <p class="lat-titulo"></p>
        <p class="lat-sub"></p>
        <ol class="secciones"></ol>
        <p class="lat-separador">Para el camino</p>
        <ul class="camino">${CAMINO.map(([t, d], i) => `<li><a href="#" class="${i === 0 ? 'rayos' : ''}"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="${d}"/></svg>${t}</a></li>`).join('')}</ul>
      </aside>

      <div class="principal">
        <header class="cabeza">
          <nav class="selector" aria-label="Líneas del curso">
            ${Object.entries(LINEAS).map(([n, l]) => `<button type="button" data-linea="${n}" style="--color: var(--l${n})"><span>${n}</span>${l.nombre}</button>`).join('')}
          </nav>
          <button class="tema" type="button" aria-label="Cambiar entre modo claro y oscuro"></button>
        </header>

        <main class="vista vista-inicio">
          <section class="portada">
            <div class="portada-fondo" aria-hidden="true"></div>
            <div class="portada-interior">
              <div class="portada-texto">
                <span class="etiqueta">${B.etiqueta || 'Curso gratis · en español · sin cuentas'}</span>
                <h1>${B.titular || 'Aprende C# <em>viendo lo que pasa por dentro</em>'}</h1>
                <p class="bajada">${B.bajada || 'Lecciones cortas, un viaje que muestra paso a paso qué hacen Roslyn, el CLR y el JIT con tu código, y ejercicios que se compilan y se corrigen aquí, en tu navegador.'}</p>
                <div class="botones"><a class="boton primario" href="#" data-ir="leccion">Empieza desde cero →</a><a class="boton" href="#">¿Ya programas? Salta a…</a></div>
                <p class="nota-cifras">30 secciones y ≈190 lecciones: de tu primer programa a cómo la CPU ejecuta C#. Al día con C# 15 y .NET 11.</p>
              </div>
              <div class="portada-demo"><p class="demo-titulo">Dale a «Siguiente»</p><div class="hueco-viaje" data-vista="inicio"></div></div>
            </div>
          </section>

          <section class="bloque-inicio">
            <span class="etiqueta">El curso</span>
            <h2>Tres líneas, un mismo lenguaje</h2>
            <p class="bajada">Puedes seguirlas en orden o saltar a la que necesites. Cada sección termina con un reto.</p>
            <div class="lineas">
              <a class="linea-tarjeta" href="#" style="--color: var(--l1)"><span class="num">1</span><span><small>De cero a C# 15</small><h3>El lenguaje</h3><p>Variables, clases, genéricos, LINQ, async y las uniones de C# 15.</p></span><span class="cuenta">Secciones 0 a 22</span></a>
              <a class="linea-tarjeta" href="#" style="--color: var(--l2)"><span class="num">2</span><span><small>Lo que no se ve</small><h3>Por dentro</h3><p>Roslyn, el .dll y su IL, el CLR, el JIT y el recolector de basura.</p></span><span class="cuenta">Secciones 23 a 28</span></a>
              <a class="linea-tarjeta" href="#" style="--color: var(--l3)"><span class="num">3</span><span><small>De 2002 a hoy</small><h3>Historia de .NET</h3><p>De .NET Framework 1.0 a .NET 11, y de C# 1 a C# 15.</p></span><span class="cuenta">Sección 29</span></a>
            </div>
          </section>

          <section class="bloque-inicio dos">
            <div class="tarjeta-extra"><span class="etiqueta">Nuevo en C# 15</span><h3>Uniones</h3><p>Un valor que es exactamente uno de varios tipos, y un <code>switch</code> que el compilador comprueba entero.</p>${bloque(UNION, 'cs', 'Mascotas.cs', 'Perro: Firulais')}</div>
            <div class="tarjeta-extra"><span class="etiqueta">Con tu propio código</span><h3>Rayos C#</h3><p>Escribe cualquier programa y mira tres capas a la vez: la salida, el árbol de sintaxis que arma Roslyn y el IL que termina en el <code>.dll</code>.</p>
              <div class="pestanas"><span class="activa">Salida</span><span>Árbol</span><span>IL</span></div>
              ${bloque(`IL_0000: ldarg.0\nIL_0001: ldarg.1\nIL_0002: add\nIL_0003: ret`, 'il')}
              <a class="boton primario" href="#">Abrir Rayos C# →</a></div>
          </section>
        </main>

        <div class="vista vista-leccion" hidden>
          <article class="leccion">
            <div class="miga">Línea 2 · Por dentro › <span>23 · El viaje completo</span></div>
            <h1>De Program.cs a la CPU</h1>
            <div class="insignias"><span class="insignia">Lección 1 de 4</span><span class="insignia">12 min</span><span class="insignia nueva">.NET 11</span></div>
            <p class="intro">Tu procesador no entiende C#. Entre el archivo que escribes y las instrucciones que ejecuta la CPU hay dos traducciones y cuatro programas que se pasan el trabajo. Sigue el viaje de un programa de dos líneas, paso a paso.</p>
            <div class="hueco-viaje" data-vista="leccion"></div>

            <h2>Dos compilaciones, no una</h2>
            <p>En C# compilas una vez en tu máquina y el resultado se vuelve a compilar en la máquina de quien lo ejecuta. La primera traducción la hace <strong>Roslyn</strong>: de C# a IL. La segunda la hace el <strong>JIT</strong>: de IL al código máquina del procesador que tiene delante.</p>
            ${bloque(FUENTE, 'cs', 'Program.cs', '5')}

            <aside class="recuadro analogia"><h4>Analogía</h4><p>El IL es como una partitura: la misma hoja sirve para un piano o una guitarra. El JIT es el músico que la toca en el instrumento que tiene, sea un x64 de escritorio o el Arm64 de un Mac.</p></aside>

            <h2>¿Por qué no compilar directo a código máquina?</h2>
            <p>Porque el mismo <code>App.dll</code> funciona en Windows, Linux y macOS, en Intel y en Arm. Y porque el JIT conoce la máquina real: puede usar las instrucciones que ese procesador tiene y las que tu programa usa de verdad.</p>

            <details class="recuadro capo"><summary><h4>Bajo el capó: el JIT compila dos veces</h4></summary><p>Para arrancar rápido, el JIT primero compila sin optimizar (Tier 0). Si un método se llama muchas veces, lo recompila optimizado (Tier 1), con datos de cómo se usó (PGO dinámico). Lo verás en la sección 27.</p></details>

            <aside class="recuadro nuevo"><h4>Otra ruta: Native AOT</h4><p>Con Native AOT el JIT trabaja al publicar, no al ejecutar: te llevas un ejecutable con código máquina listo, que arranca al instante pero solo sirve para un sistema y un procesador.</p></aside>

            <nav class="continua"><a href="#"><small>← Anterior</small>Reto: Escribir buen C#</a><a href="#"><small>Continúa con →</small>CPU, memoria y sistema operativo</a></nav>
          </article>

          <aside class="practica" aria-label="Práctica">
            <p class="practica-titulo">¡A practicar!</p>
            <p class="practica-sub">Ejercicio 1 de 4 · se guarda en tu navegador</p>
            <div class="ejercicio">
              <span class="ej-tipo">Autoevaluación</span>
              <h4>¿Cuándo se convierte Sumar en código máquina?</h4>
              ${bloque('int Sumar(int a, int b) => a + b;', 'cs')}
              <div class="opciones">
                <button class="opcion" type="button">Al ejecutar <code>dotnet build</code></button>
                <button class="opcion" type="button" data-bien>La primera vez que se llama</button>
                <button class="opcion" type="button">Cada vez que se llama</button>
                <button class="opcion" type="button">Al instalar .NET</button>
              </div>
              <p class="explicacion"><strong>La primera vez que se llama.</strong> <code>dotnet build</code> solo produce IL. El JIT compila cada método la primera vez que alguien lo llama y el CLR guarda el resultado para las siguientes.</p>
              <div class="ej-pie"><button class="pista" type="button">Pedir una pista</button><span>0/4 hechos</span></div>
            </div>
            <div class="siguientes">
              <div><b>2</b>Predice la salida</div>
              <div><b>3</b>Sé el CLR: ¿qué pasa con el stub?</div>
              <div><b>4</b>Detective: error CS0029</div>
            </div>
          </aside>
        </div>
      </div>
    </div>`);

  document.querySelector('.hueco-viaje[data-vista="inicio"]').innerHTML = VIAJE;

  // ---------- Lateral y vistas ----------

  const latTitulo = document.querySelector('.lat-titulo');
  const latSub = document.querySelector('.lat-sub');
  const latSecciones = document.querySelector('.secciones');
  function pintarLinea(n, abrir) {
    const l = LINEAS[n];
    latTitulo.textContent = `Línea ${n} · ${l.nombre}`;
    latSub.textContent = l.hechas;
    latSecciones.innerHTML = l.secciones.map(([num, t, c, insignia]) => {
      const [hechas, total] = c.split('/').map(Number);
      const estado = hechas === total ? 'completa' : hechas > 0 ? 'en-curso' : '';
      return `<li class="${num === abrir ? 'abierta' : ''} ${estado}"><div class="sec-fila"><i class="marcador"></i><b>${num}</b><span>${t}${insignia ? ` <em class="mini-insignia">${insignia}</em>` : ''}</span><span class="cuenta">${c}</span></div>${
        num === abrir ? `<ul class="lecciones">${LECCIONES.map(([le, e]) => `<li class="${e}">${le}</li>`).join('')}</ul>` : ''
      }</li>`;
    }).join('');
    document.querySelectorAll('.selector button').forEach((b) => b.setAttribute('aria-pressed', b.dataset.linea === String(n)));
  }
  document.querySelectorAll('.selector button').forEach((b) => b.addEventListener('click', () => pintarLinea(b.dataset.linea)));

  function mostrarVista(v) {
    document.querySelector('.vista-inicio').hidden = v !== 'inicio';
    document.querySelector('.vista-leccion').hidden = v !== 'leccion';
    document.querySelector(`.hueco-viaje[data-vista="${v}"]`).appendChild(document.querySelector('.viaje'));
    document.querySelector('.viaje-titulo').textContent = v === 'inicio' ? 'Del archivo a la CPU' : 'El viaje de tu código';
    if (v === 'inicio') pintarLinea('1'); else pintarLinea('2', '23');
    scrollTo(0, 0);
  }
  document.addEventListener('click', (e) => {
    const a = e.target.closest('[data-ir]');
    if (!a) return;
    e.preventDefault();
    history.replaceState(null, '', a.dataset.ir === 'leccion' ? '#leccion' : location.pathname + location.search);
    mostrarVista(a.dataset.ir);
  });
  latSecciones.addEventListener('click', (e) => { if (e.target.closest('.sec-fila')) { history.replaceState(null, '', '#leccion'); mostrarVista('leccion'); } });

  // ---------- Botón de tema ----------

  const botonTema = document.querySelector('.tema');
  const pintarBotonTema = () => {
    const claro = raiz.dataset.tema === 'claro';
    botonTema.innerHTML = `${claro ? ICONO_LUNA : ICONO_SOL}<span>${claro ? 'Oscuro' : 'Claro'}</span>`;
  };
  pintarBotonTema();
  botonTema.addEventListener('click', () => {
    raiz.dataset.tema = raiz.dataset.tema === 'claro' ? 'oscuro' : 'claro';
    pintarBotonTema();
    B.alCambiarTema?.(raiz.dataset.tema);
  });

  // ---------- Ejercicio ----------

  document.querySelectorAll('.opcion').forEach((op) => op.addEventListener('click', () => {
    op.classList.add(op.hasAttribute('data-bien') ? 'bien' : 'mal');
    if (op.hasAttribute('data-bien')) document.querySelector('.explicacion').classList.add('ver');
  }));
  document.querySelector('.pista').addEventListener('click', (e) => {
    e.target.textContent = 'Pista: dotnet build produce un .dll con IL, no con instrucciones x64.';
  });

  // ---------- El mapa del viaje ----------

  const svg = document.querySelector('.mapa');
  const el = (nombre, atributos = {}, padre = svg) => {
    const n = document.createElementNS(NS, nombre);
    for (const [k, v] of Object.entries(atributos)) n.setAttribute(k, v);
    if (padre) padre.appendChild(n);
    return n;
  };
  const capaFondo = el('g', { class: 'capa-fondo' });
  const capaEnlaces = el('g', { class: 'capa-enlaces' });
  const capaRuta = el('g', { class: 'capa-ruta' });
  const capaNodos = el('g', { class: 'capa-nodos' });
  const R = 30;

  function puntosEntre(a, b) {
    const [x1, y1] = pos[a];
    const [x2, y2] = pos[b];
    if (B.trazo === 'codo' && x1 !== x2 && y1 !== y2) return [[x1, y1], [x2, y1], [x2, y2]];
    if (B.trazo === 'curva') {
      const cx = (x1 + x2) / 2 + (y2 - y1) * 0.25;
      const cy = (y1 + y2) / 2 - Math.abs(x2 - x1) * 0.18 - 20;
      return Array.from({ length: 17 }, (_, i) => {
        const t = i / 16;
        return [(1 - t) ** 2 * x1 + 2 * (1 - t) * t * cx + t * t * x2, (1 - t) ** 2 * y1 + 2 * (1 - t) * t * cy + t * t * y2];
      });
    }
    return [[x1, y1], [x2, y2]];
  }
  const dDe = (pts) => 'M' + pts.map((p) => p.map((v) => v.toFixed(1)).join(',')).join(' L');

  for (let i = 0; i < ORDEN.length - 1; i++) el('path', { class: 'enlace', d: dDe(puntosEntre(ORDEN[i], ORDEN[i + 1])) }, capaEnlaces);

  function forma(g) {
    const r = B.radioNodo;
    if (B.nodo === 'caja') return el('rect', { class: 'nodo-forma', x: -38, y: -26, width: 76, height: 52, rx: r }, g);
    if (B.nodo === 'rombo') return el('rect', { class: 'nodo-forma', x: -24, y: -24, width: 48, height: 48, rx: r, transform: 'rotate(45)' }, g);
    if (B.nodo === 'octogono') {
      const p = Array.from({ length: 8 }, (_, i) => { const a = Math.PI / 8 + (i * Math.PI) / 4; return `${(R * Math.cos(a)).toFixed(1)},${(R * Math.sin(a)).toFixed(1)}`; });
      return el('polygon', { class: 'nodo-forma', points: p.join(' ') }, g);
    }
    if (B.nodo === 'pastilla') return el('rect', { class: 'nodo-forma', x: -40, y: -20, width: 80, height: 40, rx: 20 }, g);
    return el('circle', { class: 'nodo-forma', r: R }, g);
  }

  const etiquetaAbajo = (k, i) => (B.layout === 'recta' ? i % 2 === 0 : B.layout === 'serpiente' ? pos[k][1] > 150 : B.layout === 'dial' ? pos[k][1] >= 200 : true);
  ORDEN.forEach((k, i) => {
    const [x, y] = pos[k];
    const g = el('g', { class: `nodo nodo-${k}`, transform: `translate(${x},${y})` }, capaNodos);
    forma(g);
    el('text', { class: 'nodo-icono' }, g).textContent = NODOS[k].icono;
    const abajo = etiquetaAbajo(k, i);
    const dy = B.nodo === 'pastilla' ? 22 : 30;
    el('text', { class: 'nodo-nombre', y: abajo ? dy + 18 : -dy - 22 }, g).textContent = NODOS[k].nombre;
    el('text', { class: 'nodo-sub', y: abajo ? dy + 32 : -dy - 8 }, g).textContent = NODOS[k].sub;
  });

  // Paquete: lo que viaja de un programa al siguiente.
  const paquete = el('g', { class: 'paquete' });
  if (B.paquete === 'rombo') el('rect', { class: 'paquete-forma', x: -6, y: -6, width: 12, height: 12, transform: 'rotate(45)' }, paquete);
  else if (B.paquete === 'cuadro') el('rect', { class: 'paquete-forma', x: -7, y: -7, width: 14, height: 14, rx: 2 }, paquete);
  else el('circle', { class: 'paquete-forma', r: 7 }, paquete);
  const etiqueta = el('g', { class: 'paquete-etiqueta', transform: 'translate(0,-22)' }, paquete);
  const etiquetaFondo = el('rect', { x: -20, y: -10, width: 40, height: 20, rx: 4 }, etiqueta);
  const etiquetaTexto = el('text', {}, etiqueta);
  const ponerCarga = (texto) => {
    etiquetaTexto.textContent = texto;
    const w = texto.length * 6.6 + 16;
    etiquetaFondo.setAttribute('x', -w / 2);
    etiquetaFondo.setAttribute('width', w);
    etiqueta.style.opacity = texto ? 1 : 0;
  };
  const moverPaquete = ([x, y]) => {
    paquete.setAttribute('transform', `translate(${x},${y})`);
    // Si las etiquetas de los nodos van arriba, la del paquete va abajo para no taparlas.
    const abajo = ((B.layout === 'serpiente' || B.layout === 'dial') && y < 180) || (B.layout === 'recta');
    etiqueta.setAttribute('transform', `translate(0,${abajo ? 26 : -24})`);
  };

  B.despues?.({ svg, pos, capaFondo, el, gsap, reducido, NODOS, ORDEN });
  B.portada?.({ capa: document.querySelector('.portada-fondo'), gsap, reducido, el, NS });

  // ---------- Pasos ----------

  const artNombre = document.querySelector('.art-nombre');
  const artCodigo = document.querySelector('.art-codigo code');
  const pasoTexto = document.querySelector('.paso-texto');
  const pasoN = document.querySelector('.paso-n');
  const puntos = [...document.querySelectorAll('.puntos i')];
  const btnAnt = document.querySelector('.anterior');
  const btnSig = document.querySelector('.siguiente');
  const btnTodo = document.querySelector('.reproducir');
  let actual = 0;
  let animando = null;

  function pintarTexto(paso) {
    artNombre.textContent = paso.titulo;
    artCodigo.innerHTML = resaltar(paso.artefacto, paso.lenguaje);
    pasoTexto.innerHTML = esc(paso.texto).replace(/`([^`]+)`/g, '<code>$1</code>');
    pasoN.textContent = `Paso ${actual + 1} de ${PASOS.length}`;
    puntos.forEach((p, i) => { p.className = i === actual ? 'actual' : i < actual ? 'visto' : ''; });
    btnAnt.disabled = actual === 0;
    btnSig.disabled = actual === PASOS.length - 1;
    const llegada = paso.a || paso.en;
    ORDEN.forEach((k) => {
      const g = svg.querySelector(`.nodo-${k}`);
      g.classList.toggle('activo', k === llegada);
      g.classList.toggle('visto', ORDEN.indexOf(k) < ORDEN.indexOf(llegada));
    });
    if (!reducido && gsap) gsap.fromTo([artCodigo, pasoTexto], { opacity: 0, y: 6 }, { opacity: 1, y: 0, duration: 0.35, stagger: 0.05 });
  }

  function dibujarRutas(hasta) {
    capaRuta.replaceChildren();
    for (let i = 1; i <= hasta; i++) el('path', { class: 'ruta', d: dDe(puntosEntre(PASOS[i].de, PASOS[i].a)) }, capaRuta);
  }

  function irA(i, animar) {
    animando?.kill();
    const anterior = actual;
    actual = i;
    const paso = PASOS[i];
    pintarTexto(paso);
    if (!animar || reducido || !gsap || i !== anterior + 1) {
      dibujarRutas(i);
      moverPaquete(pos[paso.a || paso.en]);
      ponerCarga(paso.carga || '');
      return Promise.resolve();
    }
    dibujarRutas(i - 1);
    const pts = puntosEntre(paso.de, paso.a);
    const ruta = el('path', { class: 'ruta', d: dDe(pts) }, capaRuta);
    const largo = ruta.getTotalLength();
    ruta.style.strokeDasharray = largo;
    ruta.style.strokeDashoffset = largo;
    ponerCarga(paso.carga);
    const avance = { t: 0 };
    const tl = gsap.timeline();
    tl.to(ruta.style, { strokeDashoffset: 0, duration: 1.1, ease: 'power1.inOut' }, 0);
    tl.to(avance, {
      t: 1, duration: 1.1, ease: 'power1.inOut',
      onUpdate: () => { const q = ruta.getPointAtLength(avance.t * largo); moverPaquete([q.x, q.y]); },
    }, 0);
    tl.fromTo(svg.querySelector(`.nodo-${paso.a} .nodo-forma`), { scale: 1 }, { scale: 1.15, duration: 0.18, yoyo: true, repeat: 1, transformOrigin: 'center' });
    animando = tl;
    return new Promise((res) => tl.eventCallback('onComplete', res));
  }

  btnSig.addEventListener('click', () => actual < PASOS.length - 1 && irA(actual + 1, true));
  btnAnt.addEventListener('click', () => actual > 0 && irA(actual - 1, false));
  btnTodo.addEventListener('click', async () => {
    btnTodo.disabled = true;
    irA(0, false);
    for (let i = 1; i < PASOS.length; i++) {
      await new Promise((r) => setTimeout(r, reducido ? 300 : 900));
      await irA(i, true);
    }
    btnTodo.disabled = false;
  });
  document.querySelector('.viaje').addEventListener('keydown', (e) => {
    if (e.key === 'ArrowRight') btnSig.click();
    if (e.key === 'ArrowLeft') btnAnt.click();
  });

  irA(0, false);
  mostrarVista(location.hash === '#leccion' ? 'leccion' : 'inicio');
})();
