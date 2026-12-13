// Verifica los ejemplos de las lecciones (src/ejemplos/**/*.cs).
//
// Cada ejemplo es un archivo .cs con su salida esperada al lado (.salida) y, si lee de la consola,
// su entrada (.entrada). La lección muestra esa salida tal cual, así que tiene que ser la real.
//
//   npm run ejemplos              compila y ejecuta los ejemplos nuevos o cambiados (necesita el SDK
//                                 de .NET 11 y el motor: npm run compilador). Si un ejemplo no tiene
//                                 .salida todavía, la escribe para que la revises.
//   npm run ejemplos -- --todos   vuelve a ejecutar todos.
//   node herramientas/ejemplos.mjs --comprobar
//                                 sin .NET (lo usa npm run build, también en Cloudflare): falla si
//                                 algún ejemplo cambió y nadie lo volvió a verificar.
//
// Lo verificado queda en src/ejemplos/verificados.json: la huella (sha256) de código, entrada y
// salida de cada ejemplo que se ejecutó y dio exactamente la salida esperada.
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';

const raiz = new URL('..', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const carpeta = join(raiz, 'src', 'ejemplos');
const registro = join(carpeta, 'verificados.json');
const args = new Set(process.argv.slice(2));

const leer = (f) => (existsSync(f) ? readFileSync(f, 'utf8').replace(/\r\n/g, '\n') : null);
const normalizar = (t) => t.replace(/\r\n/g, '\n').replace(/\s+$/, '');

function archivos(dir) {
  return readdirSync(dir, { withFileTypes: true }).flatMap((e) =>
    e.isDirectory() ? archivos(join(dir, e.name)) : e.name.endsWith('.cs') ? [join(dir, e.name)] : []);
}

const ejemplos = archivos(carpeta).map((f) => {
  const base = f.slice(0, -3);
  const id = relative(carpeta, base).replace(/\\/g, '/');
  const codigo = leer(f);
  const entrada = leer(`${base}.entrada`);
  const salida = leer(`${base}.salida`);
  const huella = salida === null ? null : createHash('sha256').update(JSON.stringify([codigo, entrada ?? '', normalizar(salida)])).digest('hex');
  return { id, base, codigo, entrada, salida, huella };
});

const verificados = existsSync(registro) ? JSON.parse(readFileSync(registro, 'utf8')) : {};

if (args.has('--comprobar')) {
  const malos = ejemplos.filter((e) => !e.huella || verificados[e.id] !== e.huella);
  if (malos.length) {
    console.error(`✗ Hay ejemplos sin verificar (cambiaron o son nuevos). Ejecuta «npm run ejemplos»:\n${malos.map((e) => `  - ${e.id}`).join('\n')}`);
    process.exit(1);
  }
  console.log(`✓ ${ejemplos.length} ejemplos verificados`);
  process.exit(0);
}

const pendientes = ejemplos.filter((e) => args.has('--todos') || !e.huella || verificados[e.id] !== e.huella);
if (!pendientes.length) {
  console.log(`✓ Los ${ejemplos.length} ejemplos ya estaban verificados`);
  process.exit(0);
}

const refs = join(raiz, 'public', 'compilador');
if (!existsSync(join(refs, 'refs.json'))) throw new Error('Falta el motor: ejecuta «npm run compilador» primero.');
const proyecto = join(raiz, 'motor', 'Ejecutor');
console.log(`› Ejecutando ${pendientes.length} ejemplos…`);
execFileSync('dotnet', ['build', proyecto, '-c', 'Release', '-nologo', '-v', 'quiet'], { stdio: 'inherit' });
const dll = join(proyecto, 'bin', 'Release', 'net11.0', 'Ejecutor.dll');
const json = execFileSync('dotnet', [dll, refs], {
  input: JSON.stringify(pendientes.map((e) => ({ id: e.id, codigo: e.codigo, entrada: e.entrada }))),
  encoding: 'utf8',
  maxBuffer: 64 * 1024 * 1024,
});
const resultados = new Map(JSON.parse(json).map((r) => [r.id, r]));

let fallos = 0;
for (const e of pendientes) {
  const r = resultados.get(e.id);
  const real = normalizar(r.texto);
  if (e.salida === null) {
    writeFileSync(`${e.base}.salida`, `${real}\n`);
    console.log(`＋ ${e.id}: salida nueva, revísala:\n${real.replace(/^/gm, '    │ ')}`);
    e.salida = real;
  } else if (normalizar(e.salida) !== real) {
    fallos++;
    console.error(`✗ ${e.id}: la salida no coincide.\n  Esperada:\n${normalizar(e.salida).replace(/^/gm, '    │ ')}\n  Real:\n${real.replace(/^/gm, '    │ ')}`);
    continue;
  }
  verificados[e.id] = createHash('sha256').update(JSON.stringify([e.codigo, e.entrada ?? '', normalizar(e.salida)])).digest('hex');
}

// Se borran los ejemplos que ya no existen.
const ids = new Set(ejemplos.map((e) => e.id));
for (const id of Object.keys(verificados)) if (!ids.has(id)) delete verificados[id];
writeFileSync(registro, `${JSON.stringify(Object.fromEntries(Object.entries(verificados).sort()), null, 2)}\n`);

if (fallos) {
  console.error(`\n✗ ${fallos} ejemplo(s) con salida distinta. Corrige el código o el .salida.`);
  process.exit(1);
}
console.log(`✓ ${pendientes.length} ejemplos verificados`);
