// Comprueba los proyectos del navegador (src/proyectos/<slug>/) con el mismo motor de WebAssembly
// que usa el sitio, corriendo en Node:
//
//   - la solución pasa todas las pruebas de todos los pasos;
//   - el código de inicio compila, y el paso 1 todavía no pasa (si no, las pruebas no prueban nada);
//   - cada paso tiene al menos una prueba.
//
//   node herramientas/proyectos.mjs            todos
//   node herramientas/proyectos.mjs adivina    solo los que contienen «adivina»
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { gunzipSync } from 'node:zlib';

const raiz = new URL('..', import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1');
const motorDir = join(raiz, 'public', 'compilador');
const proyectosDir = join(raiz, 'src', 'proyectos');
const filtro = process.argv[2] ?? '';

const leerDir = (dir) => existsSync(dir)
  ? readdirSync(dir).filter((f) => f.endsWith('.cs')).map((f) => ({ nombre: f, codigo: readFileSync(join(dir, f), 'utf8') }))
  : [];
const numeroPaso = (f) => Number(/^Paso(\d+)\.cs$/.exec(f.nombre)?.[1] ?? 0);

// ---------- El motor ----------
const { dotnet } = await import(pathToFileURL(join(motorDir, '_framework', 'dotnet.js')).href);
const runtime = await dotnet.withApplicationCulture('es-MX').withConfig({ loadAllSatelliteResources: true }).create();
const C = (await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName)).Compilador;
const indice = JSON.parse(readFileSync(join(motorDir, 'refs.json'), 'utf8'));
const datos = gunzipSync(readFileSync(join(motorDir, indice.paquete)));
let pos = 0;
for (const r of indice.refs) { C.AgregarReferencia(new Uint8Array(datos.subarray(pos, pos + r.bytes))); pos += r.bytes; }

const probar = async (archivos, pruebas) =>
  JSON.parse(await C.Probar(JSON.stringify([...archivos, ...pruebas.map((p) => ({ nombre: `(pruebas)/${p.nombre}`, codigo: p.codigo }))])));

// ---------- Cada proyecto ----------
let fallos = 0;
const mal = (slug, msj) => { fallos++; console.log(`  ✗ ${slug}: ${msj}`); };

for (const slug of readdirSync(proyectosDir).filter((d) => existsSync(join(proyectosDir, d, 'guia.ts')) && d.includes(filtro))) {
  const dir = join(proyectosDir, slug);
  const inicio = leerDir(join(dir, 'inicio'));
  const solucion = leerDir(join(dir, 'solucion'));
  const pruebas = leerDir(join(dir, 'pruebas')).filter(numeroPaso).sort((a, b) => numeroPaso(a) - numeroPaso(b));
  const pasos = (readFileSync(join(dir, 'guia.ts'), 'utf8').match(/^\s+titulo: /gm) ?? []).length;
  console.log(`${slug}: ${pasos} pasos, ${inicio.length} archivos de inicio`);

  if (pruebas.length !== pasos) mal(slug, `la guía tiene ${pasos} pasos y hay ${pruebas.length} archivos de pruebas`);
  pruebas.forEach((p, i) => { if (numeroPaso(p) !== i + 1) mal(slug, `falta pruebas/Paso${i + 1}.cs`); });

  // La solución pasa todo
  const rs = await probar(solucion, pruebas);
  if (!rs.compilo) mal(slug, `la solución no compila con las pruebas: ${rs.diagnosticos.map((d) => `${d.archivo}(${d.linea}): ${d.mensaje}`).join(' · ')}`);
  else {
    if (rs.excepcion) mal(slug, `las pruebas no terminaron: ${rs.excepcion.split('\n')[0]}`);
    for (const p of rs.pruebas.filter((x) => !x.ok)) mal(slug, `la solución no pasa ${p.paso} «${p.nombre}»: ${p.mensaje}`);
    for (const paso of pruebas.map((p) => p.nombre.replace('.cs', '')))
      if (!rs.pruebas.some((x) => x.paso === paso)) mal(slug, `${paso} no tiene ninguna [Prueba]`);
    console.log(`  solución: ${rs.pruebas.filter((x) => x.ok).length} de ${rs.pruebas.length} pruebas`);
  }

  // El inicio compila y todavía no pasa el paso 1
  const ri = await probar(inicio, pruebas.slice(0, 1));
  if (!ri.compilo) mal(slug, `el inicio no compila con las pruebas del paso 1: ${ri.diagnosticos.map((d) => `${d.archivo}(${d.linea}): ${d.mensaje}`).join(' · ')}`);
  else if (ri.pruebas.every((x) => x.ok)) mal(slug, 'el código de inicio ya pasa el paso 1');
  else console.log(`  inicio: ${ri.pruebas.filter((x) => x.ok).length} de ${ri.pruebas.length} pruebas del paso 1 (bien: falta hacerlo)`);
}

console.log(fallos ? `\n${fallos} problema(s).` : '\nTodo en orden.');
process.exit(fallos ? 1 : 0);
